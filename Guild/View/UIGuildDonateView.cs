using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildDonateView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickInfoBtn();
            void Donate(int donateId, int donatePropId, int donateCount);
            void ClickPowerTipsBtn(RectTransform rect);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _name;
        [SerializeField] Text _level;
        [SerializeField] Text _guildUid;
        [SerializeField] Text _power;
        [SerializeField] Text _donateTime;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] Text _title;
        [SerializeField] UIButton _powerTipsBtn;
        [SerializeField] RectTransform _powerTipsRect;

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        [Header("提示弹窗")]
        [SerializeField] GameObject _lvlTips;
        [SerializeField] UIButton _lvlTipsOpenBtn;
        [SerializeField] UIButton _lvlTipsCloseBtn;
        [SerializeField] GameObject _nextUnlcok;
        [SerializeField] Text _clanSizeLimitText;
        [SerializeField] Text _contributionLimitText;
        [SerializeField] RectTransform _lvlTipsRect;
        [SerializeField] RectTransform _lvlTipsAnchor;

        GuildModel _guildModel;
        List<Clan_Donate> _tables;
        Dictionary<Clan_Donate, List<IPropModel>> _rewards = new Dictionary<Clan_Donate, List<IPropModel>>();
        bool _donated = false;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<GuildModel> uiParam) {
                UpdatePanel(uiParam.Value);
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _powerTipsBtn?.Dispose();
            _processSlider.onValueChanged.RemoveAllListeners();

            _lvlTipsCloseBtn?.Dispose();
            _lvlTipsOpenBtn?.Dispose();  
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _powerTipsBtn?.Setup(ClickPowerTipsBtn);

            _processSlider.onValueChanged.AddListener((float value) => {
                _processImage.enabled = value == 0 ? false : true;
            });

            _rewards.Clear();
            _tables = TableManager.GetInstance().GetTable<Clan_Donate>();
            for (int i = 0; i < _tables.Count; ++i) {
                var table = _tables[i];
                List<IPropModel> propModels = new List<IPropModel>();
                foreach (var award in table.Rewards) {
                    PropModel pm = new PropModel(award[0], award[1]);
                    propModels.Add(pm);
                }
                _rewards.Add(table, propModels);
            }
            RefreshScorllRect();

            _lvlTipsRect.position = _lvlTipsAnchor.position;
            _lvlTipsCloseBtn?.Setup(ClickLvlTipsCloseBtn);
            _lvlTipsOpenBtn?.Setup(ClickLvlTipsOpenBtn);

            _title.rectTransform.sizeDelta = new Vector2(_title.preferredWidth + 20, _title.rectTransform.sizeDelta.y);
        }

        public void RefreshScorllRect() {
            _uIScrollRect.SetElementAmount(_tables.Count);
        }

        private void ClickLvlTipsCloseBtn() {
            _lvlTips.SetActive(false);
        }

        private void ClickLvlTipsOpenBtn() {
            _lvlTips.SetActive(true);
        }

        public void UpdatePanel(GuildModel guildModel) {
            this._guildModel = guildModel;
            if (_guildModel == null) {
                DBug.LogError("【UIGuildDonate】 UpdatePanel GuildModel is NULL");
                return;
            }
            _guildHead.SetIcon(_guildModel.HeadIcon);
            _name.SetText(_guildModel.Name);
            _level.SetText("Lv." + _guildModel.Level);
            _guildUid.SetText(LocalizationManager.GetTranslation("ClanID") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space) + _guildModel.GuildId.ToString());
            _power.SetText(_guildModel.TotalLiveness.ToFoldString());

            _processText.SetText($"{_guildModel.Exp}/{_guildModel.MaxExp}");
            _processSlider.value = _guildModel.MaxExp;
            _processSlider.maxValue = _guildModel.MaxExp;
            _processSlider.value = _guildModel.Exp;
            if(_guildModel.MaxExp > 0 && _guildModel.Exp > 0) {
                float rate = (float)_guildModel.Exp / (float)_guildModel.MaxExp;
                if(rate <= 0.03) {
                    _processSlider.value = (float)_guildModel.MaxExp * 0.03f;
                }
            }
            
            var donateTimes = PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanMisc, (int)StatModuleClanMisc.KStatModuleClanMiscDonateTimes);
            var limit = GuildDataManager.Instance.ClanSettingHardCode.List[6];
            _donateTime.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("DonateDailyLimit"), limit - donateTimes));
            _donated = limit - donateTimes <= 0 ? true : false;

            var nextLvlTable = TableManager.GetInstance().GetTableItem<Clan_Level>(_guildModel.Level + 1);
            if (nextLvlTable != null) {
                _clanSizeLimitText.SetText(LocalizationManager.GetTranslation("ClanSizeLimit") + nextLvlTable.Capacity);
            }
            else {
                _nextUnlcok.SetActive(false);
                _clanSizeLimitText.gameObject.SetActive(false);
                _contributionLimitText.gameObject.SetActive(false);
            }
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickPowerTipsBtn() {
            (_clickEvent as IViewEvent)?.ClickPowerTipsBtn(_powerTipsRect);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var donateItem = (item as UIGuildDonateItem);
            donateItem?.SetData(_tables[index], _rewards, OnDonateItemClick);
            donateItem?.Donated(_donated);
        }

        private void OnDonateItemClick(int donateId, int donatePropId, int donateCount) {
            (_clickEvent as IViewEvent)?.Donate(donateId, donatePropId, donateCount);
        }
    }
}
