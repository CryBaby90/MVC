using System.Collections.Generic;
using System.Linq;
using Datap;
using Google.Protobuf.Collections;
using HotFix_Project.Table;
using HotFix_Project.UI;

namespace HotFix_Project.Model {
    public class ClanPveGroupModel {
        private ClanPveGroup _data;

        // 活动ID
        public int ActivityId { get; private set; }

        // 小队成员列表，key为位置0，1，2
        private readonly List<ClanPveGroupMember> _membersList = new List<ClanPveGroupMember>(3);

        //地图采集区域
        public Dictionary<int, Dictionary<int, ClanPveAreaModel>> CollectAreaDic { get; private set; } =
            new Dictionary<int, Dictionary<int, ClanPveAreaModel>>(9);

        public List<int> CollectAreaDicMapList { get; private set; }

        //申请人信息
        public List<RoleBriefInfoModel> ApplyList { get; private set; }
        public ClanPveGroup OgnData => _data;
        public List<ClanPveGroupMember> MembersList => _membersList;

        public long LeaderUid { get; private set; }
        public int GroupId { get; private set; }
        
        public long PveBuffSetToday { get; private set; } //当日更换小队增益采集点设置次数

        public bool IsFull => _membersList.Count == 3;

        private List<long> _req_uids = new List<long>();

        public ClanPveGroupModel(int groupId, int activityId, Dictionary<int, ClanPveMapModel> mapDict) {
            _req_uids.Clear();
            GroupId = groupId;
            ActivityId = activityId;
 
            CollectAreaDic.Clear();
            foreach (var map in mapDict.Values) {
                var areaDic = map.GetPveAreaDic();
                if (!CollectAreaDic.ContainsKey(map.MapId)) {
                    CollectAreaDic.Add(map.MapId, new Dictionary<int, ClanPveAreaModel>(3));
                }

                foreach (var area in areaDic.Values)
                    if (area.ClanPveAreaType == EClanPveAreaType.ClanPveAreaTypeCollect) {
                        CollectAreaDic[map.MapId].Add(area.AreaId, area);
                    }
            }

            CollectAreaDicMapList = CollectAreaDic.Keys.ToList();
            CollectAreaDicMapList.Sort();
        }

        public void OnRefresh(ClanPveGroup data) {
            if (data == null) {
                return;
            }

            _req_uids.Clear();
            _data = data;
            UpdateMemeber();

            var isMyLeader = LeaderUid == PlayerDataManager.Instance.UID;
            if (isMyLeader) {
                SetApplyList(data.ApplyList);
            }
            else {
                if (ApplyList == null) {
                    ApplyList = new List<RoleBriefInfoModel>();
                }

                ApplyList.Clear();
            }
            
            this.PveBuffSetToday = 0;
            if (data.Stat != null && data.Stat.ExpireTick > (long)TimeManager.GetInstance().GetServerTimeSeconds()) {
                var operate = data.Stat.Opts;
                if (operate.TryGetValue((int)ClanStatOpt.KClanStatOptPveBuffSet, out var p))
                {
                    this.PveBuffSetToday = p;
                }
            }
        }

        private void UpdateMemeber() {
            _membersList.Clear();
            foreach (var member in _data.Members.Values) {
                _req_uids.Add(member.Uid);
                if (member.Post == ClanPveGroupPost.KClanPveGroupPostOwner) {
                    //队长
                    _membersList.Insert(0, member);
                    LeaderUid = member.Uid;
                }
                else {
                    _membersList.Add(member);
                }
            }
        }

        #region 申请人列表

        /// <summary>
        ///  设置申请人列表
        /// </summary>
        private void SetApplyList(RepeatedField<long> list) {
            if (ApplyList == null) {
                ApplyList = new List<RoleBriefInfoModel>();
            }

            ApplyList.Clear();
            for (var i = 0; i < list.Count; ++i) {
                var roleBriefInfoModel = new RoleBriefInfoModel((ulong)list[i]);
                ApplyList.Add(roleBriefInfoModel);

                if (!_req_uids.Contains(list[i])) {
                    _req_uids.Add(list[i]);
                }
            }
        }

        /// <summary>
        ///  是否已经在申请人列表
        /// </summary>
        public bool IsInApplyList(long uid) {
            return _data.ApplyList.Contains(uid);
        }

        public void UpdateSocialBatchInfoReq() {
            if (_req_uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(_req_uids,
                    (int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        #endregion

        public bool HasSetBuffInfo() {
            var hasBuffInfo = false;
            var buffPoint = OgnData.BuffPoint;
            ClanPveAreaModel areaModel = null;
            if (buffPoint != null) {
                var mapDic = GuildDataManager.Instance.MyGuild.ClanPveModel.GetPveMapDic();
                if (mapDic != null) {
                    if (mapDic.TryGetValue(buffPoint.MapId, out var mapModel)) {
                        var dic = mapModel.GetPveAreaDic();
                        if (dic.TryGetValue(buffPoint.AreaId, out areaModel)) {
                            if (areaModel.ClanPveAreaType == EClanPveAreaType.ClanPveAreaTypeCollect) {
                                hasBuffInfo = true;
                            }
                        }
                    }
                }
            }

            return hasBuffInfo;
        }
    }

    public class ClanPveGroupBuffAddModel {
        private readonly ClanPve_BattleBuff _battleBuffTable;
        public int Id { get; private set; } // BattleBuff 配表ID
        public bool IsInEffect { get; private set; } //是否生效
        public int BuffID => _battleBuffTable?.BuffID ?? 1;
        public string Desc => _battleBuffTable?.Desc ?? "";

        public EClanPveBattleBuffCondition ConditionType =>
            _battleBuffTable?.ConditionType ?? EClanPveBattleBuffCondition.ClanPveBattleBuffConditionNone; //判断类型

        public HotFix_Project.Table.ERelicCategory Sect =>
            _battleBuffTable?.Sect ?? HotFix_Project.Table.ERelicCategory.RelicCategoryNone; //战技枚举

        public EElementType Element => _battleBuffTable?.Element ?? EElementType.ElementTypeNone; //元素枚举
        public int RequireNum => _battleBuffTable?.RequireNum ?? 0;

        public ClanPveGroupBuffAddModel(int id, ClanPve_BattleBuff config) {
            Id = id;
            _battleBuffTable = config;
        }

        public void SetIsInEffect(bool isInEffect) {
            IsInEffect = isInEffect;
        }
    }

    public class ClanPveGroupBuffAddTypeModel {
        private readonly ClanPve_BattleBuff _battleBuffTable;
        public int Id { get; private set; } // BattleBuff 配表ID
        public EClanPveBattleBuffCondition ConditionType { get; private set; } //判断类型
        public bool IsInEffect { get; private set; } //是否生效
        public string Desc => _battleBuffTable?.Desc ?? "";

        public ClanPveGroupBuffAddTypeModel(int id, ClanPve_BattleBuff config) {
            Id = id;
            _battleBuffTable = config;
        }

        public void SetIsInEffect(bool isInEffect) {
            IsInEffect = isInEffect;
        }
    }
}