using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceGoal : UIScrollElement {
        [SerializeField] Text _text;
        [SerializeField] Image _star;
        [SerializeField] Sprite _unlockStar;
        [SerializeField] Sprite _lockStar;

        public void SetData(string text, bool unlock) {
            _text.SetText(text);
            _star.SetSprite(unlock ? _unlockStar : _lockStar);
        }
    }
}

