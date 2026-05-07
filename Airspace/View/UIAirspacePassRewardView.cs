using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using Unity.Barracuda;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIAirspacePassRewardView : UIPopWindow {
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIScrollRect _uIScrollRect;

        List<AirspaceReward> _starRewards;
        int _startIndex = 0;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if (param is UIParam<List<AirspaceReward>> uiParam) {
                _starRewards = uiParam.Value;
                _uIScrollRect.SetElementAmount(_starRewards.Count);
                for (int i = 0; i < _starRewards.Count; ++i) {
                    if (_starRewards[i].TaskProcessStatus == Datap.TaskProcessStatus.InProgress) {
                        _startIndex = i;
                        break;
                    }
                }
                _uIScrollRect.MoveElementInScrollArea(_startIndex, true, Vector2.zero);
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
            rewardItem?.SetData(_starRewards[index], itemType: UIAirspaceRewardItem.AirspaceRewardItemType.Level);
            rewardItem?.Select(index == _startIndex ? true : false);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
