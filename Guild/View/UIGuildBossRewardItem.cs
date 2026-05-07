using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static HotFix_Project.UI.View.UIGuildBossRewardView;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossRewardItem : UIScrollElement {
        [SerializeField] Text _levelText;
        [SerializeField] Text _btnText;
        [SerializeField] UIButton _btn;
        [SerializeField] Image _mask;
        [SerializeField] UIScrollRect _uIScrollRect;

        TaskData _taskData;
        Action<TaskData> _action;

        public override void OnStart() {
            base.OnStart();

            _btn.Setup(OnClick);
            _uIScrollRect.Initialize();
            _uIScrollRect.onItemVisiable = OnItemVisiable;
        }

        public void SetData(TaskData taskData, Action<TaskData> action) {
            _taskData = taskData;
            _mask.enabled = false;
            _btn.DisableButton();
            if(_taskData.TaskStatus == ETaskStatus.InProgress) {
                _btnText.SetText(LocalizationManager.GetTranslation("NotReach"));
            }
            else if(_taskData.TaskStatus == ETaskStatus.Done) {
                _btn.EnableButton();
                _btnText.SetText(LocalizationManager.GetTranslation("Collect"));
            }
            else if(_taskData.TaskStatus == ETaskStatus.GotAward) {
                _mask.enabled = true;
                _btnText.SetText(LocalizationManager.GetTranslation("AlreadyCollect"));
            }
            _action = action;
            _levelText.SetText(taskData.Title);
            _uIScrollRect.SetElementAmount(_taskData.PropModels.Count);
        }

        private void OnClick() {
            if(_action != null) {
                _action.Invoke(_taskData);
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var prop = item as UIGuildBossRewardProp;
            prop?.SetData(_taskData.PropModels[index]);
        }

        public ETaskStatus GetTaskStatus() {
            return _taskData.TaskStatus;
        }
    }
}
