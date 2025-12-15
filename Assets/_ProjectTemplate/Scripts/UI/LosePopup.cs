using System;
using System.Collections.Generic;
using DatdevUlts.AnimationUtils;
using GameTool.UI.Scripts.CanvasPopup;
using GameToolSample.GamePlay.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace _ProjectTemplate.UI
{
    public class LosePopup : SingletonUI<LosePopup>
    {
        [SerializeField] private AnimatorController _animator;
        [SerializeField] private Button _btnTryAgain;
        [SerializeField] private List<Button> _listBtnHome;

        [SerializeField] private GameObject _btnX;
        [SerializeField] private GameObject _btnHome;


        private void OnEnable()
        {
            _animator.SetAnimation("OpenPopup", false);
        }

        private void Start()
        {
            GameManager.Instance.ShowEndcard();
        }
    }
}