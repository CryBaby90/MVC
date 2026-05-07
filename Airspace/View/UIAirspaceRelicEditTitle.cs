using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicEditTitle : UIScrollElement {
        [SerializeField] Text _title;
        [SerializeField] UIButton _infoBtn;

        string _infoText;

        public void SetData(string title, string infoText) {
            _title.SetText(title);
            _infoBtn.Setup(OnInfoBtn);
            _infoText = infoText;
            _infoBtn.gameObject.SetActive(string.IsNullOrEmpty(_infoText) ? false : true);
        }

        private void OnInfoBtn() {
            if(!string.IsNullOrEmpty(_infoText)) {
                var title = LocalizationManager.GetTranslation("DragonBlessInfoContent");
                var desc = _infoText;
                UIManager.Instance.OpenUI<UIInfoPanelController>(new UIParam<string, string>(title, desc));
            }
        }
    }
}

