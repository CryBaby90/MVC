using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveTransferView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn();
        }

        [SerializeField] Button _closeBtn;
        [SerializeField] UIButton _confirmBtn;

        protected override void OnInit() {
            base.OnInit();

            _closeBtn?.AddListener(_clickEvent.OnCloseHandler);
            _confirmBtn?.Setup((_clickEvent as IViewEvent).ClickConfirmBtn);
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.RemoveAllListeners();
            _confirmBtn?.Dispose();
        }
    }
}

