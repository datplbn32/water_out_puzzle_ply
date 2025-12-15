using System;
using System.Collections.Generic;
using _ProjectTemplate.SO;
using _ProjectTemplate.UI;
using DatdevUlts.Ults;
using DG.Tweening;
using GameTool.Assistants.DesignPattern;
using GameToolSample.Scripts.Enum;
using TMPro;
using UnityEditor;
using UnityEngine;
using VInspector;

namespace _ProjectTemplate.GamePlay
{
    public class Gate : MonoBehaviour
    {
        private static readonly int BaseColorShaderId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorShaderId = Shader.PropertyToID("_EmissionColor");
        private static readonly int CutAlphaShaderId = Shader.PropertyToID("_CutAlpha");
        private static readonly int CutAlphaInvertShaderId = Shader.PropertyToID("_CutAlphaInvert");
        private static readonly int MaxCutNoiseShaderId = Shader.PropertyToID("_MaxCutNoise");
        private static readonly int MinCutNoiseShaderId = Shader.PropertyToID("_MinCutNoise");
        private static readonly int SColor = Shader.PropertyToID("_SColor");

        [Header("GD")] [Foldout("GD")] [SerializeField]
        private List<LiquidData> _listLiquidData = new List<LiquidData>();

        [EndFoldout] [Header("DEV")] [Foldout("DEV")] [SerializeField]
        private ColorId _colorId;

        [SerializeField] private TypeGate _typeGate = TypeGate.None;
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private Transform _parentParticle;
        [SerializeField] private List<ParticleBlockSpawner> _listCheck = new List<ParticleBlockSpawner>();
        [SerializeField] private int _countIce;
        [SerializeField] private GameObject _star;
        [SerializeField] private bool _isCloseMetalGate = true;
        [SerializeField] private SkinnedMeshRenderer _metalGate;
        [SerializeField] private TextMeshPro _textIce;

        [SerializeField] private LiquidPipe _liquidPipePref;
        [SerializeField] private List<LiquidPipe> _listLiquidPipe = new List<LiquidPipe>();
        [SerializeField] private Transform _liquidPipeParent;
        [SerializeField] private MeshRenderer _pileBorder;
        [SerializeField] private List<WaterFall> _listWaterFall = new List<WaterFall>();
        [SerializeField] private bool _isDestroying;
        [EndFoldout] private WaterFall _currentWaterFall;
        
        private LiquidPipe _liquidPipeLast;

        public WaterFall CurrentWaterFall => _currentWaterFall;

        public List<LiquidData> ListLiquidData => _listLiquidData;

        private Tween _tweenMetalGate;
        private bool _isLockByGateJump;

        private const float _closeMetalValue = 0;
        private const float _openMetalValue = 100;

        public ColorId ColorId
        {
            get => _colorId;
            set => _colorId = value;
        }

        public bool IsLockByGateJump
        {
            get => _isLockByGateJump;
            set => _isLockByGateJump = value;
        }

        public MeshRenderer MeshRenderer => _meshRenderer;

        public int GateWidth => _listCheck.Count;

#if UNITY_EDITOR
        [Button]
        public void GD_SetupGate()
        {
            if (ListLiquidData.Count == 0)
            {
                _colorId = ColorId.none;
            }
            else
            {
                _colorId = ListLiquidData[0].ColorId;
            }

            if (_meshRenderer)
            {
                UpdateMaterial();
                EditorUtility.SetDirty(this);
            }

            if (_star)
            {
                _star.SetActive(_typeGate == TypeGate.Star);
                EditorUtility.SetDirty(_star);
            }

            if (_metalGate)
            {
                _metalGate.gameObject.SetActive(_typeGate == TypeGate.MetalGate);
                _metalGate.SetBlendShapeWeight(0, _isCloseMetalGate ? _closeMetalValue : _openMetalValue);
                EditorUtility.SetDirty(_metalGate);
            }


            float startPos = 0;
            _listLiquidPipe.ForEach(pipe => DestroyImmediate(pipe.gameObject));
            _listLiquidPipe.Clear();

            for (int i = 0; i < _listLiquidData.Count; i++)
            {
                var item = (LiquidPipe)PrefabUtility.InstantiatePrefab(_liquidPipePref, _liquidPipeParent);
                item.SetColor(_listLiquidData[i].ColorId);
                item.SetAmount(_listLiquidData[i].Amount, startPos);
                _listLiquidPipe.Add(item);
                startPos -= _listLiquidData[i].Amount * 2;
            }

            EditorUtility.SetDirty(this);
        }
#endif

