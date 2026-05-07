using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossMainBuffItem : UIScrollElement {
        [SerializeField] Text _desc;
        [SerializeField] Image _upArrow;
        [SerializeField] Image _downArrow;

        public void SetData(ClanBoss_Buff buffConfig) {
            SetData(LocalizationManager.GetTranslation(buffConfig.Desc), buffConfig.Arrow);
        }

        public void SetData(string desc, int arrowStyle) {
            _desc.SetText(desc);
            if (arrowStyle == 0) {
                _downArrow.enabled = true;
                _upArrow.enabled = false;
            }
            else {
                _downArrow.enabled = false;
                _upArrow.enabled = true;
            }
        }
    }
}
