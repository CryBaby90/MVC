using System;
using System.Collections.Generic;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using HotFix_Project.Utility;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTeamItem : UIScrollElement {
        private readonly List<UIGuildTeamSlotItem> _monoMemberList = new List<UIGuildTeamSlotItem>(3);

        public ClanPveGroupModel Data;

        public void SetData(ClanPveGroupModel model) {
            Data = model;

            _monoMemberList.Clear();
            _monoMemberList.Add(_scriptTeamSlotItem0);
            _monoMemberList.Add(_scriptTeamSlotItem1);
            _monoMemberList.Add(_scriptTeamSlotItem2);
        }

        public void SetupView() {
            SetTeamMembers();
        }

        public void SetTeamMembers() {
            if (Data == null || Data.MembersList == null) {
                return;
            }

            var haveApply = Data.IsInApplyList(PlayerDataManager.Instance.UID);
            var isFull = Data.IsFull;
            var members = Data.MembersList;
            for (var i = 0; i < _monoMemberList.Count; i++) {
                var slot = _monoMemberList[i];
                if (i < members.Count) {
                    var guildMemberModel = GuildDataManager.Instance.MyGuild.GetMember((ulong)members[i].Uid);
                    if (guildMemberModel != null) {
                        var isLeader = members[i].Post == ClanPveGroupPost.KClanPveGroupPostOwner;
                        if (i <= 1 ) {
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

            _btnJoin.gameObject.CustomActive(!isFull && !haveApply);
            _textFull.gameObject.CustomActive(isFull);
            _textHaveApply.gameObject.CustomActive(!isFull && haveApply);
        }

        public void OnSlotEmptyClick() {
            DBug.Log("空槽点击");
        }


        public void SetJoinCallback(Action<ClanPveGroupModel> joinCallback) {
            _btnJoin.Setup(() => { joinCallback(Data); });
        }
    }
}