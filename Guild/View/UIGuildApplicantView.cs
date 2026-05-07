using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildApplicantView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickAccepteAllBtn();
            void ClickRejectAllBtn();
            void ClickItem(bool accpet, ulong uid);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] Text _applicantCount;
        [SerializeField] UIButton _accepteAllBtn;
        [SerializeField] UIButton _rejectAllBtn;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] CanvasGroup _noTips;

        List<RoleBriefInfoModel> _applyList;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();  
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _accepteAllBtn?.Dispose();
            _rejectAllBtn?.Dispose();
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn.Setup(ClickClosedBtn);
            _accepteAllBtn?.Setup(ClickAccepteAllBtn);
            _rejectAllBtn?.Setup(ClickRejectAllBtn);

            _noTips.alpha = 0;
            _applicantCount.SetText($"{LocalizationManager.GetTranslation("ApplyNum")}{ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space)}{0}/{(int)ClanMisc.KClanMiscMaxApply}");
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickAccepteAllBtn() {
            (_clickEvent as IViewEvent).ClickAccepteAllBtn();
        }

        private void ClickRejectAllBtn() {
            (_clickEvent as IViewEvent).ClickRejectAllBtn();
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildItem = (item as UIGuildApplicantItem);
            guildItem?.SetData(_applyList[index], _uIScrollRect, OnClickItem);
        }

        private void OnClickItem(bool accpet, ulong uid) {
            (_clickEvent as IViewEvent)?.ClickItem(accpet, uid);
        }

        public void UpdatePanel(List<RoleBriefInfoModel> applyList) {
            this._applyList = applyList;
            _uIScrollRect.SetElementAmount(applyList.Count);

            _noTips.alpha = applyList.Count > 0 ? 0 : 1;
            _applicantCount.SetText($"{LocalizationManager.GetTranslation("ApplyNum")}{ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space)}{applyList.Count}/{(int)ClanMisc.KClanMiscMaxApply}");
        }
    }
}

