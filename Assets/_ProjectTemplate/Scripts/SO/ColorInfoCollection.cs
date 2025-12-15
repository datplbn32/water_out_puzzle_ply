using System;
using System.Collections.Generic;
using System.Linq;
using GameTool.Assistants.DictionarySerialize;
using UnityEditor;
using UnityEngine;
using VInspector;

namespace _ProjectTemplate.SO
{
    public class ColorInfoCollection : ScriptableObject
    {
        public static ColorInfoCollection Instance
        {
            get
            {
                return Resources.Load<ColorInfoCollection>("SO/ColorInfoCollection");
            }
        }

        [SerializeField] private Dict<ColorId, ColorInfo> _dictColorInfos = new Dict<ColorId, ColorInfo>();
        [SerializeField] private List<ColorInfo> _listColorInfos = new List<ColorInfo>();
        [SerializeField] private Material _iceMat;

        public List<ColorInfo> ListColorInfos => _listColorInfos;

        public ColorInfo GetColorInfo(ColorId colorId)
        {
            return _listColorInfos.First(info => info.ColorId == colorId);
        }

        public Material IceMat => _iceMat;

        [Header("EDITOR")] [SerializeField] private string pathGate;
        [SerializeField] private string pathGateArrow;
        [SerializeField] private string pathBlock;
        [SerializeField] private string pathScissors;
        [SerializeField] private string pathRoppe;
        [SerializeField] private string pathBlockColor;

#if UNITY_EDITOR
        // [Button]
        // private void LoadColor()
        // {
        //     foreach (var info in _dictColorInfos)
        //     {
        //         info.Value.MaterialGate = AssetDatabase.LoadAssetAtPath<Material>($"{pathGate}{info.Key}.mat");
        //         info.Value.MaterialGateArrow = AssetDatabase.LoadAssetAtPath<Material>($"{pathGateArrow}{info.Key}.mat");
        //         info.Value.MaterialBlock = AssetDatabase.LoadAssetAtPath<Material>($"{pathBlock}{info.Key}.mat");
        //         info.Value.MaterialScissors = AssetDatabase.LoadAssetAtPath<Material>($"{pathScissors}{info.Key}.mat");
        //         info.Value.MaterialRoppe = AssetDatabase.LoadAssetAtPath<Material>($"{pathRoppe}{info.Key}.mat");
        //         info.Value.MaterialBlockColor = AssetDatabase.LoadAssetAtPath<Material>($"{pathBlockColor}{info.Key}.mat");
        //     }
        //     
        //     EditorUtility.SetDirty(this);
        // }
#endif
    }

    [Serializable]
    public class ColorInfo
    {
        [SerializeField] private ColorId _colorId;
        [SerializeField] private Material _materialGate;
        [SerializeField] private Material _materialGateArrow;
        [SerializeField] private Material _materialBlock;
        [SerializeField] private Material _materialWaterSplash;
        [SerializeField] private Material _materialGlass;
        [SerializeField] private Material _materialLiquid;
        [SerializeField] private Material _materialScissors;
        [SerializeField] private Material _materialRoppe;
        [SerializeField] private Material _materialBlockColor;

        public Material MaterialWaterSplash => _materialWaterSplash;

        public Material MaterialGlass
        {
            get => _materialGlass;
            set => _materialGlass = value;
        }

        public ColorId ColorId
        {
            get => _colorId;
            set => _colorId = value;
        }

        public Material MaterialLiquid
        {
            get => _materialLiquid;
            set => _materialLiquid = value;
        }

        public Material MaterialGate
        {
            get => _materialGate;
            set => _materialGate = value;
        }

        public Material MaterialGateArrow
        {
            get => _materialGateArrow;
            set => _materialGateArrow = value;
        }

        public Material MaterialBlock
        {
            get => _materialBlock;
            set => _materialBlock = value;
        }
        
        public Material MaterialScissors
        {
            get => _materialScissors;
            set => _materialScissors = value;
        }
        
        public Material MaterialRoppe
        {
            get => _materialRoppe;
            set => _materialRoppe = value;
        }
        
        public Material MaterialBlockColor
        {
            get => _materialBlockColor;
            set => _materialBlockColor = value;
        }
    }

    public enum ColorId
    {
        Blue = 0,
        DarkBlue = 1,
        DarkGreen = 2,
        Green = 3,
        Orange = 4,
        Pink = 5,
        Purple = 6,
        Red = 7,
        Teal = 8,
        White = 800,
        Yellow = 10,
        none = 900,
        Black = 999,
        DarkRed = 11,
        Brown = 12,
        LightPurple = 13
    }
}