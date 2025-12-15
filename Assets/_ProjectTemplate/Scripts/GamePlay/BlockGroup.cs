using System.Collections.Generic;
using _ProjectTemplate.SO;
using _ProjectTemplate.UI;
using DatdevUlts.Ults;
using DG.Tweening;
using GameTool.Assistants.DesignPattern;
using GameTool.Audio.Scripts;
using GameToolSample.Audio;
using GameToolSample.Scripts.Enum;
using TMPro;
using UnityEditor;
using UnityEngine;
using VInspector;

namespace _ProjectTemplate.GamePlay
{
    public enum IdBlock
    {
        b_1_3,
        b_1_3_rotate,
        b_2,
        b_2_rotate,
        b_2_2,
        b_dot,
        b_L,
        b_L_90,
        b_L_180,
        b_L_270,
        b_L_revert,
        b_L_revert_90,
        b_L_revert_180,
        b_L_revert_270,
        b_L_short,
        b_L_short_90,
        b_L_short_180,
        b_L_short_270,
        b_plus
    }

    public class BlockGroup : MonoBehaviour
    {
        [Header("GD")] [Foldout("GD")] [SerializeField]
        private ColorId _colorId;

        [SerializeField] private int _iceCount;
        [SerializeField] private ColorId _colorIdChild = ColorId.none;

        [Header("DEV")] [Foldout("DEV")] [SerializeField]
        private IdBlock _idBlock;

        [SerializeField] private Transform _pivot;
        [SerializeField] private Transform _pivotRender;
        [SerializeField] private TextMeshPro _text;
        [SerializeField] private TypeGate _typeGate = TypeGate.None;
        [SerializeField] private Rigidbody2D _rigidbody2D;
        [SerializeField] private List<MeshRenderer> _listMeshRdrOutline = new List<MeshRenderer>();
        [SerializeField] private List<MeshRenderer> _listMeshRdrColor = new List<MeshRenderer>();
        [SerializeField] private MeshRenderer _meshRdrGlass;
        [SerializeField] private MeshRenderer _meshRdrLiquid;
        [SerializeField] private List<MeshRenderer> _listStarRenderers = new List<MeshRenderer>();
        [SerializeField] private GameObject _child;
        [SerializeField] private GameObject _star;
        [SerializeField] private GameObject _layerObject;
        [SerializeField] private GameObject _freezeObject;
        [SerializeField] private MeshRenderer _layerGlass;
        [SerializeField] private MeshRenderer _layerBorder;
        [SerializeField] private List<ParticleSystem> _listParticleSystemBubbleBurst;
        [SerializeField] private List<GameObject> _listCollider = new List<GameObject>();
        [SerializeField] bool _isLock;
        [SerializeField] private int _countLock;
        [SerializeField] bool _isKey;
        [SerializeField] List<BlockGroup> _stickGroup = new List<BlockGroup>();
        [SerializeField] private LiquidController _liquidController;
        [SerializeField] private int _maxAmount;
        [SerializeField] private float _maxFill;
        [SerializeField] private float _zeroFill;
        [SerializeField] private float _maxFillReal;
        [SerializeField] private float _zeroFillReal;
        [SerializeField] private float _fullHeight = 4;
        [SerializeField] private float _woobleA = 0.3f;

        [Tooltip("Ví dự ăn theo chiều dọc thì check chiều Y")] [SerializeField]
        private Vector2Int _size;

        [EndFoldout] private float _currentAmount;
        private float _currentAnimFill;
        private float _currentAnimAmount;
        private bool _isProunding;

        public int IceCount => _iceCount;

        public int MaxAmount => _maxAmount;

        public List<MeshRenderer> ListMeshRdrOutline => _listMeshRdrOutline;

        private static List<Collider2D> _colliders = new List<Collider2D>();
        private static readonly int FillAmountShaderId = Shader.PropertyToID("_FillAmount");


        private Transform _cell;
        private Transform _parentDefault;

        private bool _collected = false;
        private bool _autoAddColor = true;

        public bool IsProunding
        {
            get => _isProunding;
            set => _isProunding = value;
        }

        public TypeGate TypeGate => _typeGate;

        public ColorId ColorIdChild
        {
            get => _colorIdChild;
            set => _colorIdChild = value;
        }

        public IdBlock IDBlock
        {
            get => _idBlock;
            set => _idBlock = value;
        }

        public bool Collected
        {
            get => _collected;
            set => _collected = value;
        }

        public Transform PivotRender => _pivotRender;

        public Transform Pivot => _pivot;

        public ColorId ColorId
        {
            get => _colorId;
            set => _colorId = value;
        }

        public Rigidbody2D Rigidbody2D
        {
            get => _rigidbody2D;
            set => _rigidbody2D = value;
        }

        public Transform ParentDefault => _parentDefault;

