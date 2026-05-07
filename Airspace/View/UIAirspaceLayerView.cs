using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceLayerView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickRewardButton();
            void ClickItem(AirSpaceOneLayerModel layerModel);
            void ClickItemTask(AirSpaceOneLayerModel layerModel);
            void ClickSeasonButton();
            void ClickInfoBtn();
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIAutoSnapScrollRect _uIScrollRect;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] UIButton _rewardButton;
        [SerializeField] UIButton _seasonButton;
        [SerializeField] UIRedPointItem _redPoint;

        IReadOnlyList<AirSpaceOneLayerModel> _layerModelList;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _rewardButton?.Dispose();
            _seasonButton?.Dispose();
        }

        private void OnScrollRectMovingSelect(int selectIndex) {
            for (int i = 0; i < _uIScrollRect.GetElementAmount(); ++i) {
                var item = _uIScrollRect.GetElemenet(i) as UIAirspaceLayerItem;
                item?.Select(i == selectIndex ? true : false);
            }
        }

        private void Init() {
            _uIScrollRect.Setup(_controller, onSelectIn: OnScrollRectMovingSelect, onMovingSelect: OnScrollRectMovingSelect);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _rewardButton?.Setup(ClickRewardButton);
            _seasonButton?.Setup(ClickSeasonButton);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickRewardButton() {
            (_clickEvent as IViewEvent)?.ClickRewardButton();
        }


        private void ClickSeasonButton() {
            (_clickEvent as IViewEvent)?.ClickSeasonButton();
        }

        public void SetRedPoint(int nextSeasonId) {
            _redPoint.SetParam(-1, nextSeasonId);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var layerItem = (item as UIAirspaceLayerItem);
            if (index < _layerModelList.Count) {
                layerItem?.SetData(_layerModelList[index], ClickItem, ClickItemTask);
            }
            else {
                layerItem?.SetComingSoon(ClickSeasonButton);
            }
        }

        private void ClickItem(AirSpaceOneLayerModel layerModel) {
            (_clickEvent as IViewEvent)?.ClickItem(layerModel);
        }

        private void ClickItemTask(AirSpaceOneLayerModel layerModel) {
            (_clickEvent as IViewEvent)?.ClickItemTask(layerModel);
        }

        public void UpdatePanel(AirSpaceOneSeasonModel seasonModel, int nextLayerIndex, AirSpaceOneSeasonModel nextSeasonModel, bool scrollToFirst = true) {
            if (seasonModel == null) return;

            _layerModelList = seasonModel.GetOneLayerModelLists();
            if (scrollToFirst) {
                _uIScrollRect.OnCreateItemsComplete += () => {
                    OnScrollRectMovingSelect(nextLayerIndex);
                };
                _uIScrollRect.SetDefaultSelect(nextLayerIndex);
            }
            if (nextSeasonModel == null) {
                _uIScrollRect.SetElementAmount(_layerModelList.Count + 1);
            }
            else {
                _uIScrollRect.SetElementAmount(_layerModelList.Count);
            }
        }
    }
}
