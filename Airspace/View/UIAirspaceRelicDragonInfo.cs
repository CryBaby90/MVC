using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicDragonInfo : UIScrollElement {
        [SerializeField] Text _dragonNames;
        [SerializeField] Text _levelNames;

        public void SetData(string dragonName) {
            List<string> dotResult = ExtensionLocalizationString.GetSplitDotStringList(dragonName);
            if (dotResult.Count <= 1) {
                _dragonNames.SetText(dragonName);
            }
            else {
                _dragonNames.SetText(dotResult[dotResult.Count - 1]);
            }
        }

        public void Show(bool show) {
            m_canvasGroup.alpha = show ? 1 : 0;
        }
    }
}

