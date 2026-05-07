using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPVEBottomBtnView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickDragonBtn();
            void ClickTeamBtn();
            void ClickTreeBtn();
            void ClickChatBtn();
        }

        [SerializeField] GameObject _chatRoot;
        [SerializeField] Text _chatText;

        [SerializeField] UIButton _dragonBtn;
        [SerializeField] UIButton _teamBtn;
        [SerializeField] UIButton _treeBtn;
        [SerializeField] UIButton _chatBtn;

        protected override void OnInit() {
            base.OnInit();

            _dragonBtn?.Setup(ClickDragonBtn);
            _teamBtn?.Setup(ClickTeamBtn);
            _treeBtn?.Setup(ClickTreeBtn);
            _chatBtn?.Setup(ClickChatBtn);
            HideChat();
        }

        protected override void OnClose() {
            base.OnClose();

            _dragonBtn?.Dispose();
            _teamBtn?.Dispose();
            _treeBtn?.Dispose();
            _chatBtn?.Dispose();
        }

        public void HideChat() {
            _chatRoot.SetActive(false);
            _chatText.SetText(string.Empty);
        }

        public void OnChat(string content) {
            if (!_chatRoot.activeSelf) {
                _chatRoot.SetActive(true);
            }

            Utility.GameUtility.ControlText(content, _chatText);
        }

        private void ClickDragonBtn() {
            (_clickEvent as IViewEvent)?.ClickDragonBtn();
        }

        private void ClickTeamBtn() {
            (_clickEvent as IViewEvent)?.ClickTeamBtn();
        }

        private void ClickTreeBtn() {
            (_clickEvent as IViewEvent)?.ClickTreeBtn();
        }

        private void ClickChatBtn() {
            (_clickEvent as IViewEvent)?.ClickChatBtn();
        }
    }
}
