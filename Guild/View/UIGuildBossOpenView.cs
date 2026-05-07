using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossOpenView : UIPopWindow {
        [SerializeField] Button _closeBtn;
        [SerializeField] Text _content;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.RemoveAllListeners();
        }

        private void Init() {
            _closeBtn?.AddListener(OnClickCloseBtn);
        }

        private void OnClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
