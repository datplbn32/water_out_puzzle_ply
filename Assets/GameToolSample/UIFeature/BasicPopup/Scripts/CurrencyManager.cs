using GameTool.Assistants.DesignPattern;
using GameTool.UI.Scripts.CanvasPopup;
using GameToolSample.APIs;
using GameToolSample.UIManager;
using UnityEngine;
using UnityEngine.UI;


namespace GameToolSample.UIFeature.BasicPopup.Scripts
{
    public class CurrencyManager : SingletonMonoBehaviourSave<CurrencyManager>
    {
        [Header("COMPONENT")][SerializeField] public Button coinButton;
        [SerializeField] public Button diamondButton;
        [SerializeField] public Button heartButton;
        [SerializeField] Button settingButton;
        [SerializeField] private Button _btnAvatar;
        public RectTransform posCoin;
        public RectTransform posDiamond;

        //protected override void Awake()
        //{
        //    if (!IsInstanceValid())
        //    {
        //        base.Awake();
        //    }
        //}

        //private void OnEnable()
        //{
        //    singleton = this;
        //}

        //public void OnDisable()
        //{
        //    if (singleton == this)
        //    {
        //        singleton = null;
        //    }
        //}

        private void Start()
        {
            if (coinButton)
                coinButton.onClick.AddListener(ClickCoin);

            if (diamondButton)
            {
                diamondButton.onClick.AddListener(ClickDiamond);
            }
            if (heartButton)
                heartButton.onClick.AddListener(ClickHeart);
            if (settingButton)
            {
                settingButton.onClick.AddListener(OpenSettingPopup);
            }
        }

        private void ClickHeart()
        {
            CanvasManager.Instance.Push(eUIName.RefillHeart);
        }

        public void ClickCoin()
        {
            if (HomeMenuBase.IsInstanceValid())
            {
                HomeMenuBase.Instance.HomeGroupBtn.ButtonClick(0);
            }
            else
            {
                if (!CanvasManager.Instance.IsShowing(APIHandle.ShopPopup))
                {
                    CanvasManager.Instance.Push(APIHandle.ShopPopup);
                }
            }
        }

        public void ClickDiamond()
        {
            //CanvasManager.Instance.Push(eUIName.ShopPopup);
        }

        public void OpenSettingPopup()
        {
            CanvasManager.Instance.Push(eUIName.SettingPopup, new object[] { true });
        }
    }
}