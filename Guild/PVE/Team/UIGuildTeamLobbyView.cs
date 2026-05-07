using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTeamLobbyView : UIViewBase {
        #region fields

        // 在下面定义字段
        public ClanPveAllGroupModel AllGroupModel;

        #endregion fields

        #region private methods

        #region view data

        private void UpdateViewData(UIParam param) {
            if (param is UIParam<ClanPveAllGroupModel> uiParam) {
                AllGroupModel = uiParam.Value;
            }
        }

        #endregion view data

        #endregion private methods

        public interface IViewEvent : IViewEventBase {
            void OnClickCreateBtn();

            void OnJoinTeamClick(ClanPveGroupModel teamInfo);
        }

        #region properties

        // 在下面定义属性

        #endregion properties

        #region overrides

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            UpdateViewData(param);
        }

        protected override void OnInit() {
            base.OnInit();

            if (!_isInit) {
                _btnClosed?.Setup(ClickCloseBtn);
                _btnCreate?.Setup(ClickCreateBtn);

                _scrollTeam.Initialize(_controller);
                _scrollTeam.onItemVisiable = OnItemVisiable;
            }
        }

        protected override void OnClose() {
            base.OnClose();
        }

        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);
        }

        #endregion overrides

        #region public methods

        public void Refresh(UIParam param) {
            UpdateViewData(param);
            UpdateScrollRect();
        }

        public void UpdateScrollRect() {
            _scrollTeam.SetElementAmount(AllGroupModel.GroupDataList.Count);
            //_goEmpty.gameObject.SetActive(AllGroupModel.GroupDataDict.Count <= 0);
        }

        #endregion public methods

        #region uievents

        private void OnItemVisiable(UIScrollElement element) {
            var index = element.m_index;
            var item = element as UIGuildTeamItem;
            var model = AllGroupModel.GroupDataList[index];
            item?.SetData(model);
            item?.SetJoinCallback(OnJoinTeamClick);
            item?.SetupView();
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickCreateBtn() {
            (_clickEvent as IViewEvent)?.OnClickCreateBtn();
        }

        public void OnJoinTeamClick(ClanPveGroupModel teamInfo) {
            (_clickEvent as IViewEvent)?.OnJoinTeamClick(teamInfo);
        }

        #endregion uievents
    }
}