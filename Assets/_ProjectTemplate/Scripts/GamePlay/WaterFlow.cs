using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _ProjectTemplate.GamePlay
{
    public class WaterFlow : MonoBehaviour
    {
        private static readonly int BumpMap = Shader.PropertyToID("_BumpMap");
        private static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
        private static readonly int BumpScale = Shader.PropertyToID("_BumpScale");
        private static readonly int CutAlpha = Shader.PropertyToID("_CutAlphaInvert");
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private float _speedX;
        [SerializeField] private float _speedY;
        [SerializeField] private float _speedXEmission;
        [SerializeField] private float _speedYEmission;
        [SerializeField] private bool _test;
        private float _bumpY;
        private float _bumpX;
        private float _bumpYEmission;
        private float _bumpXEmission;

        private void OnEnable()
        {
            _meshRenderer.material.SetTextureOffset(BumpMap, new Vector2(_bumpX, _bumpY));
            _meshRenderer.material.SetTextureOffset(EmissionMap, new Vector2(_bumpXEmission, _bumpYEmission));
            _meshRenderer.material.SetFloat(BumpScale, 1.5f);

            if (_test)
            {
                DOVirtual.Float(0, 1, 1, value => { _meshRenderer.material.SetFloat(CutAlpha, value); }).SetLoops(-1, LoopType.Yoyo);
            }
        }

        private void Update()
        {
            _bumpX += _speedX * Time.deltaTime * Random.Range(1, 2f);
            _bumpY += _speedY * Time.deltaTime;
            _bumpXEmission += _speedXEmission * Time.deltaTime * Random.Range(1, 2f);
            _bumpYEmission += _speedYEmission * Time.deltaTime;
            if (_bumpX > 10)
            {
                _bumpX -= 10;
            }

            if (_bumpY > 10)
            {
                _bumpY -= 10;
            }

            if (_bumpXEmission > 10)
            {
                _bumpXEmission -= 10;
            }

            if (_bumpYEmission > 10)
            {
                _bumpYEmission -= 10;
            }

            _meshRenderer.material.SetTextureOffset(BumpMap, new Vector2(_bumpX, _bumpY));
            _meshRenderer.material.SetTextureOffset(EmissionMap, new Vector2(_bumpXEmission, _bumpYEmission));
            _meshRenderer.material.SetFloat(BumpScale, 1.5f);
        }
    }
}