using Csp;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildHallView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickInfoBtn();
            void ClickLogBtn();
            void ClickBubbleApply();
            void ClickBubbleAnnounce();
            void ClickBubbleConfig();
            void ClickBubbleSearch();
            void ClickBubbleQuit();
            void ClickRenameBtn();
            void ClickLivenessTipsBtn(RectTransform rect);
            void ClickPowerTipsBtn(RectTransform rect);
            void ClickMemberLivenessTips(GuildMemberModel memberModel, RectTransform rect);
        }

        [SerializeField] CanvasGroup _rootCanvans;
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _logBtn;
        [SerializeField] UIButton _managerBtn;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] Text _title;

        [Header("基础信息")]
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _name;
        [SerializeField] UIButton _renameButton;
        [SerializeField] Text _level;
        [SerializeField] Text _guildUid;
        [SerializeField] Text _announce;
        [SerializeField] Text _memberCount;
        [SerializeField] Text _liveness;
        [SerializeField] UIButton _livenessTipsBtn;
        [SerializeField] RectTransform _livenessTipsRect;
        [SerializeField] Text _power;
        [SerializeField] UIButton _powerTipsBtn;
        [SerializeField] RectTransform _powerTipsRect;

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        [Header("人员列表")]
        [SerializeField] UIScrollRect _uIScrollRect;

        [Header("气泡弹窗")]
        [SerializeField] GameObject _bubble;
        [SerializeField] RectTransform _bubbleRect;
        [SerializeField] RectTransform _bubbleAnchor;
        [SerializeField] UIButton _bubbleCloseBtn;
        [SerializeField] UIButton _bubbleApply;
        [SerializeField] UIButton _bubbleAnnounce;
        [SerializeField] UIButton _bubbleConfig;
        [SerializeField] UIButton _bubbleSearch;
        [SerializeField] UIButton _bubbleQuit;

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
            _logBtn?.Dispose();
            _managerBtn?.Dispose();
            _infoBtn?.Dispose();
            _renameButton?.Dispose();
            _livenessTipsBtn?.Dispose();
            _powerTipsBtn?.Dispose();
            _processSlider.onValueChanged.RemoveAllListeners();

            _bubbleCloseBtn?.Dispose();
            _bubbleApply?.Dispose();
            _bubbleAnnounce?.Dispose();
            _bubbleConfig?.Dispose();
            _bubbleSearch?.Dispose();
            _bubbleQuit?.Dispose();

            _lvlTipsCloseBtn?.Dispose();
            _lvlTipsOpenBtn?.Dispose();
        }

        private void Init() {
            _rootCanvans.alpha = 0;
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _logBtn?.Setup(ClickLogBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _managerBtn?.Setup(ClickManagerBtn);
            _renameButton?.Setup(ClickRenameBtn);
            _livenessTipsBtn?.Setup(ClickLivenessTipsBtn);
            _powerTipsBtn?.Setup(ClickPowerTipsBtn);

            _processSlider.onValueChanged.AddListener((float value) => {
                _processImage.enabled = value == 0 ? false : true;
            });

            _bubbleRect.position = _bubbleAnchor.position;
            _bubbleCloseBtn?.Setup(ClickBubbleClose);
            _bubbleApply?.Setup(ClickBubbleApply);
            _bubbleAnnounce?.Setup(ClickBubbleAnnounce);
            _bubbleConfig?.Setup(ClickBubbleConfig);
            _bubbleSearch?.Setup(ClickBubbleSearch);
            _bubbleQuit?.Setup(ClickBubbleQuit);

            _lvlTipsRect.position = _lvlTipsAnchor.position;
            _lvlTipsCloseBtn?.Setup(ClickLvlTipsCloseBtn);
            _lvlTipsOpenBtn?.Setup(ClickLvlTipsOpenBtn);

            _title.rectTransform.sizeDelta = new Vector2(_title.preferredWidth + 20, _title.rectTransform.sizeDelta.y);
        }

        private void ClickLvlTipsCloseBtn() {
            _lvlTips.SetActive(false);
        }

        private void ClickLvlTipsOpenBtn() {
            _lvlTips.SetActive(true);
        }

        private void ClickBubbleClose() {
            _bubble.SetActive(false);
        }

        private void ClickBubbleApply() {
            (_clickEvent as IViewEvent)?.ClickBubbleApply();
            ClickBubbleClose();
        }

        private void ClickBubbleAnnounce() {
            (_clickEvent as IViewEvent)?.ClickBubbleAnnounce();
            ClickBubbleClose();
        }

        private void ClickBubbleConfig() {
            (_clickEvent as IViewEvent)?.ClickBubbleConfig();
            ClickBubbleClose();
        }

        private void ClickBubbleSearch() {
            (_clickEvent as IViewEvent)?.ClickBubbleSearch();
            ClickBubbleClose();
        }

        private void ClickBubbleQuit() {
            (_clickEvent as IViewEvent)?.ClickBubbleQuit();
        }

        private void ClickLogBtn() {
            (_clickEvent as IViewEvent)?.ClickLogBtn();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickManagerBtn() {
            _bubble.SetActive(true);
        }

        private void ClickRenameBtn() {
            (_clickEvent as IViewEvent)?.ClickRenameBtn();
        }

        private void ClickLivenessTipsBtn() {
            (_clickEvent as IViewEvent)?.ClickLivenessTipsBtn(_livenessTipsRect);
        }

        private void ClickPowerTipsBtn() {
            (_clickEvent as IViewEvent)?.ClickPowerTipsBtn(_powerTipsRect);
        }

        public void UpdatePanel(GuildModel guildModel, bool refreshList = true) {
            this._guildModel = guildModel;
            if (_guildModel == null) {
                DBug.LogError("【UIGuildMain】 UpdatePanel GuildModel is NULL");
                return;
            }
            try {
                _guildHead?.SetIcon(_guildModel.HeadIcon);
                _name?.SetText(_guildModel.Name);
                _level?.SetText("Lv." + _guildModel.Level);
                _guildUid?.SetText(LocalizationManager.GetTranslation("ClanID") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space) + _guildModel.GuildId.ToString());
                _liveness?.SetText(_guildModel.TotalLiveness.ToFoldString());
                _power?.SetText(_guildModel.Power.ToFoldString());
                UpdateAnnounce(_guildModel.Annouce);
                _memberCount?.SetText($"{LocalizationManager.GetTranslation("ClanPersonNumber")}{ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space)}{_guildModel?.Members?.Count ?? 0}/{_guildModel.MaxMember}");

                _processText?.SetText($"{_guildModel.Exp}/{_guildModel.MaxExp}");
                if(_processSlider != null) {
                    _processSlider.value = _guildModel.MaxExp;
                    _processSlider.maxValue = _guildModel.MaxExp;
                    _processSlider.value = _guildModel.Exp;
                    if (_guildModel.MaxExp > 0 && _guildModel.Exp > 0) {
                        float rate = (float)_guildModel.Exp / (float)_guildModel.MaxExp;
                        if (rate <= 0.03) {
                            _processSlider.value = (float)_guildModel.MaxExp * 0.03f;
                        }
                    }
                }
                
                var nextLvlTable = TableManager.GetInstance().GetTableItem<Clan_Level>(_guildModel.Level + 1);
                if (nextLvlTable != null) {
                    _clanSizeLimitText?.SetText(LocalizationManager.GetTranslation("ClanSizeLimit") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space) + nextLvlTable.Capacity);
                }
                else {
                    _nextUnlcok?.SetActive(false);
                    _clanSizeLimitText?.gameObject?.SetActive(false);
                    _contributionLimitText?.gameObject?.SetActive(false);
                }

                if (refreshList) {
                    _uIScrollRect?.SetElementAmount(_guildModel?.Members?.Count ?? 0);
                    SetAuth();
                }
            }
            catch (Exception ex) {
                DBug.LogError("【UIGuildHallView】 UpdatePanel " + ex.Message + ex.StackTrace);
            }

            if(_rootCanvans != null) {
                _rootCanvans.alpha = 1;
            }
        }

        private void SetAuth() {
            if (_guildModel.MyModel == null) return;
            var authTable = TableManager.GetInstance().GetTableItem<Clan_Auth>((int)_guildModel.MyModel.ClanPost);
            if (authTable == null) return;

            _renameButton.gameObject.SetActive(false);
            _bubbleConfig.gameObject.SetActive(false);
            _bubbleApply.gameObject.SetActive(false);
            _bubbleAnnounce.gameObject.SetActive(false);

            for (int i = 0; i < authTable.Auth.Count; ++i) {
                var type = (EClanAuthType)authTable.Auth[i];
                switch (type) {
                    case EClanAuthType.ClanAuthTypeRename: {
                            _renameButton.gameObject.SetActive(true);
                        }
                        break;
                    case EClanAuthType.ClanAuthTypeChangeConfig: {
                            _bubbleConfig.gameObject.SetActive(true);
                        }
                        break;
                    case EClanAuthType.ClanAuthTypeDealApply: {
                            _bubbleApply.gameObject.SetActive(true);
                        }
                        break;
                    case EClanAuthType.ClanAuthTypeAnnounce: {
                            _bubbleAnnounce.gameObject.SetActive(true);
                        }
                        break;
                }
            }
        }

        public void UpdateAnnounce(string announce) {
            _announce?.SetText(announce);
        }

        public void UpdateName(string name) {
            _name.SetText(name);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildItem = (item as UIGuildMemberItem);
            guildItem?.SetData(_guildModel.Members[index], _uIScrollRect, larger: true);
            guildItem?.SetLivenessClickAction(OnItemLivenessClick);
        }

        private void OnItemLivenessClick(GuildMemberModel memberModel, RectTransform rect) {
            (_clickEvent as IViewEvent)?.ClickMemberLivenessTips(memberModel, rect);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
