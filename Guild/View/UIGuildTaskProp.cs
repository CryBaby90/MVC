using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTaskProp : UIScrollElement {
        [SerializeField] ComProp _comProp;
        [SerializeField] CanvasGroup _tips;

        public override void OnStart() {
            base.OnStart();
            _comProp.Initialize();
        }

        public void SetData(IPropModel propModel) {
            _comProp.RefreshData(propModel);
            _tips.alpha = 0;
        }

        public void CreateCorner(CornerType cornerType) {
            _comProp.CreateCorner(cornerType);
        }

        public void SetDisable(bool isDisable) {
            _comProp.SetDisable(isDisable);
            _tips.alpha = isDisable ? 1 : 0;
        }
    }
}