        private void Start()
        {
            float startPos = 0;
            for (int i = 0; i < _listLiquidData.Count; i++)
            {
                startPos -= _listLiquidData[i].Amount * 2;
            }
            // var liquid = Instantiate(_liquidPipePref, _liquidPipeParent);
            // liquid.SetColor(ColorId.none);
            // liquid.SetAmount(50, startPos);
            // _listLiquidPipe.Add(liquid);
            _liquidPipeLast = _listLiquidPipe[_listLiquidPipe.Count - 1];
            
            if (Vector3.Angle(transform.forward, Vector3.up) <= 10)
            {
                _currentWaterFall = _listWaterFall[2];
            }
            else if (Vector3.Angle(transform.forward, Vector3.left) <= 10)
            {
                _currentWaterFall = _listWaterFall[0];
            }
            else if (Vector3.Angle(transform.forward, Vector3.right) <= 10)
            {
                _currentWaterFall = _listWaterFall[1];
            }
            else if (Vector3.Angle(transform.forward, Vector3.down) <= 10)
            {
            }

            if (_currentWaterFall)
            {
                _currentWaterFall.gameObject.SetActive(true);
            }
            
            foreach (var spawner in _listCheck)
            {
                spawner.Gate = this;
            }

            if (_metalGate)
            {
                _metalGate.SetBlendShapeWeight(0, _isCloseMetalGate ? _closeMetalValue : _openMetalValue);
            }
        }

        private void OnEnable()
        {
            this.RegisterListener(EventID.BlockMove, OnBlockMove);
            this.RegisterListener(EventID.CheckGate, HandleCheckGate);
            this.RegisterListener(EventID.CollectBlock, OnCollectBlock);
        }

        private void OnCollectBlock(Component arg1, object[] arg2)
        {
            _countIce--;
            if (_textIce)
            {
                _textIce.text = _countIce.ToString();
            }

            if (_countIce == 0)
            {
                UpdateMaterial();
            }
        }

        private void HandleCheckGate(Component component, object[] arg2)
        {
            _isCloseMetalGate = !_isCloseMetalGate;
            if (_isDestroying) return;
            AnimMetalGate();
        }

        private void OnDisable()
        {
            this.RemoveListener(EventID.BlockMove, OnBlockMove);
            this.RemoveListener(EventID.CheckGate, HandleCheckGate);
            this.RemoveListener(EventID.CollectBlock, OnCollectBlock);
        }

        private void UpdateMaterial()
        {
            var mats = _meshRenderer.sharedMaterials;
            mats[0] = ColorInfoCollection.Instance.GetColorInfo(_colorId).MaterialBlock;
            if (_countIce > 0)
            {
                mats[0] = ColorInfoCollection.Instance.IceMat;
                _textIce.transform.rotation = Quaternion.identity;
            }

            if (_textIce)
            {
                _textIce.text = _countIce.ToString();
                _textIce.gameObject.SetActive(_countIce > 0);
            }

            _meshRenderer.sharedMaterials = mats;
        }

