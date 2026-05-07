using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceGORelicItem : UIScrollElement {
        [SerializeField] UIElementDragonRelicSkillItem _relicItem;
        [SerializeField] Button _clickBtn;

        RelicPreviewModel _data;
        Action<RelicPreviewModel> _action;

        public override void OnStart() {
            base.OnStart();

            _clickBtn.RemoveAllListeners();
            _clickBtn.AddListener(OnClick);
        }

        public void SetData(RelicPreviewModel relicPreviewModel, Action<RelicPreviewModel> action) {
            this._data = relicPreviewModel;
            this._action = action;
            _relicItem.SetNormalRelic(relicPreviewModel.data, framePath: relicPreviewModel.framePath);
        }

        private void OnClick() {
            if(_action != null) {
                _action.Invoke(_data);
            }
        }
    }
}
