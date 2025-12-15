using System;
using _ProjectTemplate.GamePlay;
using DatdevUlts;
using DatdevUlts.AnimationUtils;
using DatdevUlts.UI_Utility;
using GameTool.UI.Scripts.CanvasPopup;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _ProjectTemplate.UI
{
    public class GameplayMenu : SingletonUI<GameplayMenu>
    {
        [SerializeField] private TextMeshProUGUI _txtTime;
        [SerializeField] private TextMeshProUGUI _txtLevel;
        [SerializeField] private Button _btnReset;
        [SerializeField] private Button _btnSetting;
        [SerializeField] private GameObject _freeze;
        [SerializeField] private Image _boosterIconFly;
        [SerializeField] private ProgressBar _progressFreeze;
        //[SerializeField] private Button _removeAdsBtn;
        [SerializeField] private Button _replayBtn;
        [SerializeField] private GameObject _heartReplay;
        [SerializeField] private AnimatorController _animatorTxtTime;
        [SerializeField] private AnimatorController _animatorTutorialBooster;

        [Header("MAGIC LIGHTING")]
        [SerializeField] private RectTransform _posLaserStart;
        [SerializeField] private SpineUtils _magnetSpine;
        [SerializeField] private ParticleSystem _particleStart;
        [SerializeField] private Material _materialTxtTimeIdle;
        [SerializeField] private Material _materialTxtTimeWarning;

        [Header("BOOSTER TUTO")]
        public TextMeshProUGUI _txtBoosterName;
        public TextMeshProUGUI _txtBoosterTuto;
        public Image _imgBooster;
        public GameObject _objectNormal;
        public GameObject _objectBoosterTut;

        protected override void Awake()
        {
            base.Awake();
            IdleTime();
        }

        public void UpdateTime(int time)
        {
            _txtTime.text = $"{time / 60:00}:{time % 60:00}";
        }

        public void UpdateLevel(int level)
        {
            _txtLevel.text = $"LvL {level}";
        }

        public void UpdateFreeze(bool freeze)
        {
            _freeze.SetActive(freeze);
        }

        public void UpdateFreezeTime(float current, float max)
        {
            var currentTime = Mathf.Clamp(current, 0, Int32.MaxValue);

            if (_progressFreeze)
            {
                _progressFreeze.Current.fillAmount = currentTime / max;
            }

            UpdateFreeze(currentTime > 0);
        }

        public void ShowFreezeTimeAnim()
        {
        }

        public void WarningTime()
        {
            _txtTime.fontSharedMaterial = _materialTxtTimeWarning;
            _animatorTxtTime.SetAnimation("Warning", true);
        }

        public void IdleTime()
        {
            _txtTime.fontSharedMaterial = _materialTxtTimeIdle;
            _animatorTxtTime.SetAnimation("Idle", false);
        }

        public void HideBoosterTutorial()
        {
            _objectNormal.SetActive(true);

            _animatorTutorialBooster.SetAnimation("Close", false, mixDuration: 0f, onEnd: () =>
            {
                _objectBoosterTut.SetActive(false);
            });
        }

        public void HideBoosterTutorialFromUI()
        {
            GameplayManager.Instance.CancelBooster();
        }

        public void HideBoosterTutorialFromGameplayManager()
        {
            HideBoosterTutorial();
        }
    }
}