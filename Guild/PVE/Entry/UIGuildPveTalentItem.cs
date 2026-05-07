using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveTalentItem : UIScrollElement {
        [SerializeField] Image _icon;
        [SerializeField] Text _level;
        [SerializeField] UIButton _btn;

        ClanPveMonsterTalentData _talentData;
        Action<ClanPveMonsterTalentData> _action;

        public override void OnStart() {
            base.OnStart();

            _btn.Setup(OnClick);
        }

        private void OnClick() {
            if(_action != null) {
                _action.Invoke(_talentData);
            }
        }

        public void SetData(ClanPveMonsterTalentData talentData, Action<ClanPveMonsterTalentData> action) {
            _talentData = talentData;
            _action = action;
            _icon.SetSprite(_talentData.Icon);
            _level.SetText("Lv." + talentData.Level);
        }
    }
}
