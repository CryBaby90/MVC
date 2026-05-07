using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossStartView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(IElementDragonModel curDragon);
            void ClickEquipBtn(IElementDragonModel curDragon);
            void OnSelectDragon(IElementDragonModel curDragon);
            List<IElementDragonModel> ClickGetAssistList();
            void ClickApplyFriend(ulong uid);
        }

        public enum ViewType {
            Assist,
            NoAssist,
        }

        public struct DragonInfo {
            public ElementDragonModel DragonModel;
            public int MaxTimes;
            public int CurTimes;
        }

        public struct ViewData {
            public IReadOnlyList<DragonInfo> DragonList;
            public ViewType ViewType;
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;
        [SerializeField] UIButton _editBtn;
        [SerializeField] RectTransform _listRect;
        [SerializeField] float _changeRectHeightValue;
        [SerializeField] CanvasGroup _emptyTips;
        [SerializeField] CanvasGroup _ownDragonCanvasGroup;
        [SerializeField] CanvasGroup _assistDragonCanvasGroup;
        [SerializeField] UIRedPointItem _reddot;
        [SerializeField] UIScrollRect _ownDragonScrollRect;
        [SerializeField] UIScrollRect _assistDragonScrollRect;
        [SerializeField] UISwitchButton _switchDragonBtn;
        [SerializeField] Text _switchBtnRightText;
        [SerializeField] Text _noDragonTipText;
        [SerializeField] Text _noAssistTips;

        //IReadOnlyList<DragonInfo> _dragonList;
        IElementDragonModel _curDragon;
        List<IElementDragonModel> _assistDragonList;
        private HashSet<ulong> _applyFriendUidList;
        bool _isAssistPage = false;
        bool _isSendAssist = false;
        int _remianAssistCnt = 0;
        ViewData _viewData;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if(param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                _noAssistTips.enabled = _viewData.ViewType == ViewType.NoAssist ? true : false;
                _switchDragonBtn.gameObject.SetActive(_viewData.ViewType == ViewType.Assist ? true : false);
                OnClickDragonItem(true, null);
                UpdateDragonList();
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();
            _editBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);
            _editBtn?.Setup(ClickEquipBtn);
            _switchDragonBtn?.InitButton(ClickSwtichDragonBtn,false);
            _ownDragonScrollRect.Initialize(_controller);
            _ownDragonScrollRect.onItemVisiable = OnDragonItemVisiable;
            _assistDragonScrollRect.Initialize(_controller);
            _assistDragonScrollRect.onItemVisiable = OnDragonItemVisiable;
            SetViewInfo();
        }

        void SetViewInfo() {
            var assistMode = Utility.GameUtility.GetElementDragonAssistInfo(EChapterMainType.ChapterMainTypeClanBoss);
            if (assistMode.period == EStatPeriodType.StatPeriodNone) {
                _switchDragonBtn.gameObject.SetActive(false);
                _listRect.AddSizeDeltaY(_changeRectHeightValue);
                return;
            }
            //助战
            if (ConditionDataManager.CheckSystemUnlock(Table.ESysType.SysFriendAssist, out string tip)) {
                var info = Utility.GameUtility.GetElementDragonAssistInfo(EChapterMainType.ChapterMainTypeClanBoss);
                if (info.period != EStatPeriodType.StatPeriodNone) {
                    var useTimes = PlayerDataManager.Instance.FindStatValue(info.period, Datap.StatModel.KStatFriendAssist, (int)EChapterMainType.ChapterMainTypeClanBoss);
                    _remianAssistCnt = info.MaxTimes - (int)useTimes;
                    _switchBtnRightText.SetText(ExtensionLocalizationString.FormatKey("CanHelpTimes", _remianAssistCnt, info.MaxTimes));
                }
            }
            else {
                _switchDragonBtn?.SetActive(false);
                _switchBtnRightText.SetText(tip);
            }
        }

        private void ClickSwtichDragonBtn(bool isAssistPage) {
            _isAssistPage = isAssistPage;
            if (_assistDragonList == null && !_isSendAssist) {
                _isSendAssist = true;
                _assistDragonList = (_clickEvent as IViewEvent)?.ClickGetAssistList();
            }
            UpdateDragonList();
        }

        public void UpdateAssistList(List<IElementDragonModel> models) {
            _assistDragonList = models;
            UpdateDragonList();
        }

        void UpdateDragonList() {
            if (!_isAssistPage) {
                _ownDragonCanvasGroup.SetActive(true);
                _assistDragonCanvasGroup.SetActive(false);
                _ownDragonScrollRect.SetElementAmount(_viewData.DragonList.Count);
                _editBtn.gameObject.SetActive(true);
                if (_viewData.DragonList == null || _viewData.DragonList.Count == 0) {
                    _noDragonTipText.SetText(LocalizationManager.GetTranslation("NoElementDragon"));
                    _emptyTips.alpha = 1;
                }
                else {
                    _emptyTips.alpha = 0;
                }
            }
            else {
                _assistDragonCanvasGroup.SetActive(true);
                _ownDragonCanvasGroup.SetActive(false);
                _assistDragonList?.Sort(Utility.GameUtility.CompareAssistDragon);
                _assistDragonScrollRect.SetElementAmount(_assistDragonList != null && _assistDragonList.Count > 0 ? _assistDragonList.Count : 0);
                _editBtn.gameObject.SetActive(false);
                if (_assistDragonList == null || _assistDragonList.Count == 0) {
                    _noDragonTipText.SetText(LocalizationManager.GetTranslation("NoAssistDragon"));
                    _emptyTips.alpha = 1;
                }
                else {
                    _emptyTips.alpha = 0;
                }
            }
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            (_clickEvent as IViewEvent)?.ClickConfirmBtn(_curDragon);
        }

        private void ClickEquipBtn() {
            (_clickEvent as IViewEvent)?.ClickEquipBtn(_curDragon);
        }

        private void OnDragonItemVisiable(UIScrollElement element) {
            int index = element.m_index;
            if (element as UIGuildBossStartItem is var item && item != null) {
                var data = _viewData.DragonList[index];
                var model = data.DragonModel;
                item?.SetData(model, data.CurTimes, data.MaxTimes, OnClickDragonItem);
                item?.Select(_curDragon != null && _curDragon.UID == model.UID ? true : false);
            } else if (element as UIAssistDragonSelectItem is var assistItem && assistItem != null) {
                var assistDragon = _assistDragonList[index] as AssistDragon;
                assistItem.SetData(_assistDragonList[index], _applyFriendUidList != null && _applyFriendUidList.Contains(assistDragon.RoleUID), OnClickAssistItem, OnClickAddFriend);
                assistItem?.Select(_curDragon != null && assistDragon.UID == _curDragon.UID, -1);
            }
        }

        void OnClickAddFriend(ulong uid) {
            if (_applyFriendUidList == null)
                _applyFriendUidList = new HashSet<ulong>();
            if (!_applyFriendUidList.Contains(uid))
                (_clickEvent as IViewEvent)?.ClickApplyFriend(uid);
            _applyFriendUidList.Add(uid);
        }

        private void OnClickDragonItem(bool available, UIScrollElement element) {
            if (available) {
                RemoveItemSelect();
                var item = (element as PersonalPanelDragonItem);
                if (item != null) {
                    var active = item.ActiveSelf();
                    if (active) {
                        _curDragon = item.GetModel();
                    }
                    else {
                        _curDragon = null;
                    }
                    (_clickEvent as IViewEvent)?.OnSelectDragon(_curDragon);
                }
            }
            else {
                LogPanel.Log(LocalizationManager.GetTranslation("ClanBossDragonUsed"));
            }
        }

        private void OnClickAssistItem(UIScrollElement element) {
            if (_remianAssistCnt <= 0) {
                LogPanel.Log(LocalizationManager.GetTranslation_OrTermKey("HelpTimesNotEnough"));
                return;
            }
            var item = (element as UIAssistDragonSelectItem);
            if (item != null) {
                var itemDragon = item.GetModel();
                RemoveItemSelect();
                item.Select(true);
                _curDragon = itemDragon;
            }
        }

        void RemoveItemSelect() {
            if (_isAssistPage) {
                var elements = _assistDragonScrollRect.GetAllElement();
                if (elements != null) {
                    foreach (var item in elements) {
                        (item as UIAssistDragonSelectItem)?.Select(false);
                    }
                }
            }else{
                var elements = _ownDragonScrollRect.GetAllElement();
                if (elements != null) {
                    foreach (var item in elements) {
                        (item as UIGuildBossStartItem)?.Select(false);
                    }
                }
            }
        }
    }
}
