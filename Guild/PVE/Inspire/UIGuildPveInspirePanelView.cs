using Datap;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.UI.Widgets;
using HotFix_Project.Model;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveInspirePanelView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(long cost, long totelLiveness, int times);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;

        [SerializeField] Text _tips;
        [SerializeField] ShrinkText _desc;
        [SerializeField] GameObject _timePanel;
        [SerializeField] UIInfoTime _infoTime;
        [SerializeField] Text _dailyTimes;
        [SerializeField] Text _costText;
        [SerializeField] Image _costIcon;

        public struct ViewData {
            public bool HasAuth;
            public ulong OffTime;
            public long TotelLiveness; //总活跃度
            public int DailyLimit;
            public int Times;
            public string Dura;
            public IPropModel CostItem;
            public string EffectValue;
        }

        private ViewData _viewData;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if(param is UIParam<ViewData> uiParam) {
                UpdateView(uiParam.Value);
            }
        }


        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);
            _infoTime?.SetEndAction(OnTimeOut);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            (_clickEvent as IViewEvent)?.ClickConfirmBtn(_viewData.CostItem.Num, _viewData.TotelLiveness, _viewData.Times);
        }

        private void OnTimeOut() {
            _timePanel?.SetActive(false);
        }

        public void UpdateView(ViewData viewData) {
            _viewData = viewData;

            _desc?.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("ClanPveInspireNowDesc"), _viewData.EffectValue, _viewData.Dura));

            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            if(curTime < viewData.OffTime) {
                _timePanel?.SetActive(true);
                _infoTime?.Init(_viewData.OffTime);
            }
            else {
                _timePanel?.SetActive(false);
            }

            if(!_viewData.HasAuth) {
                _tips.enabled = true;
                _confirmBtn?.gameObject?.SetActive(false);
            }
            else {
                _tips.enabled = false;
                _confirmBtn?.gameObject?.SetActive(true);
                _dailyTimes?.SetText($"{LocalizationManager.GetTranslation("ClanPveTodayTime")}{_viewData.Times}/{_viewData.DailyLimit}");
                _costIcon?.SetSprite(_viewData.CostItem.Icon);
                if(_viewData.CostItem.Num <= _viewData.TotelLiveness) {
                    _costText?.SetText(_viewData.CostItem.Num.ToString());
                }
                else {
                    _costText?.SetText($"<color=red>{_viewData.CostItem.Num}</color>");
                }
            }
        }
    }
}
