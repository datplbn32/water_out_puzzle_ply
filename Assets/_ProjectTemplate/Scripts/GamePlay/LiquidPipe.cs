using _ProjectTemplate.SO;
using UnityEditor;
using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class LiquidPipe : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private Material _materialNone;

        public MeshRenderer MeshRenderer => _meshRenderer;

        public void SetColor(ColorId color)
        {
            _meshRenderer.sharedMaterial = ColorInfoCollection.Instance.DictColorInfos[color].MaterialBlock;
            if (color == ColorId.none)
            {
                _meshRenderer.sharedMaterial = _materialNone;
                _meshRenderer.gameObject.layer = LayerMask.NameToLayer("Default");
            }
#if UNITY_EDITOR
            EditorUtility.SetDirty(_meshRenderer);
#endif
        }

        public void SetAmount(float amount, float pos)
        {
            var scale = transform.localScale;
            scale.z = amount;
            transform.localScale = scale;

            var vector3 = transform.localPosition;
            vector3.z = pos;
            transform.localPosition = vector3;
        }
    }
}