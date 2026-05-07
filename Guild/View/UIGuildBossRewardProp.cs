using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossRewardProp : UIScrollElement {
        [SerializeField] ComProp _comProp;
        [SerializeField] Image _tick;

        public override void OnStart() {
            base.OnStart();

            _comProp.Initialize();
        }

        public void SetData(IPropModel propModel) {
            _comProp.RefreshData(propModel);
            _tick.enabled = false;
        }
    }
}