        public bool CanNotDrag => _iceCount > 0 || (_isLock) || IsProunding;

        public int StickGroupCount => _stickGroup.Count;
        public List<BlockGroup> StickGroup
        {
            get => _stickGroup;
            set => _stickGroup = value;
        }
#if UNITY_EDITOR
        [Button]
        public void CheckBlock()
        {
            _star.SetActive(_typeGate == TypeGate.Star);

            var dir = GetDirection();
            if (dir)
            {
                var dirTf = dir.transform;
                if (Vector2.Angle(dirTf.up, Vector2.up) < 25 || Vector2.Angle(dirTf.up, Vector2.up) > 155)
                {
                    _rigidbody2D.constraints =
                        RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
                }
                else
                {
                    _rigidbody2D.constraints =
                        RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionY;
                }
            }
            else
            {
                _rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
            }

            _listMeshRdrColor.ForEach(meshRenderer =>
            {
                meshRenderer.sharedMaterial = GetMatBlock();
                EditorUtility.SetDirty(meshRenderer);
            });

            _meshRdrGlass.sharedMaterial = GetMatGlass();
            EditorUtility.SetDirty(_meshRdrGlass);

            _meshRdrLiquid.sharedMaterial = GetMatLiquid();
            EditorUtility.SetDirty(_meshRdrLiquid);


            if (_colorIdChild != ColorId.none)
            {
                _meshRdrGlass.gameObject.SetActive(false);
                var block = _layerObject;
                block.gameObject.SetActive(true);

                _layerGlass.sharedMaterial = ColorInfoCollection.Instance.DictColorInfos[_colorId].MaterialGlass;
                _layerBorder.sharedMaterial = ColorInfoCollection.Instance.DictColorInfos[_colorId].MaterialBlock;
            }
            else
            {
                var block = _layerObject;
                block.gameObject.SetActive(false);
                _meshRdrGlass.gameObject.SetActive(true);
            }

            if (_iceCount > 0)
            {
                _text.text = _iceCount.ToString();
                _text.gameObject.SetActive(true);
                _freezeObject.gameObject.SetActive(true);
                EditorUtility.SetDirty(_text);
                EditorUtility.SetDirty(_freezeObject);
                EditorUtility.SetDirty(_text.gameObject);
            }
            else
            {
                _freezeObject.gameObject.SetActive(false);
                EditorUtility.SetDirty(_freezeObject);
            }

            if (_isLock)
            {
                string assetPath = "";
                Debug.LogError(_idBlock);
                switch ((int)_idBlock)
                {
                    case 0:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock 1.prefab";
                        break;
                    case 3:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock 2.prefab";
                        break;
                    case 5:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock 3.prefab";
                        break;
                    case 7:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock Square.prefab";
                        break;
                    case 8:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock Square.prefab";
                        break;
                    case 10:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock L.prefab";
                        break;
                    case 12:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock L.prefab";
                        break;
                    case 13:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock T.prefab";
                        break;
                    case 15:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/LockPlus.prefab";
                        break;
                    case 18:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Lock T.prefab";
                        break;
                    case 20:
                        assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/LockPlus.prefab";
                        break;
                }

                if (assetPath != "")
                {
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                    GameObject gameObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab, transform);
                    gameObject.transform.localPosition = new Vector3(0, 0, -0.25f);
                }
            }


            EditorUtility.SetDirty(this);
        }
#endif

        private void Awake()
        {
            if (_colorId != ColorId.Black)
            {
                GameplayManager.Instance.AddBlock(this);
            }

            if (!LevelController.Instance.ListBlock.Contains(this))
            {
                LevelController.Instance.ListBlock.Add(this);
            }
            CheckDir();

            _currentAnimFill = _zeroFill;
        }

        private void Start()
        {
            SetPosRelease(true);
            _parentDefault = transform.parent;
            float fractionalPart = Mathf.Repeat(transform.localEulerAngles.z / 180f, 1f);
            if (fractionalPart < 0.75f && fractionalPart > 0.25f) // Example condition
            {
                (_size.x, _size.y) = (_size.y, _size.x);
            }

            if (_autoAddColor)
            {
                if (_typeGate == TypeGate.None)
                {
                    GameplayManager.Instance.AddColor(_colorId);
                }

                if (_colorIdChild != ColorId.none)
                {
                    GameplayManager.Instance.AddColor(_colorIdChild);
                }
            }

            this.RegisterListener(EventID.CollectBlock, OnCollectBlock);

            UpdateLiquidFill();
        }

        private void OnDestroy()
        {
            this.RemoveListener(EventID.CollectBlock, OnCollectBlock);
        }

