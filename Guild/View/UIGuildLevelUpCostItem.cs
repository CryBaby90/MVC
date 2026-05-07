using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildLevelUpCostItem : UIScrollElement {
        [SerializeField] ComProp _comProp;
        [SerializeField] Text _count;

        public override void OnStart() {
            base.OnStart();
            _comProp.Initialize();
        }

        public void SetData(UIGuildLevelUpView.LvlUpItem lvlUpItem) {
            _comProp.RefreshData(lvlUpItem.PropModel);
            string color = "FFFFFF";
            if (lvlUpItem.CurCount < lvlUpItem.Count) {
                color = "FF0000";
            }
            _count.SetText($"<color=#{color}>{lvlUpItem.CurCount}</color>/{lvlUpItem.Count}");
        }
    }
}
