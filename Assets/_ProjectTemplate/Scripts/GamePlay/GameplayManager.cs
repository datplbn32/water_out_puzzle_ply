using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectTemplate.SO;
using _ProjectTemplate.UI;
using DatdevUlts;
using DatdevUlts.Ults;
using DG.Tweening;
using GameTool.Assistants.DesignPattern;
using GameTool.Audio.Scripts;
using GameTool.UI.Scripts.CanvasPopup;
using GameToolSample;
using GameToolSample.Audio;
using GameToolSample.GameConfigScripts;
using GameToolSample.GamePlay.Manager;
using GameToolSample.Scripts.Enum;
using GameToolSample.Scripts.UI.ResourcesItems;
using GameToolSample.UIManager;
using Kako.CameraFit;
using UnityEditor.Playables;
using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class GameplayManager : SingletonMonoBehaviour<GameplayManager>
    {
        private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Camera _cameraLiquid;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private LayerMask _layerMaskBlock;
        [SerializeField] private List<Material> _listMatOutline;
        [SerializeField] private List<Material> _listMatNonOutline;
        [SerializeField] private float _time;
        [SerializeField] private float _currentTimeFreeze;
        [SerializeField] private SpineUtils _spineHammer;
        [SerializeField] private Material _bgnormalMat;
        [SerializeField] private Material _bgblackMat;
        [SerializeField] private Color _colorSelectBlock;
        [SerializeField] private Color _colorHintBlock;
        [SerializeField] private Material _matoutlineFill;
        [SerializeField] private RectTransform _areaFit;
        [SerializeField] private Canvas _canvasFit;
        [SerializeField] private bool _loadLevel;
        private BlockGroup _blockGroup;
        private List<BlockGroup> _listBlockGroupMoving = new List<BlockGroup>();
        private List<BlockGroup> _listBlockGroup = new List<BlockGroup>();
        [SerializeField] private List<ColorId> _listColorLeft = new List<ColorId>();
        private Vector3 _offset;
        private bool _settedOffset;
        private int _blockCount;
        private bool _canReduceTime;
        private bool _isHammering;
        private bool _isBreakingByHammer;
        private bool _isMagiclighting;
        private bool _isBreakingByMagic;
        public bool canReviveAds = true;
        public int reviveAdsCount = 0;
        public int boosterAdsCount = 0;
        public bool boosterAdsSingle = false;
        private float _timeBefore;
        private float _timeFreezeBefore;
        private int _timesShowPopupBothLose;
        [SerializeField] private List<int> listClaimBoosterAds = new List<int>() { 0, 0, 0 };

        public Camera Camera => _mainCamera;

        public int TimesShowPopupBothLose
        {
            get => _timesShowPopupBothLose;
            set => _timesShowPopupBothLose = value;
        }

        public List<BlockGroup> ListBlockGroup => _listBlockGroup;
        public List<ColorId> ListColorLeft => _listColorLeft;

        public List<BlockGroup> ListBlockGroupMoving => _listBlockGroupMoving;

        private Renderer BgRenderer => LevelController.Instance.BgRenderer;
        public List<Transform> ListCell => LevelController.Instance.ListCell;

        public Transform GateParent => LevelController.Instance.CellParent.transform;

        public BlockGroup BlockGroup => _blockGroup;

        public bool _isPlayed;
        
        public bool IsPlayed
        {
            get => _isPlayed;
        }

        public bool CanReduceTime
        {
            get => _canReduceTime && GameManager.Instance.GameplayStatus == (GamePlayState.playing) &&
                   !_isHammering && !_isMagiclighting && Canplay;
            set => _canReduceTime = value;
        }

        public bool CanUseBooster => _canReduceTime;

        public bool Canplay
        {
            get
            {
                bool haveUI = CanvasManager.Instance.IsHaveUIShowing(eUIType.Popup);
                return !haveUI && (GameManager.Instance.IsGamePlayStatus(GamePlayState.playing) ||
                                   GameManager.Instance.IsGamePlayStatus(GamePlayState.none)) &&
                       !_isBreakingByHammer && !_isBreakingByMagic;
            }
        }

        private void Start()
        {
            GameplayMenu.Instance.UpdateTime((int)_time);
            GameplayMenu.Instance.UpdateLevel(GameManager.Instance.CurrentLevel);
            var currentLevel = (GameManager.Instance.CurrentLevel - 1) % GameConfig.Instance.TotalLevel + 1;
            
            _time = LevelController.Instance.Time;
            
            _mainCamera = Camera.main;
            var cameraFitter = _mainCamera.GetComponent<CameraFitter>();
            cameraFitter.FitArea = _areaFit;
            cameraFitter.FitAreaCanvas = _canvasFit;
            cameraFitter.FitMeshes = LevelController.Instance.ListMeshFilters.ToArray();
            cameraFitter.Fit();
            _cameraLiquid.transform.position = _mainCamera.transform.position;
            this.DelayedCall(0.05f, () =>
            {
                cameraFitter.Fit();
                _cameraLiquid.transform.position = _mainCamera.transform.position;
            });
            _canvas.worldCamera = _mainCamera;
            canReviveAds = true;
            AudioManager.Instance.PlayMusic(eMusicName.BG_Music);
        }

        private void Update()
        {
            if (!Canplay)
            {
                if (_blockGroup)
                {
                    ReleaseBlockMouse();
                }

                return;
            }

            if (CanReduceTime)
            {
                if (_currentTimeFreeze > 0)
                {
                    _currentTimeFreeze -= Time.deltaTime;
                }
                else
                {
                    _time -= Time.deltaTime;
                }

                if (_timeFreezeBefore <= 0 && _currentTimeFreeze > 0)
                {
                    GameplayMenu.Instance.IdleTime();
                }
                else if (_timeBefore > 15 && _time <= 15 && _currentTimeFreeze <= 0)
                {
                    GameplayMenu.Instance.WarningTime();
                }
                else if (_time <= 15 && _currentTimeFreeze <=0 && _timeFreezeBefore > 0)
                {
                    GameplayMenu.Instance.WarningTime();
                }
                else if (_time > 15 && _timeBefore <= 15)
                {
                    GameplayMenu.Instance.IdleTime();
                }
            }

            _timeBefore = _time;
            _timeFreezeBefore = _currentTimeFreeze;

            if (_time < 0)
            {
                // GameManager.Instance.LosePopup = eUIName.TimeLose;
                GameManager.Instance.Lose();
            }

            GameplayMenu.Instance.UpdateFreezeTime(_currentTimeFreeze, 30);
            GameplayMenu.Instance.UpdateTime(Mathf.Clamp((int)_time, 0, Int32.MaxValue));

            if (Input.GetMouseButtonDown(0))
            {
                var ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
                var hit = Physics2D.GetRayIntersection(ray, Single.MaxValue, _layerMaskBlock);
                if (hit.collider)
                {
                    _blockGroup = hit.collider.GetComponent<Block>().BlockGroup;

                    if (_blockGroup && _blockGroup.CanNotDrag)
                    {
                        if (!_blockGroup.IsProunding)
                        {
                            _blockGroup.Vibrate();
                        }
                        _blockGroup = null;
                    }

                    if (_blockGroup && !_blockGroup.Collected)
                    {
                        if (_isHammering)
                        {
                            var block = _blockGroup;
                            _blockGroup = null;
                        }
                        else if (_isMagiclighting)
                        {
                            var block = _blockGroup;
                            _blockGroup = null;
                        }
                        else
                        {
                            AudioManager.Instance.Shot(eSoundName.blockclick, 10f);
                            _matoutlineFill.SetColor(OutlineColor, _colorSelectBlock);

                            _blockGroup.MoveStickGroup();
                            _blockGroup.Rigidbody2D.isKinematic = false;
                            _blockGroup.transform.DOLocalMoveZ(-0.25f, 0.1f);
                            SetOutlineBlock(_blockGroup);
                            _listBlockGroupMoving.Clear();
                            _listBlockGroupMoving.Add(_blockGroup);
                            GetListMoving(_blockGroup);
                            this.PostEvent(EventID.PickUpBlock);

                            for (int i = 0; i < _listBlockGroupMoving.Count; i++)
                            {
                                SetOutlineBlock(_listBlockGroupMoving[i]);
                            }

                            _settedOffset = false;

                            _canReduceTime = true;
                            _isPlayed = true;
                            this.PostEvent(EventID.UpdateBooster);
                        }
                    }
                    else
                    {
                        CancelBooster();

                        _blockGroup = null;
                    }
                }
                else
                {
                    CancelBooster();
                }
            }

            if (Input.GetMouseButton(0))
            {
                if (_blockGroup)
                {
                    var mousePosition = Input.mousePosition;
                    mousePosition.z = -_mainCamera.transform.position.z;
                    var point = _mainCamera.ScreenToWorldPoint(mousePosition);
                    point.z = 0;

                    if (!_settedOffset)
                    {
                        _offset = point - (Vector3)_blockGroup.Rigidbody2D.position;
                        _settedOffset = true;
                    }

                    var dir = point - _offset - _blockGroup.transform.position;
                    if (dir.magnitude < 0.1f)
                    {
                        _blockGroup.Rigidbody2D.velocity = Vector2.zero;
                    }
                    else
                    {
                        _blockGroup.Rigidbody2D.velocity = dir * (10 * 1.2f);
                    }

                    for (int i = 0; i < _listBlockGroupMoving.Count; i++)
                    {
                        try
                        {
                            var blockGroup = _listBlockGroupMoving[i];
                            if (!blockGroup.Collected)
                            {
                                this.PostEvent(EventID.BlockMove, blockGroup);
                            }
                            else
                            {
                                _listBlockGroupMoving.Remove(blockGroup);
                                i--;
                            }
                        }
                        catch (Exception e)
                        {
                            Debug.LogException(e);
                        }

                    }

                    if (GameManager.Instance.IsGamePlayStatus(GamePlayState.none))
                    {
                        GameManager.Instance.PlayGame();
                    }
                }
            }
            else
            {
                ReleaseBlockMouse();
            }
        }

        public void GetListMoving(BlockGroup blockGroup)
        {
            for (int i = 0; i < blockGroup.StickGroup.Count; i++)
            {
                if (!_listBlockGroupMoving.Contains(blockGroup.StickGroup[i]))
                {
                    _listBlockGroupMoving.Add(blockGroup.StickGroup[i]);
                    GetListMoving(blockGroup.StickGroup[i]);
                }
            }
        }

        public void CancelBooster()
        {
            return;
            if (_isHammering)
            {
                OffHintAllBlocks();
                _isHammering = false;
            }
            else if (_isMagiclighting)
            {
                OffHintAllBlocks();
                _isMagiclighting = false;
            }
            
            GameplayMenu.Instance.HideBoosterTutorialFromGameplayManager();
        }

        private void SetOutlineBlock(BlockGroup blockGroup)
        {
            if (!blockGroup)
            {
                return;
            }

            if (blockGroup.CanNotDrag || blockGroup.Collected)
            {
                return;
            }

            var list = _listMatOutline.ToArray();
            list[0] = blockGroup.ListMeshRdrOutline[0].sharedMaterial;
            blockGroup.ListMeshRdrOutline.ForEach(meshRenderer =>
            {
                meshRenderer.sharedMaterials = list;
            });
        }

        private void OffOutlineBlock(BlockGroup blockGroup)
        {
            if (!blockGroup)
            {
                return;
            }

            var list = _listMatNonOutline.ToArray();
            list[0] = blockGroup.ListMeshRdrOutline[0].sharedMaterial;
            blockGroup.ListMeshRdrOutline.ForEach(meshRenderer =>
            {
                meshRenderer.sharedMaterials = list;
            });
        }

        public void ShowHintAllBlocks()
        {
            BgRenderer.sharedMaterial = _bgblackMat;
            _matoutlineFill.SetColor(OutlineColor, _colorHintBlock);
            LevelController.Instance.ListBlock.ForEach(SetOutlineBlock);
        }

        public void OffHintAllBlocks()
        {
            BgRenderer.sharedMaterial = _bgnormalMat;
            LevelController.Instance.ListBlock.ForEach(OffOutlineBlock);
        }

        private void ReleaseBlockMouse()
        {
            if (_blockGroup)
            {
                AudioManager.Instance.Shot(eSoundName.block_put, 10f);
            }
            ReleaseBlock(_blockGroup, true);
        }

        public void ReleaseBlock(BlockGroup blockGroup, bool isMouseRelease = false, bool imediatly = false)
        {
            if (!blockGroup)
            {
                return;
            }

            if (blockGroup.Rigidbody2D)
            {
                blockGroup.Rigidbody2D.isKinematic = true;
                blockGroup.Rigidbody2D.velocity = Vector2.zero;
            }
            blockGroup.SetPosRelease(postevent: isMouseRelease, imediate: imediatly);
            if (imediatly)
            {
                var vector3 = blockGroup.transform.localPosition;
                vector3.z = 0f;
                blockGroup.transform.localPosition = vector3;
            }
            else
            {
                blockGroup.transform.DOLocalMoveZ(0f, 0.1f);
            }
            OffOutlineBlock(blockGroup);
            if (blockGroup == _blockGroup)
            {
                for (int i = 0; i < _listBlockGroupMoving.Count; i++)
                {
                    _listBlockGroupMoving[i].transform.parent = _listBlockGroupMoving[i].ParentDefault;
                    _listBlockGroupMoving[i].SetPosRelease(postevent: isMouseRelease, imediate: imediatly);
                    OffOutlineBlock(_listBlockGroupMoving[i]);
                }
                _listBlockGroupMoving.Clear();
                _blockGroup = null;
                this.PostEvent(EventID.ReleaseBlock);
            }
        }

        public void AddBlock(BlockGroup blockGroup)
        {
            _blockCount++;
            if (!_listBlockGroup.Contains(blockGroup))
            {
                _listBlockGroup.Add(blockGroup);
            }
        }

        public void AddColor(ColorId colorId)
        {
            ListColorLeft.Add(colorId);
        }

        public void RemoveBlock(BlockGroup blockGroup)
        {
            if (blockGroup.ColorId == ColorId.Black)
            {
                return;
            }
            _blockCount--;

            if (_listBlockGroup.Contains(blockGroup))
            {
                _listBlockGroup.Remove(blockGroup);

                if (blockGroup.TypeGate == TypeGate.None)
                {
                    ListColorLeft.Remove(blockGroup.ColorId);
                }
            }

            if (_blockCount == 0)
            {
                GameManager.Instance.Victory();
                // GameData.Instance.CollectItem(new CurrencyInfo(ItemResourceType.Heart, 1), true,
                //     AnalyticID.LocationTracking.victory_popup);
                //GameData.Instance.CollectItem(new CurrencyInfo(ItemResourceType.Coin, 200), true,
                //    AnalyticID.LocationTracking.victory_popup);

                this.PostEvent(EventID.UpdateData);
            }
        }

        public void DoneMagnet()
        {
            _isMagiclighting = false;
            _isBreakingByMagic = false;
        }

        public bool CheckHaveBlock(ColorId color)
        {
            var haveBlock = _listColorLeft.Any(colorId => colorId == color);
            return haveBlock;
        }
    }
}