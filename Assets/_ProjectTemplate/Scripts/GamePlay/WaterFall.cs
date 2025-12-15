using System.Collections.Generic;
using _ProjectTemplate.SO;
using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class WaterFall : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private List<float> _listFallValue = new List<float>();
        [SerializeField] private float _offsetCell;

        public List<float> ListFallValue => _listFallValue;

        public MeshRenderer MeshRenderer => _meshRenderer;

        public void SetColor(ColorId colorId)
        {
            _meshRenderer.sharedMaterial = ColorInfoCollection.Instance.DictColorInfos[colorId].MaterialWaterSplash;
        }

        public float OffsetCell => _offsetCell;
    }
}