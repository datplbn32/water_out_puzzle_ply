using System.Collections.Generic;
using System.Linq;
using _ProjectTemplate.SO;
using DatdevUlts.Ults;
using GameTool.Assistants.DesignPattern;
using GameToolSample.Scripts.Enum;
using UnityEditor;
using UnityEngine;
using VInspector;

namespace _ProjectTemplate.GamePlay
{
    public class LevelController : SingletonMonoBehaviour<LevelController>
    {
        [SerializeField] private List<Transform> _listCell = new List<Transform>();
        [SerializeField] private List<BlockGroup> _listBlock = new List<BlockGroup>();
        [SerializeField] private List<MeshFilter> _listMeshFilters = new List<MeshFilter>();
        [SerializeField] private List<Gate> _listGate = new List<Gate>();
        [SerializeField] private float trueX = 6;
        [SerializeField] private float trueY = 8;
        [SerializeField] private Transform _cellParent;
        [SerializeField] private int _time;

        [SerializeField] private Renderer _bgRenderer;


        public List<MeshFilter> ListMeshFilters => _listMeshFilters;

        public List<Transform> ListCell => _listCell;
        public List<BlockGroup> ListBlock => _listBlock;

        public Renderer BgRenderer => _bgRenderer;

        public Transform CellParent => _cellParent;

        public int Time => _time;

        public List<Gate> ListGate => _listGate;


        private void Start()
        {
            this.RegisterListener(EventID.ChangeCamera, OnChangeCamera);
        }

        private void OnChangeCamera(Component arg1, object[] arg2)
        {
            CheckBg();
            CheckBg();
            CheckBg();
            CheckBg();
            CheckBg();

            this.DelayedCall(0.06f, () =>
            {
                CheckBg();
                CheckBg();
                CheckBg();
                CheckBg();
                CheckBg();
            });
        }

        private void OnDestroy()
        {
            this.RemoveListener(EventID.ChangeCamera, OnChangeCamera);
        }


        private void CheckBg()
        {
            // var vpMax = GameplayManager.Instance.Camera.WorldToViewportPoint(_listCorner[1].position);
            // var vpMin = GameplayManager.Instance.Camera.WorldToViewportPoint(_listCorner[3].position);
            //
            // var list = new List<float>() { vpMax.x, vpMax.y, vpMin.x, vpMin.y };
            // var est = list.GetEst((current, est) =>
            // {
            //     if (Mathf.Abs(current - 0.5f) < Mathf.Abs(est - 0.5f))
            //     {
            //         return true;
            //     }
            //
            //     return false;
            // });
            //
            // var scale = 1 / (Mathf.Abs(est - 0.5f) / 0.5f);
            // _bgRenderer.transform.localScale *= scale;
        }
#if UNITY_EDITOR
        [SerializeField] int width;
        [SerializeField] int height;

        [Button]
        public void CreateCell()
        {
            List<GameObject> listCellOld = new List<GameObject>();
            foreach (Transform tf in transform.GetChild(3))
            {
                if (tf.CompareTag("Cell"))
                {
                    listCellOld.Add(tf.gameObject);
                }
            }

            foreach (GameObject gameObject1 in listCellOld)
            {
                DestroyImmediate(gameObject1);
            }

            var assetPath = $"Assets/_ProjectTemplate/Prefabs/GamePlay/Square_Flat.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            int haflWidth = width / 2;
            int haflHeight = height / 2;
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    GameObject ins = (GameObject)PrefabUtility.InstantiatePrefab(prefab, transform.GetChild(3));
                    ins.transform.localPosition = new Vector3(width % 2 == 0 ? (haflWidth - i) * 2 - 1f : (haflWidth - i) * 2,
                        height % 2 == 0 ? (haflHeight - j) * 2 - 1f : (haflHeight - j) * 2, 0);
                    ins.transform.localRotation = Quaternion.Euler(0, 0, 0);
                }
            }

            CheckLevel();
        }

        [Button]
        public void CheckLevel()
        {
            _listCell.Clear();
            foreach (Transform child in _cellParent)
            {
                if (child.CompareTag("Cell"))
                {
                    _listCell.Add(child);
                }
            }

            _listBlock.Clear();
            GetComponentsInChildren(_listBlock);

            _listMeshFilters.Clear();
            var gates = _cellParent.GetComponentsInChildren<Gate>();
            _listMeshFilters.AddRange(gates.Select(gate => gate.MeshRenderer.GetComponent<MeshFilter>()));

            var blocks = _cellParent.GetComponentsInChildren<LongBlock>();
            _listMeshFilters.AddRange(blocks.Select(block => block.GetComponentInChildren<MeshFilter>()));

            _listGate.Clear();
            _listGate.AddRange(_cellParent.GetComponentsInChildren<Gate>());

            EditorUtility.SetDirty(this);
        }

        [Button]
        public void CheckWin()
        {
            Dictionary<ColorId, int> dictBlock = new Dictionary<ColorId, int>();
            _listBlock.ForEach(group =>
            {
                if (!dictBlock.ContainsKey(group.ColorId))
                {
                    dictBlock.Add(group.ColorId, 0);
                }

                if (group.ColorIdChild != ColorId.none)
                {
                    if (!dictBlock.ContainsKey(group.ColorIdChild))
                    {
                        dictBlock.Add(group.ColorIdChild, 0);
                    }

                    dictBlock[group.ColorIdChild] += group.MaxAmount;
                }

                dictBlock[group.ColorId] += group.MaxAmount;
            });

            Dictionary<ColorId, float> dictGate = new Dictionary<ColorId, float>();
            _listGate.ForEach(gate =>
            {
                gate.ListLiquidData.ForEach(data =>
                {
                    if (!dictGate.ContainsKey(data.ColorId))
                    {
                        dictGate.Add(data.ColorId, 0);
                    }

                    dictGate[data.ColorId] += data.Amount;
                });
            });

            foreach (var item in dictBlock)
            {
                if (dictGate.ContainsKey(item.Key) && Mathf.Approximately(dictGate[item.Key], item.Value))
                {
                }
                else
                {
                    Debug.LogError(item.Key.ToString());
                    return;
                }
            }

            Debug.LogError("WIN");
        }

        [Button]
        public void CheckBgEditor()
        {
            OnChangeCamera(null, null);
        }

        public static ColorId GetColorSwitched(ColorId colorId)
        {
            colorId += 1;
            if (colorId == ColorId.none)
            {
                colorId = ColorId.Blue;
            }

            if (colorId == ColorId.White)
            {
                colorId = ColorId.Yellow;
            }

            return colorId;
        }
#endif
        public void CollectByBooster(float amount, ColorId colorId)
        {
            float amountGetted = 0;

            for (int i = 0; i < 10; i++)
            {
                var gateGet = ListGate.GetEst((gate, est) =>
                {
                    if (gate.GetLiquidFartest(colorId, out _, out _) > est.GetLiquidFartest(colorId, out _, out _))
                    {
                        return true;
                    }

                    return false;
                });

                var need = amount - amountGetted;
                gateGet.GetLiquidFartest(colorId, out var liquidData, out int indexLiquid);
                var amountGetInGate = Mathf.Min(need, liquidData.Amount);
                amountGetted += amountGetInGate;
                gateGet.ProudByBooster(amountGetInGate, 0.75f, indexLiquid);

                if (amountGetted >= amount)
                {
                    return;
                }
            }
        }
    }
}