        public void OnBlockMove(Component component, object[] objects)
        {
            if (_countIce > 0)
            {
                return;
            }

            if (IsLockByGateJump)
            {
                return;
            }

            var blockGroup = (BlockGroup)objects[0];

            if (blockGroup.ColorId != _colorId)
            {
                return;
            }

            if (blockGroup.Collected)
            {
                return;
            }

            if (blockGroup.IsProunding)
            {
                return;
            }

            int sizeCorrect = 0;


            bool _canCollect = false;
            foreach (var check in _listCheck)
            {
                if (!check)
                {
                    continue;
                }

                var vec = (check.transform.up);
                vec = vec.normalized * GameplayManager.Instance.GateParent.localScale.x;
                var o1 = check.transform.position + check.transform.right * 0.25f;
                var hit2D_1 = Physics2D.Raycast(o1, vec,
                    10,
                    LayerMask.GetMask("BlockGr"));
                var o2 = check.transform.position - check.transform.right * 0.25f;
                var hit2D_2 = Physics2D.Raycast(o2, vec,
                    10,
                    LayerMask.GetMask("BlockGr"));

                for (int i = 0; i < 2; i++)
                {
                    RaycastHit2D hit2D;
                    Vector3 o;
                    if (i == 0)
                    {
                        hit2D = hit2D_1;
                        o = o1;
                    }
                    else
                    {
                        hit2D = hit2D_2;
                        o = o2;
                    }

                    if (!hit2D.collider)
                    {
                        continue;
                    }

                    var cell = hit2D.collider.GetComponent<Block>();
                    var block = cell.BlockGroup;
                    if (block)
                    {
                        if (block == blockGroup)
                        {
                            if ((cell.transform.position - o).magnitude <= 1.2f)
                            {
                                _canCollect = true;
                            }

                            sizeCorrect++;

                            bool isCorrectType = true;
                            if (block.TypeGate != TypeGate.None)
                            {
                                if (block.TypeGate != _typeGate)
                                {
                                    isCorrectType = false;
                                }
                            }
                            else
                            {
                                if (_isCloseMetalGate && _typeGate == TypeGate.MetalGate)
                                {
                                    isCorrectType = false;
                                }
                            }

                            if (sizeCorrect >= 2 && _canCollect && isCorrectType)
                            {
                                if (!_isDestroying)
                                {
                                    _isDestroying = true;
                                }

                                this.PostEvent(EventID.CheckGate);
                                GameplayManager.Instance.ReleaseBlock(block);
                                block.ProudWater(this);

                                return;
                            }
                        }
                        else
                        {
                            sizeCorrect = 0;
                        }
                    }
                }
            }
        }

        private void AnimMetalGate()
        {
            if (_typeGate != TypeGate.MetalGate || !_metalGate) return;

            if (_tweenMetalGate != null)
            {
                _tweenMetalGate.Kill();
            }

            float startKey1 = _metalGate.GetBlendShapeWeight(0);
            if (_isCloseMetalGate)
            {
                _tweenMetalGate = DOTween.To(() => startKey1, x => startKey1 = x, _closeMetalValue, 0.2f).OnUpdate(() =>
                {
                    _metalGate.SetBlendShapeWeight(0, startKey1);
                });
            }
            else
            {
                _tweenMetalGate = DOTween.To(() => startKey1, x => startKey1 = x, _openMetalValue, 0.2f).OnUpdate(() =>
                {
                    _metalGate.SetBlendShapeWeight(0, startKey1);
                });
            }
        }

        public void ProudByBooster(float amount, float duration, int indexLiquid = 0)
        {
            _listLiquidData[indexLiquid].Amount -= amount;

            var liquidPipe = _listLiquidPipe[indexLiquid];
            liquidPipe.transform.DOScaleZ(_listLiquidData[indexLiquid].Amount, duration).SetDelay(0.1f)
                .SetEase(Ease.Linear).OnComplete(() =>
                {
                    if (Mathf.Approximately(liquidPipe.transform.localScale.z, 0f))
                    {
                        liquidPipe.gameObject.SetActive(false);
                    }

                    var materialBlock = ColorInfoCollection.Instance.GetColorInfo(_colorId).MaterialBlock;
                    DOVirtual.Color(_meshRenderer.material.GetColor(BaseColorShaderId),
                        materialBlock.GetColor(BaseColorShaderId), 0.3f,
                        value => { _meshRenderer.material.SetColor(BaseColorShaderId, value); });

                    DOVirtual.Color(_meshRenderer.material.GetColor(EmissionColorShaderId),
                        materialBlock.GetColor(EmissionColorShaderId),
                        0.3f,
                        value => { _meshRenderer.material.SetColor(EmissionColorShaderId, value); });

                    DOVirtual.Color(_meshRenderer.material.GetColor(SColor), materialBlock.GetColor(SColor),
                        0.3f,
                        value => { _meshRenderer.material.SetColor(SColor, value); });

                    if (_colorId == ColorId.none)
                    {
                        EmptyPipe();
                    }
                });

            for (int i = indexLiquid + 1; i < _listLiquidPipe.Count; i++)
            {
                _listLiquidPipe[i].transform
                    .DOLocalMoveZ(_listLiquidPipe[i].transform.localPosition.z + amount * 2, duration)
                    .SetEase(Ease.Linear).SetDelay(0.1f);
            }

            if (_listLiquidData[indexLiquid].Amount <= 0)
            {
                _listLiquidData.RemoveAt(indexLiquid);
                _listLiquidPipe.RemoveAt(indexLiquid);
            }

            if (ListLiquidData.Count > 0)
            {
                _colorId = ListLiquidData[0].ColorId;
            }
            else
            {
                _colorId = ColorId.none;
            }
        }

