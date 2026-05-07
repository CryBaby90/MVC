using HotFix_Project.Table;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceSeasonBuffView : UIViewBase {
        [SerializeField] Button _closedBtn;
        [SerializeField] Text _title;
        [SerializeField] Text _desc;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if(param is UIParam<Airspace_Season> uiParam) {
                var config = uiParam.Value;
                var title = LocalizationManager.GetTranslation(config.BuffNameText);
                var desc = LocalizationManager.GetTranslation(config.TipsText);
                UpdateView(title, desc);
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn.RemoveAllListeners();
        }

        private void Init() {
            _closedBtn.AddListener(ClickClosedBtn);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void UpdateView(string title, string desc) {
            _title.SetText(title);
            _desc.SetText(desc);
        }
    }
}

