using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildDispatchView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickStartBtn(int selectDragonId);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _startBtn;
        [SerializeField] Text _title;
        [SerializeField] Text _desc;
        [SerializeField] CanvasGroup _noTips;
        [SerializeField] UIScrollRect _rewardScrollRect;
        [SerializeField] UIScrollRect _dragonScrollRect;
        [SerializeField] ComCond _comCond;

        IReadOnlyList<IPropModel> _propModels;
        IReadOnlyList<ElementDragonModel> _dragonList;
        IReadOnlyDictionary<int, int> _taskDic;
        bool _haveCondition = false;
        ClanTask_Tasks _config;
        int _normalRewardCount = 0;
        int _selectDragonId = 0;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            Init();

            if (param is UIParam<IReadOnlyList<IPropModel>, IReadOnlyList<ElementDragonModel>, IReadOnlyDictionary<int, int>, int, ClanTask_Tasks, bool> uiParam) {
                _propModels = uiParam.Value1;
                _dragonList = uiParam.Value2;
                _taskDic = uiParam.Value3;
                _normalRewardCount = uiParam.Value4;
                _config = uiParam.Value5;
                _haveCondition = uiParam.Value6;
                SetTitleAndDesc();
                SetComCond();
                UpdateRewardList();
                UpdateDragonList();
            }
        }
        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _startBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _startBtn?.Setup(ClickStartBtn);

            _rewardScrollRect.Initialize(_controller);
            _rewardScrollRect.onItemVisiable = OnRewardItemVisiable;

            _dragonScrollRect.Initialize(_controller);
            _dragonScrollRect.onItemVisiable = OnDragonItemVisiable;
        }

        private void UpdateRewardList() {
            if (_propModels != null)
                _rewardScrollRect.SetElementAmount(_propModels.Count);
        }

        private void UpdateDragonList() {
            if (_dragonList != null)
                _dragonScrollRect.SetElementAmount(_dragonList.Count);
            _noTips.alpha = _dragonList != null && _dragonList.Count > 0 ? 0 : 1;
        }

        private void SetTitleAndDesc() {
            if(_config != null) {
                _title.SetText(LocalizationManager.GetTranslation(_config.Name));
                _desc.SetText(LocalizationManager.GetTranslation(_config.Desc));
            }
        }

        private void SetComCond() {
            if (_config != null && _haveCondition) {
                var desc = LocalizationManager.GetTranslation(_config.ConditionDesc);
                var iconPath = ConditionDataManager.ActiveIcon;
                if (_dragonList.Count <= 0) {
                    iconPath = ConditionDataManager.InActiveIcon;
                }
                else {
                    desc = ExtensionLocalizationString.Format(ConditionDataManager.ActiveColorTextFormat, desc);
                }
                ComCondModel cond = new ComCondModel() {
                    path = iconPath,
                    text = desc,
                    count = 0,
                    goalValue = 0,
                };
                _comCond.SetData(cond);
            }
            else {
                _comCond.gameObject.SetActive(false);
            }
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickStartBtn() {
            (_clickEvent as IViewEvent)?.ClickStartBtn(_selectDragonId);
        }

        private void OnRewardItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var comItem = item as UIGuildDispatchProp;
            comItem?.Initialize();
            if (_propModels != null) {
                var propModel = _propModels[index];
                if(index < _normalRewardCount) {
                    comItem?.SetData(propModel);
                    comItem?.SetDisable(false);
                }
                else {
                    comItem?.SetData(propModel);
                    comItem?.SetDisable(_selectDragonId == 0 ? true : false);
                    comItem?.CreateCorner(CornerType.ExtraDropAwards);
                }
            }
        }

        private void OnDragonItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var dragonItem = item as UIGuildDispatchDragonItem;
            var dragonModel = _dragonList[index];
            dragonItem?.SetData(dragonModel);
            dragonItem?.SetClickAction(OnDragonItemClick);
            dragonItem?.Select(_selectDragonId);
            dragonItem?.Used(_taskDic.ContainsKey(dragonModel.Id) ? true : false);
        }

        private void OnDragonItemClick(int dragonId) {
            if(_taskDic.ContainsKey(dragonId)) {
                LogPanel.Log(LocalizationManager.GetTranslation("ElementDragonInUse"));
                return;
            }
            if(_selectDragonId == dragonId) {
                _selectDragonId = 0;
            }
            else {
                _selectDragonId = dragonId;
            }
            
            UpdateDragonList();
            UpdateRewardList();
        }
    }
}

