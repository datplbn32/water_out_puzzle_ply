using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectTemplate.GamePlay;
using _ProjectTemplate.SO;
using _ScrewJam.GamePlay;
using DatdevUlts;
using DatdevUlts.AnimationUtils;
using DatdevUlts.UI_Utility;
using DatdevUlts.Ults;
using DG.Tweening;
using GameTool.APIs.Scripts;
using GameTool.Assistants.DesignPattern;
using GameTool.Audio.Scripts;
using GameTool.GameDataScripts;
using GameTool.ObjectPool.Scripts;
using GameTool.UI.Scripts.CanvasPopup;
using GameToolSample.Audio;
using GameToolSample.GameDataScripts.Scripts;
using GameToolSample.GamePlay.Manager;
using GameToolSample.ObjectPool;
using GameToolSample.Scripts.Enum;
using GameToolSample.Scripts.LoadScene;
using GameToolSample.Scripts.UI.ResourcesItems;
using GameToolSample.UIFeature.BasicPopup.Scripts;
using GameToolSample.UIManager;
using Spine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Event = UnityEngine.Event;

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
        [SerializeField] private List<ItemBooster> _listItemBoosters;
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
        private List<BlockGroup> _listBoxMagnet = new List<BlockGroup>();
        private List<LaserMagicStar> _listVfxMagnet = new List<LaserMagicStar>();

        [Header("BOOSTER TUTO")]
        public TextMeshProUGUI _txtBoosterName;
        public TextMeshProUGUI _txtBoosterTuto;
        public Image _imgBooster;
        public GameObject _objectNormal;
        public GameObject _objectBoosterTut;

        protected override void Awake()
        {
            base.Awake();
            CanvasManager.Instance.Push(eUIName.BgBanner);
            IdleTime();
            if (_btnReset)
            {
                _btnReset.onClick.AddListener(() =>
                {
                    GameManager.Instance.ReplayLevel();
                    SceneLoadManager.Instance.LoadCurrentScene(false);
                });
            }

            if (_btnSetting)
            {
                _btnSetting.onClick.AddListener(() => { CanvasManager.Instance.Push(eUIName.SettingPopup); });
            }
            if (_replayBtn)
            {
                _replayBtn.onClick.AddListener(() =>
                {
                    if (GameplayManager.Instance.IsPlayed && !GameData.Instance.IsUnlimitedHeart)
                    {
                        CanvasManager.Instance.Push(eUIName.AreYouSure, new object[] { false });
                    }
                    else
                    {
                        SceneLoadManager.Instance.LoadCurrentScene();
                    }
                });
            }
            CheckHeartReplay();
            _magnetSpine.SetAnimationStateEvent(MagnetSpineEventHandle, true);
        }

        private void Start()
        {
            //_removeAdsBtn.onClick.AddListener(() =>
            //{
            //    CanvasManager.Instance.Push(eUIName.RemoveAds);
            //});
            //this.RegisterListener(EventID.BuyRemoveAds, OnRemoveAds);
        }

        //private void OnDestroy()
        //{
        //    this.RemoveListener(EventID.BuyRemoveAds, OnRemoveAds);
        //}

        //private void OnRemoveAds(Component arg1, object[] arg2)
        //{
        //    CheckBtns();
        //}

        //private void OnEnable()
        //{
        //    CheckBtns();
        //}

        private void CheckBtns()
        {
            //_removeAdsBtn.gameObject.SetActive(!GameData.Instance.RemoveAds);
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

        public void UnlockBoosterAndAnimateFly(ItemResourceType boosterType)
        {
            GameData.Instance.DictBoosterData[boosterType].unlocked = true;
            SaveGameData.SaveData(eData.DictBoosterData, GameData.Instance.Data.DictBoosterData);

            _boosterIconFly.gameObject.SetActive(true);
            _boosterIconFly.sprite = BoosterInfoCollection.Instance.Collection[boosterType].Sprite;
            _boosterIconFly.RectTransform().sizeDelta =
                UnlockBooster.Instance.BoosterIcon.RectTransform().sizeDelta;

            _boosterIconFly.transform.localPosition = this.RectTransform().ViewportToCanvasPosition(UnlockBooster
                .Instance
                .RectTransform()
                .LocalPositionToViewport(UnlockBooster.Instance.RectTransform()
                    .InverseTransformPoint(UnlockBooster.Instance.BoosterIcon.transform.position)));

            var itemBooster = _listItemBoosters.First(booster => booster.GetBoosterType == boosterType);
            _boosterIconFly.RectTransform().DOSizeDelta(itemBooster.ImgIcon.RectTransform().sizeDelta, .3f)
                .SetDelay(.5f)
                .OnComplete(() =>
                {
                    _boosterIconFly.transform.DOMove(itemBooster.ImgIcon.transform.position, .7f).OnComplete(() =>
                    {
                        this.PostEvent(EventID.UpdateBooster);
                        _boosterIconFly.gameObject.SetActive(false);
                    });
                });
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
        public void CheckHeartReplay()
        {
            _heartReplay.SetActive(GameplayManager.Instance.IsPlayed && !GameData.Instance.IsUnlimitedHeart);
        }
        public void ShowStarMagnet(List<BlockGroup> listBlock)
        {
            _particleStart.gameObject.SetActive(false);
            _magnetSpine.gameObject.SetActive(true);
            _listBoxMagnet = listBlock;
            _listVfxMagnet.Clear();
            _magnetSpine.SetAnimProtect("Start", false, callBack: () =>
            {
                _magnetSpine.SetAnimProtect("Start_Idle", false, callBack: () =>
                {
                    for (int i = 0; i < _listVfxMagnet.Count; i++)
                    {
                        _listVfxMagnet[i].Stop();
                    }

                    _particleStart.gameObject.SetActive(false);
                    _magnetSpine.SetAnimProtect("Stop", false, callBack: () =>
                    {
                        _magnetSpine.gameObject.SetActive(false);
                        GameplayManager.Instance.DoneMagnet();
                    });
                });
            });
        }

        private void MagnetSpineEventHandle(TrackEntry trackentry, Spine.Event e)
        {
            if (e.Data.Name == "Shoot")
            {
                AudioManager.Instance.Shot(eSoundName.magnet);

                for (int i = 0; i < _listBoxMagnet.Count; i++)
                {
                    ShowLaserMagnet(_listBoxMagnet[i]);
                    _listBoxMagnet[i].CollectByBooster();
                    // GameplayManager.Instance.RemoveBlock(_listBoxMagnet[i]);
                    _listBoxMagnet[i].transform.DOScale(0, 0.75f);
                }
            }
        }

        public void ShowLaserMagnet(BlockGroup boxController)
        {
            LaserMagicStar laser = (LaserMagicStar)PoolingManager.Instance.GetObject(ePrefabPool.LaserMagicStar);
            _listVfxMagnet.Add(laser);
            Vector3 start = GetPointLaserMagnetStart();
            _particleStart.gameObject.SetActive(true);
            laser.SetData(start, boxController.transform.position + Vector3.back);
        }

        public Vector3 GetPointLaserMagnetStart()
        {
            var vp = this.RectTransform().WorldPositionToViewport(PosZMagnet.Instance.transform.position);
            vp.z = PosZMagnet.Instance.transform.localPosition.z - GameplayManager.Instance.Camera.nearClipPlane;
            return GameplayManager.Instance.Camera.ViewportToWorldPoint(vp);
        }

        public void ShowItemLevel(ItemLevel item)
        {
            if (GameData.Instance.DictItemUnlock.GetElementAtKey(item, false))
            {
                return;
            }

            if (CanvasManager.Instance.IsShowing(eUIName.UnlockItemLevel))
            {
                return;
            }

            var pop = (UpdateItemLevelPopup)CanvasManager.Instance.Push(eUIName.UnlockItemLevel);
            pop.Open(item);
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

        public void ShowBoosterTutorial(ItemResourceType _itemResourceType)
        {
            _objectNormal.SetActive(false);
            _objectBoosterTut.SetActive(true);
            _animatorTutorialBooster.SetAnimation("Open", false, mixDuration: 0f);

            var info = BoosterInfoCollection.Instance.Collection[_itemResourceType];
            _txtBoosterName.text = info.Name;
            _txtBoosterTuto.text = info.TutoBooster;
            _imgBooster.sprite = info.Sprite;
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