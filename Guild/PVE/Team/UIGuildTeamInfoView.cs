using System.Collections.Generic;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using HotFix_Project.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public enum TeamInfoPage {
        Info,
        Apply
    }

    public partial class UIGuildTeamInfoView : UIPopWindow {
        #region bindings

        // 在下面定义序列化字段（使用一键生成绑定工具替换，这个不用填了）
        [SerializeField] private ToggleGroup _content;

        #endregion bindings

        public interface IViewEvent : IViewEventBase {
            void OnBtnLeave();

            void OnBtnDisMiss();

            void OnBtnGo(ClanPveCollectBuffPoint point);

            void OnBtnReplace(ClanPveCollectBuffPoint point);

            void OnBtnApplyItem(bool accept, ulong uid);
        }

        #region fields

        // 在下面定义字段
        private ClanPveGroupModel _groupModel;

        private readonly List<UIGuildTeamSlotItem> _monoMemberList = new List<UIGuildTeamSlotItem>(3);

        #endregion fields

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
                _monoMemberList.Clear();
                _monoMemberList.Add(_scriptTeamSlotItem0);
                _monoMemberList.Add(_scriptTeamSlotItem1);
                _monoMemberList.Add(_scriptTeamSlotItem2);

                _btnLeave?.Setup(ClickLeave);
                _btnDismiss?.Setup(ClickDisMiss);
                _btnExit?.Setup(ClickCloseBtn);
                _btnAddAddition?.Setup(ClickAddAddition);
                _btnCloseAdditionSelect?.Setup(ClickCloseAddAddition);
                _btnGo?.Setup(ClickBtnGo);
                _btnReplace?.Setup(ClickBtnReplace);

                _scrollApplication.Initialize(_controller);
                _scrollApplication.onItemVisiable = OnApplyItemVisiable;

                _scrollAddtion.Initialize(_controller);
                _scrollAddtion.onItemVisiable = OnAdditionItemVisiable;

                _toggleTeamInfo.onValueChanged.AddListener(result => {
                    if (result) {
                        SwitchPage(TeamInfoPage.Info);
                    }
                });

                _toggleApplication.onValueChanged.AddListener(result => {
                    if (result) {
                        SwitchPage(TeamInfoPage.Apply);
                    }
                });
            }

            UpdateInfoPage();
            UpdateApplicationPage();
            _toggleTeamInfo.isOn = true;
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
            UpdateInfoPage();
            UpdateApplicationPage();
        }

        public void UpdateMemberView() {
            //显示成员
            if (_groupModel == null || _groupModel.MembersList == null) {
                return;
            }

            var members = _groupModel.MembersList;
            for (var i = 0; i < _monoMemberList.Count; i++) {
                var slot = _monoMemberList[i];
                if (i < members.Count) {
                    var guildMemberModel = GuildDataManager.Instance.MyGuild.GetMember((ulong)members[i].Uid);
                    if (guildMemberModel != null) {
                        var isLeader = members[i].Post == ClanPveGroupPost.KClanPveGroupPostOwner;
                        if (i == 0) {
                            slot.SetupOccupied(guildMemberModel, isLeader,bubblePivot:FriendBubbleView.FriendBubblePivot.Left);
                        }
                        else {
                            slot.SetupOccupied(guildMemberModel, isLeader,bubblePivot:FriendBubbleView.FriendBubblePivot.Right);
                        }
                    }
                }
                else {
                    slot.SetupEmpty(OnSlotEmptyClick);
                    slot.SetEmptyButtonEnabled(false);
                }
            }
        }

        #endregion public methods

        #region private methods

        #region view data

        private void SwitchPage(TeamInfoPage page) {
            _canvasTeamInfoPage.CustomActive(page == TeamInfoPage.Info);
            _canvasApplicationPage.CustomActive(page == TeamInfoPage.Apply);

            if (page != TeamInfoPage.Apply) {
                ShowAdditionSelect(false);
            }
        }

        private void ShowAdditionSelect(bool bShow) {
            _canvasAdditionSelect.CustomActive(bShow);
        }

        public void UpdateInfoPage() {
            ShowAdditionSelect(false);

            var isMyLeader = _groupModel.LeaderUid == PlayerDataManager.Instance.UID;
            //显示成员
            UpdateMemberView();

            _btnDismiss.gameObject.SetActive(isMyLeader);
            _btnLeave.gameObject.SetActive(!isMyLeader);

            //刷新采集加成据点信息
            var hasBuffInfo = _groupModel.HasSetBuffInfo();
            var buffPoint = _groupModel.OgnData.BuffPoint;

            UpdateAdditionScrollRect();
            if (hasBuffInfo) {
                var mapModel = GuildDataManager.Instance.MyGuild.ClanPveModel.GetPveMapModel(buffPoint.MapId);
                var areaModel = mapModel.GetPveAreaModel(buffPoint.AreaId);
                //已设置过采集据点加成
                _canvasNoAddition.CustomActive(false);
                _canvasAddition.CustomActive(true);
                _canvasNoAdditionLeader.CustomActive(false);
                _imageAdditionNow.SetSprite(areaModel.StageIcon);
                _textAreaName.SetText(mapModel.MapName);
                
                _btnReplace.gameObject.SetActive(isMyLeader && _groupModel.PveBuffSetToday <= 0);
                
                var areaCollect = _groupModel.CollectAreaDic[buffPoint.MapId];
                _goImageAdditionNowAll.gameObject.CustomActive(areaCollect.Count == 1);
                _imageAdditionNow.gameObject.CustomActive(areaCollect.Count > 1);
            }
            else {
                _canvasNoAdditionLeader.CustomActive(isMyLeader);
                _canvasNoAddition.CustomActive(!isMyLeader);

                _canvasAddition.CustomActive(false);
            }
        }

        private void UpdateApplicationPage() {
            var isLeader = _groupModel.LeaderUid == PlayerDataManager.Instance.UID;
            _goBottomPanel.gameObject.SetActive(isLeader && _groupModel.MembersList.Count< 3 );
            UpdateApplyScrollRect();
        }

        public void UpdateApplyScrollRect() {
            _scrollApplication.SetElementAmount(_groupModel.ApplyList.Count);
            //_canvasNoTipsApply.CustomActive(_groupModel.ApplyList.Count>0);
        }

        public void UpdateAdditionScrollRect() {
            _scrollAddtion.SetElementAmount(_groupModel.CollectAreaDicMapList.Count);
        }


        private void UpdateViewData(UIParam param) {
            if (param is UIParam<ClanPveGroupModel> uiParam) {
                _groupModel = uiParam.Value;
            }
        }

        #endregion view data

        #endregion private methods

        #region uievents

        private void OnApplyItemVisiable(UIScrollElement element) {
            var index = element.m_index;
            var item = element as UIGuildTeamApplicantItem;
            item?.SetData(_groupModel.ApplyList[index], _scrollApplication, OnClickApplyItem);
        }

        private void OnAdditionItemVisiable(UIScrollElement element) {
            var index = element.m_index;
            var item = element as UIGuildTeamAdditionSelectItem;
            var mapId = _groupModel.CollectAreaDicMapList[index];
            var model = _groupModel.CollectAreaDic[mapId];
            item?.SetData(_content, mapId, model, _groupModel.OgnData.BuffPoint, OnReplaceBuffClick);
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickLeave() {
            (_clickEvent as IViewEvent)?.OnBtnLeave();
        }

        private void ClickDisMiss() {
            (_clickEvent as IViewEvent)?.OnBtnDisMiss();
        }

        private void ClickAddAddition() {
            ShowAdditionSelect(true);
        }

        private void ClickCloseAddAddition() {
            ShowAdditionSelect(false);
        }

        private void ClickBtnGo() {
            (_clickEvent as IViewEvent)?.OnBtnGo(_groupModel.OgnData.BuffPoint);
        }

        private void ClickBtnReplace() {
            ShowAdditionSelect(true);
        }

        public void OnSlotEmptyClick() {
            DBug.Log("空槽点击");
        }

        private void OnClickApplyItem(bool accept, ulong uid) {
            (_clickEvent as IViewEvent)?.OnBtnApplyItem(accept, uid);
        }

        public void OnReplaceBuffClick(ClanPveCollectBuffPoint point) {
            (_clickEvent as IViewEvent)?.OnBtnReplace(point);
        }

        #endregion uievents
    }
}