using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRewardProp : UIScrollElement {
        [SerializeField] ComProp _comProp;
        [SerializeField] CanvasGroup _mask;

        public override void OnStart() {
            base.OnStart();

            _comProp.Initialize();
        }

        public void SetData(IPropModel propModel, AirspaceReward starReward) {
            _comProp.RefreshData(propModel);
            _mask.alpha = starReward.TaskProcessStatus == Datap.TaskProcessStatus.GotAward ? 1 : 0;
        }
    }
}

