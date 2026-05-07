using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTaskView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickInfoBtn();
            void ClickLvlUpBtn();
            void ClickRefreshBtn();
            void ClickReceiveAllBtn();
            void StartOrTask(RoleClanTaskOne roleClanTaskOne, List<IPropModel> propList);
            void TaskBatchStart(IReadOnlyList<RoleClanTaskOne> taskLists);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] Text _level;
        [SerializeField] Text _refreshTimer;
        [SerializeField] UIButton _lvlUpBtn;
        [SerializeField] UIButton _refreshBtn;
        [SerializeField] UIButton _receiveAllBtn;
        [SerializeField] Text _receiveAllBtnText;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] CanvasGroup _noTips;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] Text _title;

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        [Header("提示弹窗")]
        [SerializeField] GameObject _lvlTips;
        [SerializeField] UIButton _lvlTipsOpenBtn;
        [SerializeField] UIButton _lvlTipsCloseBtn;
        [SerializeField] RectTransform _lvlTipsRect;
        [SerializeField] RectTransform _lvlTipsAnchor;

        IReadOnlyList<RoleClanTaskOne> _taskLists;
        Dictionary<int, List<IPropModel>> _taskRewards = new Dictionary<int, List<IPropModel>>();
        Dictionary<int, List<IPropModel>> _extraTaskRewards = new Dictionary<int, List<IPropModel>>();

        int timerGap = 1; //秒
        float timer = 1;
        long targetTime;
        bool _showReceiveAll = false;
        bool _startAllTask = true;
        StringBuilder sb = new StringBuilder();

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<IReadOnlyList<RoleClanTaskOne>, int, int> uiParam) {
                UpdatePanel(uiParam.Value1, uiParam.Value2, uiParam.Value3);
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _lvlUpBtn?.Dispose();
            _refreshBtn?.Dispose();
            _receiveAllBtn?.Dispose();

            _processSlider.onValueChanged.RemoveAllListeners();

            _lvlTipsCloseBtn?.Dispose();
            _lvlTipsOpenBtn?.Dispose();
        }

        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);

            try {
                timer += Time.deltaTime;
                if (timer >= timerGap) {
                    timer = 0;
                    var time = targetTime - (long)TimeManager.Instance.GetServerTimeSeconds();
                    if (time < 0) {
                        time = 0;
                        UpdateTargetTime();
                    }

                    sb.Clear();
                    sb.Append(Utility.GameUtility.Time.GetRemainTimeDesc((ulong)time));
                    sb.Append(LocalizationManager.GetTranslation("LaterRefresh"));
                    _refreshTimer.SetText(sb.ToString());
                }


                for (int i = 0; i < _uIScrollRect.GetElementAmount(); ++i) {
                    var taskItem = _uIScrollRect.GetElemenet(i) as UIGuildTaskItem;
                    taskItem?.OnUpdate(delta);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【UIGuildTask】: OnUpdate : " + ex.Message);
            }
        }

        private void Init() {
            UpdateTargetTime();

            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _lvlUpBtn?.Setup(ClickLvlUpBtn);
            _refreshBtn?.Setup(ClickRefreshBtn);
            _receiveAllBtn?.Setup(ClickReceiveAllBtn);

            _processSlider.onValueChanged.AddListener((float value) => {
                _processImage.enabled = value == 0 ? false : true;
            });

            _lvlTipsRect.position = _lvlTipsAnchor.position;
            _lvlTipsCloseBtn?.Setup(ClickLvlTipsCloseBtn);
            _lvlTipsOpenBtn?.Setup(ClickLvlTipsOpenBtn);

            _title.rectTransform.sizeDelta = new Vector2(_title.preferredWidth + 20, _title.rectTransform.sizeDelta.y);
        }

        private void UpdateTargetTime() {
            var curTime = TimeUtility.StartTime.AddSeconds(TimeManager.Instance.GetServerTimeSeconds());
            var nextTime = curTime.AddDays(1);
            nextTime = new DateTime(nextTime.Year, nextTime.Month, nextTime.Day, 6, 0, 0);
            targetTime = (long)(nextTime - TimeUtility.StartTime).TotalSeconds;
        }

        public void UpdatePanel(IReadOnlyList<RoleClanTaskOne> taskLists, int level, int exp) {
            this._taskLists = taskLists;
            _noTips.alpha = _taskLists.Count > 0 ? 0 : 1;
            _refreshTimer.enabled = _taskLists.Count > 0 ? true : false;
            _refreshBtn.gameObject.SetActive(_taskLists.Count > 0 ? true : false);
            _receiveAllBtn.gameObject.SetActive(_taskLists.Count > 0 ? true : false);

            UpdateLevelInfo(level, exp);
            UpdateTasks();
            CheckTaskCanReceive();
        }

        public void UpdateLevelInfo(int level, int exp) {
            _level.SetText("Lv." + level.ToString());
            var clanLvlTable = TableManager.GetInstance().GetTableItem<ClanTask_Level>(level + 1);
            if (clanLvlTable == null) {
                clanLvlTable = TableManager.GetInstance().GetTableItem<ClanTask_Level>(level);
                _lvlUpBtn.gameObject.SetActive(false);
            }
            else {
                _lvlUpBtn.gameObject.SetActive(true);
            }
            if (clanLvlTable != null) {
                _processText.SetText($"{exp}/{clanLvlTable.Exp}");
                _processSlider.value = clanLvlTable.Exp;
                _processSlider.maxValue = clanLvlTable.Exp;
                _processSlider.value = exp;

                if (clanLvlTable.Exp > 0 && exp > 0) {
                    float rate = (float)exp / (float)clanLvlTable.Exp;
                    if (rate <= 0.03) {
                        _processSlider.value = (float)exp * 0.03f;
                    }
                }
            }
            else {
                DBug.LogError("【UIGuildTask】: LevelTable is NULL! Currnet Level : " + level);
            }
        }

        private void UpdateTasks() {
            try {
                _taskRewards.Clear();
                _extraTaskRewards.Clear();
                for (int i = 0; i < _taskLists.Count; ++i) {
                    var task = _taskLists[i];
                    var table = TableManager.GetInstance().GetTableItem<ClanTask_Tasks>(task.Id);
                    if (table != null) {
                        if (!_taskRewards.ContainsKey(table.ID)) {
                            var rewards = table.Rewards;
                            List<IPropModel> propModels = new List<IPropModel>();
                            foreach (var award in rewards) {
                                PropModel pm = new PropModel(award[0], award[1]);
                                propModels.Add(pm);
                            }
                            _taskRewards.Add(task.Id, propModels);
                        }
                        if (table.ExtraReward != null && table.ExtraReward.Length > 0 && !_extraTaskRewards.ContainsKey(table.ID)) {
                            var rewards = table.ExtraReward;
                            List<IPropModel> propModels = new List<IPropModel>();
                            foreach (var award in rewards) {
                                PropModel pm = new PropModel(award[0], award[1]);
                                propModels.Add(pm);
                            }
                            _extraTaskRewards.Add(task.Id, propModels);
                        }
                    }
                }

                _uIScrollRect.SetElementAmount(0);
                _uIScrollRect.SetElementAmount(_taskLists.Count);
            }
            catch (Exception ex) {
                DBug.LogError("【UIGuildTask】: InitTaskRewards " + ex.Message);
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var taskItem = (item as UIGuildTaskItem);
            taskItem?.SetData(_taskLists[index], _taskRewards, _extraTaskRewards, OnTaskItemClick);
            taskItem?.SetReceiveAction(CheckTaskCanReceive);
        }

        private void OnTaskItemClick(RoleClanTaskOne roleClanTaskOne, List<IPropModel> propList) {
            (_clickEvent as IViewEvent)?.StartOrTask(roleClanTaskOne, propList);
        }

        private void CheckTaskCanReceive() {
            _showReceiveAll = false;
            _startAllTask = true;

            for (int i = 0; i < _taskLists.Count; ++i) {
                var task = _taskLists[i];
                var table = TableManager.GetInstance().GetTableItem<ClanTask_Tasks>(task.Id);
                if (table != null) {
                    if (task.Status == ClanTaskStatus.KClanTaskStatusStart) {
                        ulong duration = (ulong)table.Duration * 60;
                        var receiveTime = (ulong)(task.StartTick) + duration;
                        var curTime = TimeManager.Instance.GetServerTimeSeconds();
                        if (curTime >= receiveTime) {
                            _showReceiveAll = true;
                        }
                    }
                    else if (task.Status == ClanTaskStatus.KClanTaskStatusNone) {
                        _startAllTask = false;
                    }
                }
            }

            if (_showReceiveAll) {
                _receiveAllBtnText.SetText(LocalizationManager.GetTranslation("QuickClaim"));
            }
            else {
                _receiveAllBtnText.SetText(LocalizationManager.GetTranslation("ClanTaskStartQuickly"));
            }
            if (_startAllTask) {
                _refreshTimer.enabled = false;
                _refreshBtn.DisableButton();
            }
            else {
                _refreshTimer.enabled = true;
                _refreshBtn.EnableButton();
            }
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickLvlUpBtn() {
            (_clickEvent as IViewEvent)?.ClickLvlUpBtn();
        }

        private void ClickRefreshBtn() {
            (_clickEvent as IViewEvent)?.ClickRefreshBtn();
        }

        private void ClickReceiveAllBtn() {
            if (_showReceiveAll) {
                (_clickEvent as IViewEvent)?.ClickReceiveAllBtn();
            }
            else {
                (_clickEvent as IViewEvent)?.TaskBatchStart(_taskLists);
            }
        }

        private void ClickLvlTipsCloseBtn() {
            _lvlTips.SetActive(false);
        }

        private void ClickLvlTipsOpenBtn() {
            _lvlTips.SetActive(true);
        }
    }
}
