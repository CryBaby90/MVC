using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceSeasonLayerView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickRewardButton();
            void ClickItem(AirSpaceOneLayerModel layerModel);
            void ClickItemTask(AirSpaceOneLayerModel layerModel);
            void ClickInfoBtn();
            void ClickWishButton();
            void ClickShopButton();
            void ClickRankButton();
            void ClickSeasonBtn();
            void ClickTopHallButton();
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIAutoSnapScrollRect _uIScrollRect;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] UIButton _rewardButton;
        [SerializeField] UIButton _seasonButton;
        [SerializeField] UIButton _wishButton;
        [SerializeField] UILockButton _shopButton;
        [SerializeField] UIButton _rankButton;
        [SerializeField] Text _shopTime;
        [SerializeField] Text _timeText;
        [SerializeField] RectTransform _time;
        [SerializeField] RectTransform _clock;
        [SerializeField] UIRedPointItem _redPoint;

        IReadOnlyList<AirSpaceOneLayerModel> _layerModelList;
        ActivityModel _activityModel;
        ulong _endTime = 0;

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _seasonButton?.Dispose();
            _rewardButton?.Dispose();
            _wishButton?.Dispose();
            _shopButton?.Dispose();
            _rankButton?.Dispose();
        }

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
        }

        int timerGap = 1; //秒
        float timer = 1;
        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);

            if(_endTime > 0) {
                timer += Time.deltaTime;
                if (timer >= timerGap) {
                    timer = 0;
                    UpdateTimeText();
                    UpdateShopTime();
                }
            }
        }

        private void OnScrollRectMovingSelect(int selectIndex) {
            for (int i = 0; i < _uIScrollRect.GetElementAmount(); ++i) {
                var item = _uIScrollRect.GetElemenet(i) as UIAirspaceLayerItem;
                item?.Select(i == selectIndex ? true : false);
            }
        }

        private void Init() {
            _uIScrollRect.Setup(_controller, onMovingSelect: OnScrollRectMovingSelect);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _seasonButton?.Setup(ClickSeasonBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _rewardButton?.Setup(ClickRewardButton);
            _wishButton?.Setup(ClickWishButton);
            _shopButton?.Setup(ClickShopButton);
            _rankButton?.Setup(ClickRankButton);
        }

        public void ClickClosedBtn() {
            _clickEvent.OnCloseHandler();
        }

        private void ClickSeasonBtn() {
            (_clickEvent as IViewEvent)?.ClickSeasonBtn();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickRewardButton() {
            (_clickEvent as IViewEvent)?.ClickRewardButton();
        }

        private void ClickWishButton() {
            (_clickEvent as IViewEvent)?.ClickWishButton();
        }

        private void ClickShopButton() {
            (_clickEvent as IViewEvent)?.ClickShopButton();
        }

        private void ClickRankButton() {
            (_clickEvent as IViewEvent)?.ClickRankButton();
        }

        private void ClickTopHallButton() {
            (_clickEvent as IViewEvent)?.ClickTopHallButton();
        }

        public void SetRedPoint(int normalSeasonId) {
            _redPoint.SetParam(-1, normalSeasonId);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var layerItem = (item as UIAirspaceLayerItem);
            if (index < _layerModelList.Count) {
                layerItem?.SetData(_layerModelList[index], ClickItem, ClickItemTask);
            }
            else {
                layerItem?.SetComingSoon(ClickTopHallButton);
            }
        }

        private void ClickItem(AirSpaceOneLayerModel layerModel) {
            (_clickEvent as IViewEvent)?.ClickItem(layerModel);
        }

        private void ClickItemTask(AirSpaceOneLayerModel layerModel) {
            (_clickEvent as IViewEvent)?.ClickItemTask(layerModel);
        }

        public void SetActivityModel(ActivityModel model) {
            _activityModel = model;
            UpdateShopTime();
        }

        private void UpdateShopTime() {
            if(_activityModel != null) {
                _shopTime.SetText(Utility.GameUtility.Time.GetRemainTimeDesc(_activityModel.GetActivityRemainTime(), false));
            }
        }

        public void UpdatePanel(AirSpaceOneSeasonModel seasonModel, int _nextLayerIndex, bool scrollToFirst = true) {
            if (seasonModel == null) return;
            
            _layerModelList = seasonModel.GetOneLayerModelLists();
            if (scrollToFirst) {
                _uIScrollRect.OnCreateItemsComplete += () => {
                    OnScrollRectMovingSelect(_nextLayerIndex);
                };
                _uIScrollRect.SetDefaultSelect(_nextLayerIndex);
            }

            _uIScrollRect.SetElementAmount(_layerModelList.Count + 1);
        }

        public void SetEndTime(ulong endTime) {
            _endTime = endTime;
            _timeText.gameObject.SetActive(true);
            UpdateTimeText();
        }

        private void UpdateTimeText() {
            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            if (curTime <= _endTime) {
                var leftTime = _endTime - curTime;
                _timeText.SetText(LocalizationManager.GetTranslation("RefreshTime") + " " + TimeUtility.GetTimeLeft(leftTime));
                var width = _timeText.preferredWidth;
                _clock.anchoredPosition = new Vector2(_time.anchoredPosition.x - width / 1.5f, _clock.anchoredPosition.y);
            }
        }
    }
}

