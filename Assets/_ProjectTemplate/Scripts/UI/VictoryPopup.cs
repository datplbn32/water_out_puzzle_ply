using System;
using DatdevUlts.AnimationUtils;
using GameTool.Audio.Scripts;
using GameTool.UI.Scripts.CanvasPopup;
using GameToolSample.Audio;
using GameToolSample.GamePlay.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _ProjectTemplate.UI
{
    public class VictoryPopup : SingletonUI<VictoryPopup>
    {
        [SerializeField] private AnimatorController _animator;
        [SerializeField] private Button _btnNext;
        [SerializeField] private Button _btnX2Next;
        [SerializeField] private Button _btnHome;
        [SerializeField] private Button _btnEC;
        [SerializeField] int coinWin = 200;
        [SerializeField] TextMeshProUGUI coinWinTxt;
        [SerializeField] TextMeshProUGUI coinWinX2Txt;

        protected override void Awake()
        {
            base.Awake();

            coinWin = 25;

            coinWinTxt.text = coinWin + "";
            coinWinX2Txt.text = coinWin * 2 + "";
        }

        private void Start()
        {
            GameManager.Instance.ShowEndcard();
        }


        private void OnEnable()
        {
            AudioManager.Instance.Shot(eSoundName.victory);
            _animator.SetAnimation("OpenPopup", false);
        }
    }
}