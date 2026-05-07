
using HotFix_Project.UI.View;
using HotFix_Project.Model;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.ILRunTime_Project.Widgets;
using Datap;
using I2.Loc;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using UnityEngine.UI;
using HotFix_Project.Utility;
using Sirenix.OdinInspector;

namespace HotFix_Project.UI.View
{
	public partial class UIGuildTeamRoomAddView : UIPopWindow
	{
		public interface IViewEvent: IViewEventBase 
		{
			
		}

		enum ScrollItemType {
			Content,
			Line
		}
		
		#region bindings
		// 在下面定义序列化字段（使用一键生成绑定工具替换，这个不用填了）
		[SerializeField] [VarArray(2)] private List<string> _itemPrefabPaths;
		#endregion bindings

		#region fields
		// 在下面定义字段
		private RoomModel _room;
		private ClanPveGroupModel _groupModel;
		private readonly List<UIGuildTeamSlotItem> _monoMemberList = new List<UIGuildTeamSlotItem>(3);
		private List<(ScrollItemType, int)> _scrollContentInfo = new List<(ScrollItemType, int)>();
		
		protected UIScrollVarietyRect _uIScrollVarietyRect = new UIScrollVarietyRect();
		#endregion fields

		#region properties
		// 在下面定义属性
		#endregion properties

		#region overrides
		protected override void OnOpen(UIParam param) 
		{ 
			base.OnOpen(param); 
			UpdateViewData(param);
		}

        protected override void OnInit()
        {
            base.OnInit();

			if (!_isInit)
			{
				_monoMemberList.Clear();
				_monoMemberList.Add(_scriptTeamSlotItem0);
				_monoMemberList.Add(_scriptTeamSlotItem1);
				_monoMemberList.Add(_scriptTeamSlotItem2);
				
				_btnExit?.Setup(ClickCloseBtn);
				
				_uIScrollVarietyRect.SetBindScript(_scrollEle.UIBindScript);
				_uIScrollVarietyRect.onItemVisiable = OnEleItemVisiable;
				_uIScrollVarietyRect.InitialLizeWithExternalElement(_itemPrefabPaths, _controller);
			}
			
			UpdateView();
		}

        protected override void OnClose()
        {
			base.OnClose();
		}

		protected override void OnUpdate(int delta)
		{
			base.OnUpdate(delta);
		}

		#endregion overrides

		#region public methods

		public void Refresh(UIParam param)
		{
			UpdateViewData(param);
			UpdateView();
		}

		#endregion public methods

		#region private methods

        #region view data

        private void UpdateViewData(UIParam param)
        {
	        if (param is UIParam<RoomModel,ClanPveGroupModel> uiParam) {
		        _room = uiParam.Value1;
		        _groupModel = uiParam.Value2;
	        }
		}

        #endregion view data

        private void UpdateView() {
	        UpdateMemberView();
	        
	        var sizeListVec = new List<Vector2>();
	        var sortList = new List<int>();
	        _scrollContentInfo.Clear();
	        var lastConditionType = EClanPveBattleBuffCondition.ClanPveBattleBuffConditionNone;
	        for (int i = 0; i < _room.ShowBuffAddList.Count; i++) {
		        var buff = _room.ShowBuffAddList[i];
		        _textDescDefault.SetText(LocalizationManager.GetTranslation(buff.Desc));
		        
		        if (lastConditionType != EClanPveBattleBuffCondition.ClanPveBattleBuffConditionNone && lastConditionType != buff.ConditionType) {
			        sizeListVec.Add(_scrollEle.GetDefaultSize());
			        _scrollContentInfo.Add((ScrollItemType.Line, 1));
			        sortList.Add(1);
		        }
		        
		        var txtInfoPreferredHeight = _textDescDefault.preferredHeight;
		        sizeListVec.Add(new Vector2(_scrollEle.GetDefaultSize().x, txtInfoPreferredHeight));
		        sortList.Add(0);
		        _scrollContentInfo.Add((ScrollItemType.Content, i));

		        lastConditionType = buff.ConditionType;
	        }
	        _uIScrollVarietyRect.SetElementAmount(sizeListVec, sortList);
        }
        
        public void UpdateMemberView() {
	        //显示成员
	        if (_groupModel == null || _groupModel.MembersList == null) {
		        _goTeamSlots.gameObject.CustomActive(false);
		        return;
	        }

	        var members = _groupModel.MembersList;
	        _canvasNoAddition.CustomActive(members.Count<=0);
	        _goTeamSlots.gameObject.CustomActive(members.Count>0);
	        for (var i = 0; i < _monoMemberList.Count; i++) {
		        var slot = _monoMemberList[i];
		        if (i < members.Count) {
			        var guildMemberModel = GuildDataManager.Instance.MyGuild.GetMember((ulong)members[i].Uid);
			        if (guildMemberModel != null) {
				        var isLeader = members[i].Post == ClanPveGroupPost.KClanPveGroupPostOwner;
				        var isInRoom = _room.GetPlayer((ulong)members[i].Uid) != null;
				        if (i == 0) {
					        slot.SetupOccupied(guildMemberModel, false,isInRoom,bubblePivot:FriendBubbleView.FriendBubblePivot.Left);
				        }
				        else {
					        slot.SetupOccupied(guildMemberModel, false,isInRoom,bubblePivot:FriendBubbleView.FriendBubblePivot.Right);
				        }
			        }
		        }
		        else {
			        slot.SetupEmpty(null);
			        slot.SetEmptyButtonEnabled(false);
		        }
	        }
        }

        private void OnEleItemVisiable(UIScrollElement item) {
	        int itemIndex = item.m_index;
	        if (_scrollContentInfo != null &&  item.m_index >= 0 && item.m_index < _scrollContentInfo.Count) {
		        var content = _scrollContentInfo[item.m_index];
		        var buffModel = _room.ShowBuffAddList[content.Item2];
		        if (content.Item1 == ScrollItemType.Content) {
			        (item as UIGuildTeamBuffAttrItem)?.SetItem(LocalizationManager.GetTranslation(buffModel.Desc),buffModel.IsInEffect);
		        }
		        else {
			        //空白线
		        }
	        }
        }
        
		#endregion private methods

		#region uievents
		private void ClickCloseBtn() {
			_clickEvent?.OnCloseHandler();
		}
		#endregion uievents
	}
}
