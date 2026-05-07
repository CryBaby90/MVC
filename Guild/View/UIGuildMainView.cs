using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIGuildMainView : UIViewBase {
        public interface IViewEvent : IViewEventBase {

        }

        [SerializeField] UIButton _closedBtn;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
