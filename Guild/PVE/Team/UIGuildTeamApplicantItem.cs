using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using UnityEngine.Events;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTeamApplicantItem : UIScrollElement {
        private UnityAction<bool, ulong> _action;
        private RoleBriefInfoModel _infoModel;

        public void SetData(RoleBriefInfoModel infoModel, UIScrollRect scrollRect, UnityAction<bool, ulong> action) {
            _infoModel = infoModel;
            _action = action;
            _uIHeadItem.SetData(infoModel, scrollRect, m_index);
            _textName.SetText(infoModel.Name);
            _textLevel.SetText("Lv." + infoModel.Level);
            _textPower.SetText(infoModel.Power.ToFoldString());
            _textRegionLevel.SetText(infoModel.RegionLevel);
            _btnAccpet.Setup(ClickAccpet);
            _btnReject.Setup(ClickReject);
        }

        private void ClickAccpet() {
            if (_action != null) {
                _action.Invoke(true, _infoModel.Uid);
            }
        }

        private void ClickReject() {
            if (_action != null) {
                _action.Invoke(false, _infoModel.Uid);
            }
        }
    }
}