        private void OnCollectBlock(Component arg1, object[] arg2)
        {
            if (_iceCount > 0)
            {
                _iceCount--;
                _text.text = _iceCount.ToString();
                if (_iceCount <= 0)
                {
                    _text.gameObject.SetActive(false);
                    _freezeObject.gameObject.SetActive(false);
                }
            }
        }

        public void SetColor()
        {
            _listMeshRdrColor.ForEach(meshRenderer =>
            {
                meshRenderer.sharedMaterial = GetMatBlock();
#if UNITY_EDITOR
                EditorUtility.SetDirty(meshRenderer);
#endif
            });

            _meshRdrGlass.sharedMaterial = GetMatGlass();
#if UNITY_EDITOR
            EditorUtility.SetDirty(_meshRdrGlass);
#endif

            _meshRdrLiquid.sharedMaterial = GetMatLiquid();
#if UNITY_EDITOR
            EditorUtility.SetDirty(_meshRdrLiquid);
#endif
        }

        public void MoveStickGroup()
        {
            transform.parent = _parentDefault;
            if (!Rigidbody2D)
            {
                var rigid = gameObject.AddComponent<Rigidbody2D>();
                Rigidbody2D = rigid;
                Rigidbody2D.isKinematic = true;
                Rigidbody2D.freezeRotation = true;
                Rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }

            BringSticks();
        }

        public void BringSticks()
        {
            for (int i = 0; i < _stickGroup.Count; i++)
            {
                if (_stickGroup[i].transform == GameplayManager.Instance.BlockGroup.transform)
                {
                    continue;
                }

                if (_stickGroup[i].transform.parent == GameplayManager.Instance.BlockGroup.transform)
                {
                    continue;
                }

                _stickGroup[i].transform.parent = GameplayManager.Instance.BlockGroup.transform;
                Destroy(_stickGroup[i].Rigidbody2D);
                _stickGroup[i].BringSticks();
            }
        }

        public GameObject GetDirection()
        {
            foreach (Transform child in _pivotRender)
            {
                if (child.CompareTag("Direction"))
                {
                    return child.gameObject;
                }
            }

            return null;
        }

        private Material GetMatGlass()
        {
            var mat = ColorInfoCollection.Instance.DictColorInfos[_colorId].MaterialGlass;

            if (_colorIdChild != ColorId.none)
            {
                mat = ColorInfoCollection.Instance.DictColorInfos[_colorIdChild].MaterialGlass;
            }

            return mat;
        }

        private Material GetMatLiquid()
        {
            var mat = ColorInfoCollection.Instance.DictColorInfos[_colorId].MaterialLiquid;
            return mat;
        }

        private Material GetMatBlock()
        {
            var mat = ColorInfoCollection.Instance.DictColorInfos[_colorId].MaterialBlock;

            if (_colorIdChild != ColorId.none)
            {
                mat = ColorInfoCollection.Instance.DictColorInfos[_colorIdChild].MaterialBlock;
            }

            return mat;
        }

        public void SetPosRelease(bool imediate = false, bool postevent = false)
        {
            GameplayManager.Instance.ListCell.ForEach(cell =>
            {
                if (!_cell)
                {
                    _cell = cell.transform;
                }
                else if ((cell.transform.position - _pivot.transform.position).magnitude <
                         (_cell.transform.position - _pivot.transform.position).magnitude)
                {
                    _cell = cell.transform;
                }
            });

            if (imediate)
            {
                transform.position = transform.position + _cell.position - _pivot.position;
                if (postevent)
                {
                    this.PostEvent(EventID.BlockMove, this);
                }
            }
            else
            {
                transform.DOKill();

                transform.DOMove(transform.position + _cell.position - _pivot.position, 0.1f).OnComplete(() =>
                {
                    if (postevent)
                    {
                        this.PostEvent(EventID.BlockMove, this);
                    }
                });
            }
        }

