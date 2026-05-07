using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveRelicEditView : UIRelicEditView {
        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            if (param is UIParam<IElementDragonModel, List<AirspaceRelicTagModel>, IReadOnlyList<IRelicPosModel>, IReadOnlyList<IRelicModel>> uiParam) {
                var viewData = new RelicEditPanelMono.ViewData() {
                    CurDragonModel = uiParam.Value1,
                    RelicTags = uiParam.Value2,
                    RelicPosOriginalList = uiParam.Value3,
                    RelicOriginalList = uiParam.Value4,
                };

                _relicEditPanel?.SetData(viewData, _controller, this);
            }
        }
    }
}
