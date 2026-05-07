using HotFix_Project.UI.Widgets;
using Datap;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;
using I2.Loc;
using System;
using HotFix_Project.Model;
using System.Text;
using UnityEngine.Events;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTaskItem : UIScrollElement {
        [SerializeField] Image _icon;
        [SerializeField] Text _name;
        [SerializeField] Text _timerText;
        [SerializeField] Text _process;
        [SerializeField] GameObject _btnGroup;
        [SerializeField] UIButton _startBtn;
        [SerializeField] UIButton _receiveBtn;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIRedPointItem _redPoint;
        [SerializeField] Image _dragonIcon;

        RoleClanTaskOne _data;
        ClanTask_Tasks _table;
        List<IPropModel> _propModels = new List<IPropModel>();
        int _normalRewardsCount = 0;
        UnityAction<RoleClanTaskOne, List<IPropModel>> _action;
        UnityAction _canReceiveAction;

        ulong _receiveTime;
        bool _updateStatus = false;
        int timerGap = 1; //秒
        float timer = 1;
        StringBuilder sb = new StringBuilder();
        Vector2 _processStartPos = Vector2.zero;

        public void OnUpdate(int delta) {
            try {
                if (!_updateStatus) return;
                timer += Time.deltaTime;
                if (timer >= timerGap) {
                    timer = 0;
                    var curTime = TimeManager.Instance.GetServerTimeSeconds();
                    if (curTime < _receiveTime) {
                        sb.Clear();
                        sb.Append(LocalizationManager.GetTranslation("CountDown") + " ");
                        sb.Append(Utility.GameUtility.Time.GetRemainTimeDesc(_receiveTime - curTime));
                        _timerText.SetText(sb.ToString());
                    }
                    else {
                        _updateStatus = false;
                        ShowReceiveBtn();
                    }
                }
            }
            catch (Exception ex) {
                DBug.LogError("【UIGuildTaskItem】: OnUpdate : " + ex.Message);
            }
        }


        public override void OnStart() {
            base.OnStart();

            _uIScrollRect.Initialize();
            _uIScrollRect.onItemVisiable = OnRewardItemVisiable;

            _startBtn?.Setup(ClickStartBtn);
            _receiveBtn?.Setup(ClickReceiveBtn);

            _processStartPos = _process.rectTransform.anchoredPosition;
        }

        private void OnRewardItemVisiable(UIScrollElement item) {
            int index = item.m_index;

            var propItem = item as UIGuildTaskProp;
            if (_propModels != null) {
                propItem?.SetData(_propModels[index]);
                if (index >= _normalRewardsCount) {
                    propItem?.SetDisable(_data.DragonId == 0 ? true : false);
                    propItem?.CreateCorner(CornerType.ExtraDropAwards);
                }
                else {
                    propItem?.SetDisable(false);
                }
            }
        }

        public void SetReceiveAction(UnityAction canReceiveAction) {
            _canReceiveAction = canReceiveAction;
        }

        public void SetData(RoleClanTaskOne roleClanTaskOne, Dictionary<int, List<IPropModel>> taskRewards, Dictionary<int, List<IPropModel>> extraTaskRewards, UnityAction<RoleClanTaskOne, List<IPropModel>> action) {
            try {
                _updateStatus = false;
                this._data = roleClanTaskOne;
                this._action = action;
                _dragonIcon.enabled = false;
                _table = TableManager.GetInstance().GetTableItem<ClanTask_Tasks>(_data.Id);
                _redPoint.SetParam(-1, _data.Id);
                _process.rectTransform.anchoredPosition = _processStartPos;
                ulong duration = (ulong)_table.Duration * 60;
                if (roleClanTaskOne.Status == ClanTaskStatus.KClanTaskStatusNone) {
                    _btnGroup.SetActive(true);
                    _startBtn.gameObject.SetActive(true);
                    _receiveBtn.gameObject.SetActive(false);
                    _process.enabled = false;
                    _timerText.enabled = true;
                    _timerText.SetText(LocalizationManager.GetTranslation("RankTime") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space) + TimeUtility.GetTimeSecond(duration));
                }
                else if (roleClanTaskOne.Status == ClanTaskStatus.KClanTaskStatusStart) {
                    _receiveTime = (ulong)(_data.StartTick) + duration;
                    var curTime = TimeManager.Instance.GetServerTimeSeconds();
                    if (curTime >= _receiveTime) {
                        ShowReceiveBtn();
                    }
                    else {
                        _btnGroup.SetActive(false);
                        _process.enabled = true;
                        _timerText.enabled = true;
                        _updateStatus = true;
                        if (roleClanTaskOne.DragonId != 0) {
                            var dragonTable = TableManager.GetInstance().GetTableItem<ElementDragon_Dragon>(roleClanTaskOne.DragonId);
                            if (dragonTable != null) {
                                _dragonIcon.enabled = true;
                                _dragonIcon.SetSprite(dragonTable.Bubble);
                            }
                        }
                    }
                }

                _icon.SetSprite(_table.Icon);
                _name.SetText(LocalizationManager.GetTranslation(_table.Name));

                _propModels.Clear();
                if (taskRewards.TryGetValue(_table.ID, out var propModels)) {
                    _propModels.AddRange(propModels);
                }
                else {
                    DBug.LogError("【UIGuildTaskItem】:  PropModel List is NULL");
                }
                _normalRewardsCount = _propModels.Count;
                if (extraTaskRewards.TryGetValue(_table.ID, out var extraPropModels)) {
                    _propModels.AddRange(extraPropModels);
                }
                _uIScrollRect.SetElementAmount(_propModels.Count);
            }
            catch (Exception ex) {
                DBug.LogError("【UIGuildTaskItem】:  " + ex.Message);
            }
        }

        private void ShowReceiveBtn() {
            _btnGroup.SetActive(true);
            _startBtn.gameObject.SetActive(false);
            _receiveBtn.gameObject.SetActive(true);
            _timerText.enabled = false;
            _process.enabled = false;
            _dragonIcon.enabled = false;

            if(_canReceiveAction != null) {
                _canReceiveAction.Invoke();
            }
        }

        private void ClickStartBtn() {
            if (_action != null) {
                _action.Invoke(_data, _propModels);
            }
        }

        private void ClickReceiveBtn() {
            if (_action != null) {
                _action.Invoke(_data, _propModels);
            }
        }
    }
}