        private void EmptyPipe()
        {
            var color = _pileBorder.material.GetColor(BaseColorShaderId);
            var colorTo = new Color(color.r, color.g, color.b, 100 / 255f);
            DOVirtual.Color(color, colorTo,
                0.3f,
                value => { _pileBorder.material.SetColor(BaseColorShaderId, value); });
            DOVirtual.Color(_liquidPipeLast.MeshRenderer.material.GetColor(BaseColorShaderId), new Color(1,1,1,0),
                0.3f,
                value => { _liquidPipeLast.MeshRenderer.material.SetColor(BaseColorShaderId, value); });
        }

        public void Proud(float amount, float duration, BlockGroup blockGroup, float delay, float height,
            int indexLiquid = 0)
        {
            _listLiquidData[indexLiquid].Amount -= amount;


            var liquidPipe = _listLiquidPipe[indexLiquid];
            liquidPipe.transform.DOScaleZ(_listLiquidData[indexLiquid].Amount, duration).SetDelay(0.1f)
                .SetEase(Ease.Linear).OnComplete(() =>
                {
                    if (Mathf.Approximately(liquidPipe.transform.localScale.z, 0f))
                    {
                        liquidPipe.gameObject.SetActive(false);
                    }

                    if (!_currentWaterFall)
                    {
                        var materialBlock = ColorInfoCollection.Instance.GetColorInfo(_colorId).MaterialBlock;
                        DOVirtual.Color(_meshRenderer.material.GetColor(BaseColorShaderId),
                            materialBlock.GetColor(BaseColorShaderId), 0.3f,
                            value => { _meshRenderer.material.SetColor(BaseColorShaderId, value); });

                        DOVirtual.Color(_meshRenderer.material.GetColor(EmissionColorShaderId),
                            materialBlock.GetColor(EmissionColorShaderId),
                            0.3f,
                            value => { _meshRenderer.material.SetColor(EmissionColorShaderId, value); });

                        DOVirtual.Color(_meshRenderer.material.GetColor(SColor), materialBlock.GetColor(SColor),
                            0.3f,
                            value => { _meshRenderer.material.SetColor(SColor, value); });

                        if (_colorId == ColorId.none)
                        {
                            EmptyPipe();
                        }
                    }
                });
            for (int i = indexLiquid + 1; i < _listLiquidPipe.Count; i++)
            {
                _listLiquidPipe[i].transform
                    .DOLocalMoveZ(_listLiquidPipe[i].transform.localPosition.z + amount * 2, duration)
                    .SetEase(Ease.Linear).SetDelay(0.1f);
            }

            if (_currentWaterFall)
            {
                _currentWaterFall.SetColor(_listLiquidData[indexLiquid].ColorId);
                //_currentWaterFall.gameObject.SetActive(true);
                height -= _currentWaterFall.OffsetCell;
                var index = Mathf.RoundToInt(height);
                var invert = _currentWaterFall.ListFallValue[index];
                var valueCut = 1 - invert;
                
                // this.DelayedCall(0.02f, () =>
                // {
                //     _currentWaterFall.MeshRenderer.material.SetFloat(CutAlphaShaderId, 0);
                //     _currentWaterFall.MeshRenderer.material.SetFloat(CutAlphaInvertShaderId, 1);
                // });
                
                
                DOVirtual.Float(1, invert, delay,
                        value =>
                        {
                            _currentWaterFall.MeshRenderer.material.SetFloat(CutAlphaInvertShaderId, value);
                            _currentWaterFall.MeshRenderer.material.SetFloat(MaxCutNoiseShaderId, 1 - value);
                            _currentWaterFall.MeshRenderer.material.SetFloat(MinCutNoiseShaderId, 1 - value - 0.05f);
                        }).SetEase(Ease.Linear).SetDelay(0.1f)
                    .OnComplete(() =>
                    {
                        DOVirtual.Float(MinCutNoiseShaderId, MaxCutNoiseShaderId, delay,
                            value => { _currentWaterFall.MeshRenderer.material.SetFloat(MinCutNoiseShaderId, value); });
                        this.DelayedCall(duration - delay, () =>
                        {
                            var materialBlock = ColorInfoCollection.Instance.GetColorInfo(_colorId).MaterialBlock;
                            DOVirtual.Color(_meshRenderer.material.GetColor(BaseColorShaderId),
                                materialBlock.GetColor(BaseColorShaderId), 0.3f,
                                value => { _meshRenderer.material.SetColor(BaseColorShaderId, value); });
                
                            DOVirtual.Color(_meshRenderer.material.GetColor(EmissionColorShaderId),
                                materialBlock.GetColor(EmissionColorShaderId),
                                0.3f,
                                value => { _meshRenderer.material.SetColor(EmissionColorShaderId, value); });
                
                            DOVirtual.Color(_meshRenderer.material.GetColor(SColor), materialBlock.GetColor(SColor),
                                0.3f,
                                value => { _meshRenderer.material.SetColor(SColor, value); });
                
                            DOVirtual.Float(0, valueCut, delay,
                                value =>
                                {
                                    _currentWaterFall.MeshRenderer.material.SetFloat(CutAlphaShaderId, value);
                                    _currentWaterFall.MeshRenderer.material.SetFloat(MinCutNoiseShaderId, value);
                                    _currentWaterFall.MeshRenderer.material.SetFloat(MaxCutNoiseShaderId, value + 0.1f);
                                }).SetEase(Ease.Linear).OnComplete(() =>
                            {
                                // _currentWaterFall.gameObject.SetActive(false);
                                blockGroup.IsProunding = false;
                            });
                
                            if (_colorId == ColorId.none)
                            {
                                EmptyPipe();
                            }
                        });
                    });
            }

            if (_listLiquidData[indexLiquid].Amount <= 0)
            {
                _listLiquidData.RemoveAt(indexLiquid);
                _listLiquidPipe.RemoveAt(indexLiquid);
            }

            if (ListLiquidData.Count > 0)
            {
                _colorId = ListLiquidData[0].ColorId;
            }
            else
            {
                _colorId = ColorId.none;
            }
        }

        public float GetLiquidFartest(ColorId colorId, out LiquidData liquidData, out int indexLiquid)
        {
            liquidData = null;
            indexLiquid = -1;
            for (int i = _listLiquidData.Count - 1; i >= 0; i--)
            {
                if (_listLiquidData[i].ColorId == colorId)
                {
                    liquidData = _listLiquidData[i];
                    indexLiquid = i;
                    break;
                }
            }

            float far = 0;
            for (int i = 0; i <= indexLiquid; i++)
            {
                far += _listLiquidData[i].Amount;
            }

            return far;
        }

        [Button]
        public void SetSSS()
        {
            _currentWaterFall.MeshRenderer.material.SetFloat(CutAlphaShaderId, 0);
            _currentWaterFall.MeshRenderer.material.SetFloat(CutAlphaInvertShaderId, 1);
        }
    }

    public enum TypeGate
    {
        None,
        Star,
        MetalGate
    }

    [Serializable]
    public class LiquidData
    {
        [SerializeField] private ColorId _colorId;
        [SerializeField] private float _amount;

        public ColorId ColorId
        {
            get => _colorId;
            set => _colorId = value;
        }

        public float Amount
        {
            get => _amount;
            set => _amount = value;
        }
    }
}