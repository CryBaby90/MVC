using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildApplyView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickApplyBtn();
            void ClickPowerTipsBtn(RectTransform rect);
            void ClickLivenessTipsBtn(RectTransform rect);
            void ClickMemberLivenessTips(GuildMemberModel memberModel, RectTransform rect);
        }
        [SerializeField] CanvasGroup _rootCanvans;
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _applyBtn;
        [Header("基础信息")]
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _name;
        [SerializeField] Text _level;
        [SerializeField] Text _guildUid;
        [SerializeField] Text _power;
        [SerializeField] UIButton _powerTipsBtn;
        [SerializeField] RectTransform _powerTipsRect;
        [SerializeField] Text _liveness;
        [SerializeField] UIButton _livenessTipsBtn;
        [SerializeField] RectTransform _livenessTipsRect;
        [SerializeField] Text _introduce;
        [Header("验证信息")]
        [SerializeField] Text _memberCount;
        [SerializeField] Text _levelRequire;
        [SerializeField] Text _auditType;
        [Header("人员列表")]
        [SerializeField] UIScrollRect _uIScrollRect;

        GuildModel _guildModel;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            Init();
            if (param is UIParam<long, bool> uiParam) {
                _applyBtn.gameObject.SetActive(uiParam.Value2);
            } 
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _applyBtn?.Dispose();
            _livenessTipsBtn?.Dispose();
            _powerTipsBtn?.Dispose();
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn.Setup(ClickClosedBtn);
            _applyBtn.Setup(ClickApplyBtn);
            _livenessTipsBtn?.Setup(ClickLivenessTipsBtn);
            _powerTipsBtn?.Setup(ClickPowerTipsBtn);
        }

        public void UpdatePanel(GuildModel guildModel) {
            if (guildModel == null) {
                ClickClosedBtn();
                DBug.LogError("【UIGuildApply】 UpdatePanel GuildModel is NULL");
                return;
            }
            this._guildModel = guildModel;
            _uIScrollRect.SetElementAmount(_guildModel.Members.Count);

            _guildHead.SetIcon(_guildModel.HeadIcon);
            _name.SetText(_guildModel.Name);
            _level.SetText("Lv." + _guildModel.Level);
            _guildUid.SetText(LocalizationManager.GetTranslation("ClanID") + _guildModel.GuildId.ToString());
            _power.SetText(_guildModel.Power.ToFoldString());
            _liveness.SetText(_guildModel.TotalLiveness.ToFoldString());
            _introduce.SetText(_guildModel.Introduce);
            _memberCount.SetText($"{_guildModel.Members.Count}/{_guildModel.MaxMember}");
            _levelRequire.SetText(_guildModel.RequireLevel.ToString());
            _auditType.SetText(_guildModel.AuditName);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildItem = (item as UIGuildMemberItem);
            guildItem?.SetData(_guildModel.Members[index], _uIScrollRect);
            guildItem?.SetLivenessClickAction(OnItemLivenessClick);
        }

        private void OnItemLivenessClick(GuildMemberModel memberModel, RectTransform rect) {
            (_clickEvent as IViewEvent)?.ClickMemberLivenessTips(memberModel, rect);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickApplyBtn() {
            (_clickEvent as IViewEvent)?.ClickApplyBtn();
        }

        private void ClickLivenessTipsBtn() {
            (_clickEvent as IViewEvent)?.ClickLivenessTipsBtn(_livenessTipsRect);
        }

        private void ClickPowerTipsBtn() {
            (_clickEvent as IViewEvent)?.ClickPowerTipsBtn(_powerTipsRect);
        }
    }
}