        public void Vibrate()
        {
            transform.DOScale(0.9f, 0.1f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                transform.DOScale(1.1f, 0.1f).SetEase(Ease.InQuad).OnComplete(() => { transform.DOScale(1, 0.1f).SetEase(Ease.OutBack); });
            });
        }

        public void CollectByBooster()
        {
            LevelController.Instance.CollectByBooster(_maxAmount - _currentAmount, _colorId);
            Collect();
        }

        public void ProudWater(Gate gate)
        {
            IsProunding = true;
            float speedMul = 1 / 6f;
            var amount = Mathf.Min(gate.ListLiquidData[0].Amount, _maxAmount - _currentAmount);
            _currentAmount += amount;
            var duration = amount * speedMul * 2;
            var col = _listCollider.GetEst((comparing, est) =>
            {
                if ((Mathf.Abs(comparing.transform.position.x - gate.transform.position.x) -
                     Mathf.Abs(est.transform.position.x - gate.transform.position.x)) < -0.1f)
                {
                    return true;
                }

                if (Mathf.Approximately(Mathf.Abs(comparing.transform.position.x - gate.transform.position.x) -
                                        Mathf.Abs(est.transform.position.x - gate.transform.position.x), 0f))
                {
                    if (comparing.transform.position.y < est.transform.position.y)
                    {
                        return true;
                    }
                }


                return false;
            });

            var height = gate.transform.position.y - col.transform.position.y;
            var delay = height + 1f;
            delay -= _fullHeight * (_currentAmount - amount) / _maxAmount;
            delay *= speedMul / 2;

            delay = Mathf.Clamp(delay, 0, duration / 3);

            gate.Proud(amount, duration, this, delay, height / 2);

            _liquidController.Proud(duration);
            DOVirtual.Float(_currentAnimAmount, _currentAmount, duration, value => { _currentAnimAmount = value; })
                .SetDelay(delay / 2).SetEase(Ease.Linear);

            var fill = GetFill();
            DOVirtual.Float(_currentAnimFill, fill, duration, value =>
            {
                _currentAnimFill = value;
                UpdateLiquidFill();
            }).SetDelay(delay / 2).OnStart(() =>
            {
                if (amount <= 2)
                {
                    AudioManager.Instance.Shot(eSoundName.p_short, 2f);
                }
                else
                {
                    AudioManager.Instance.Shot(eSoundName.p_long, 2f);
                }
                _listParticleSystemBubbleBurst.ForEach(system => system.gameObject.SetActive(false));
                _listParticleSystemBubbleBurst.ForEach(system => system.Clear());
                _listParticleSystemBubbleBurst.ForEach(system => system.gameObject.SetActive(true));
                _listParticleSystemBubbleBurst.ForEach(system => system.Play());
            }).OnComplete(() =>
            {
                _listParticleSystemBubbleBurst.ForEach(system => system.Stop());

                if (_currentAmount == _maxAmount)
                {
                    _meshRdrLiquid.material.SetVector(FillAmountShaderId, new Vector4(0, 10, 0, 0));
                    _liquidController.FillFull();
                    Collect();
                }

                if (!gate.CurrentWaterFall)
                {
                    IsProunding = false;
                }
            });
        }

        public float GetFill()
        {
            if (_currentAmount == 0)
            {
                return _zeroFill;
            }

            if (_currentAmount == _maxAmount)
            {
                return _maxFill;
            }

            var currentAnimAmount = (float)_currentAmount / _maxAmount;
            return Mathf.Lerp(_zeroFillReal, _maxFillReal, currentAnimAmount);
        }

        private void UpdateLiquidFill()
        {
            var currentAnimAmount = _currentAnimAmount / _maxAmount;
            var amount = _currentAnimFill;

            float t;
            if (currentAnimAmount < 0.5f)
            {
                t = Mathf.InverseLerp(0, 0.5f, currentAnimAmount);
            }
            else
            {
                t = Mathf.InverseLerp(1, 0.5f, currentAnimAmount);
            }

            t *= _woobleA;
            _liquidController._MaxWobble = t;


            _meshRdrLiquid.material.SetVector(FillAmountShaderId, new Vector4(0, amount, 0, 0));
        }

        public void Collect()
        {
            AudioManager.Instance.Shot(eSoundName.CollectBlock);
            transform.parent = _parentDefault;
            if (!Rigidbody2D)
            {
                var rigid = gameObject.AddComponent<Rigidbody2D>();
                Rigidbody2D = rigid;
                Rigidbody2D.isKinematic = true;
                Rigidbody2D.freezeRotation = true;
                Rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }

            for (int i = 0; i < _stickGroup.Count; i++)
            {
                var blockGroup = _stickGroup[i];
                if (blockGroup.transform.parent == transform)
                {
                    blockGroup.transform.parent = blockGroup._parentDefault;
                }

                if (blockGroup != GameplayManager.Instance.BlockGroup &&
                    !blockGroup.StickGroup.Contains(GameplayManager.Instance.BlockGroup))
                {
                    blockGroup.transform.parent = blockGroup._parentDefault;
                    GameplayManager.Instance.ReleaseBlock(blockGroup);
                }

                blockGroup._stickGroup.Remove(this);
            }

            _stickGroup.Clear();
            GameplayManager.Instance.ListBlockGroupMoving.Remove(this);
            
            Collected = true;
            GameplayManager.Instance.RemoveBlock(this);


            this.PostEvent(EventID.CollectBlock, this, null);

            transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).OnComplete(() => { gameObject.SetActive(false); })
                .SetDelay(0.2f);
        }

        /// <param name="dir">Chiều ăn</param>
        public int GetSize(Vector2 dir)
        {
            if (Vector2.Angle(dir, Vector2.up) == 0 || Vector2.Angle(dir, Vector2.down) == 0)
            {
                return _size.y;
            }

            return _size.x;
        }

        public void CheckDir()
        {
        }
    }
}