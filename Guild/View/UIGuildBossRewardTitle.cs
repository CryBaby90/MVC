using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossRewardTitle : UIScrollElement {
        [SerializeField] private Text _text;

        public void SetData(string title) {
            _text.SetText(title);
        }
    }
}
