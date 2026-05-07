using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildApplicantItem : UIScrollElement {
        [SerializeField] UIHeadView _headView;
        [SerializeField] Text _name;
        [SerializeField] Text _level;
        [SerializeField] Text _power; 
        [SerializeField] UIButton _accpetBtn;
        [SerializeField] UIButton _rejectBtn;

        UnityAction<bool, ulong> _action;
        RoleBriefInfoModel _infoModel;

        public void SetData(RoleBriefInfoModel infoModel, UIScrollRect scrollRect, UnityAction<bool, ulong> action) {
            this._infoModel = infoModel;
            this._action = action;
            _headView.SetData(infoModel, uIScrollRect: scrollRect, index: m_index);
            _name.SetText(infoModel.Name);
            _level.SetText("Lv." + infoModel.Level);
            _power.SetText(infoModel.Power.ToFoldString());
            _accpetBtn.Setup(ClickAccpet);
            _rejectBtn.Setup(ClickReject);
        }

        private void ClickAccpet() {
            if(_action != null) {
                _action.Invoke(true, this._infoModel.Uid);
            }
        }

        private void ClickReject() {
            if (_action != null) {
                _action.Invoke(false, this._infoModel.Uid);
            }
        }
    }
}
