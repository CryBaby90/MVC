using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceStarRewardView : UIPopWindow {
        [SerializeField] UIButton _closedBtn;
        [SerializeField] Text _star;
        [SerializeField] Text _layer;
        [SerializeField] UIScrollRect _uIScrollRect;

        List<AirspaceReward> _starRewards;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<List<AirspaceReward>, AirSpaceOneLayerModel> uiParam) {
                _starRewards = uiParam.Value1;
                var oneLayerModel = uiParam.Value2;
                _layer.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("CL_Team_FloorIndex"), oneLayerModel.Layer));
                _star.SetText($"{oneLayerModel.Star}/{oneLayerModel.MaxStar}");
                _uIScrollRect.SetElementAmount(_starRewards.Count);
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var rewardItem = (item as UIAirspaceRewardItem);
            rewardItem?.SetData(_starRewards[index]);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
