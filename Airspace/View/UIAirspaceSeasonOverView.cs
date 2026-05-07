using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceSeasonOverView : UIViewBase {
        [SerializeField] Button _closedBtn;
        [SerializeField] Text _title;
        [SerializeField] Text _period;
        [SerializeField] Text _level;
        [SerializeField] Text _star;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if(param is UIParam<string, string, string, int> uiParam) {
                string title = uiParam.Value1;
                string period = uiParam.Value2;
                string level = uiParam.Value3;
                int star = uiParam.Value4;
                UpdateView(title, period, level, star);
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

        private void UpdateView(string title, string period, string level, int star) {
            _title.SetText(title);
            //_period.SetText(period);
            _level.SetText(level);
            _star.SetText(star.ToString());
        }
    }
}

