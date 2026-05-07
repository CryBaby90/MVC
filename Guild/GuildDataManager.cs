using Csp;
using Datap;
using HotFix_Project.Table;
using HotFix_Project.UI;
using I2.Loc;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using System.Linq;
using Google.Protobuf;

namespace HotFix_Project.Model {
    public struct GuildHeadModel {
        public int ID;
        public int LevelRequire;
        public string Icon;
        public string LockDesc;
        public bool Unlock;
    }

    public class GuildRankModel : GuildBriefInfoModel, IRankModel {
        public string Score { get; private set; }

        public string Rank { get; private set; }

        public ERankType RankType { get; private set; }

        public PropModel Equip { get; private set; }
        public RankDataItem RankDataItem { get; private set; } = null;

        public GuildRankModel(ulong uid) : base(uid) {
            ClearData();
        }

        public void ClearData() {
            this.RankType = ERankType.RankTypeNone;
            this.RankDataItem = null;
            this.Score = String.Empty;
            this.Equip = null;
        }

        public void SetRankDataItem(ERankType rankType, RankDataItem rankDataItem) {
            this.RankType = rankType;
            this.Rank = rankDataItem.Ranking.ToString();
            this.RankDataItem = rankDataItem;
            var dmgBit = Math.Pow(10, (int)ClanBossMisc.KClanBossMiscRankBitDmg);
            var bossBit = Math.Pow(10, (int)ClanBossMisc.KClanBossMiscRankBitBoss);
            var layerAndKill = rankDataItem.Score / dmgBit;
            var kill = layerAndKill % bossBit;
            var layer = (layerAndKill - kill) / bossBit;
            this.Score = ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("ClanBossProgress"), Math.Floor(layer));
        }

        public void SetPveRankDataItem(ERankType rankType, RankDataItem rankDataItem) {
            this.RankType = rankType;
            this.Rank = rankDataItem.Ranking.ToString();
            this.RankDataItem = rankDataItem;
            this.Score = ClanPveHistoryModel.GetScore(rankDataItem.Score);
        }
    }

    public class GuildBossModel {
        public ulong GuildId { get; private set; }
        public int ID { get; private set; }
        public int Index { get; private set; }
        public string IndexName { get; private set; }
        public string Name { get; private set; }
        public int Layer { get; private set; }
        public string Icon { get; private set; }
        public long MaxHP { get; private set; }
        public long CurHP { get; private set; }
        public RoleBriefInfoModel Killer { get; private set; }

        List<ClanBoss_Buff> _buffConfigs = new List<ClanBoss_Buff>();

        public GuildBossModel(ulong guildId, string indexName, int layer, int index, bool isMaxHp, ClanBossCfg bossCfg) {
            SetData(guildId, indexName, layer, index, isMaxHp, bossCfg);
        }

        public void SetData(ulong guildId, string indexName, int layer, int index, bool isMaxHp, ClanBossCfg bossCfg) {
            this.GuildId = guildId;
            this.ID = bossCfg.BossId;
            this.Layer = layer;
            this.Index = index;
            this.IndexName = indexName;
            var bossPoolConfig = TableManager.GetInstance().GetTableItem<ClanBoss_BossPool>(ID);
            if (bossPoolConfig != null) {
                if (!isMaxHp) {
                    this.MaxHP = bossPoolConfig.BossHp;
                    var bossLayerConfig = TableManager.GetInstance().GetTableItem<ClanBoss_BossLayer>(layer);
                    if (bossLayerConfig != null) {
                        this.MaxHP *= bossLayerConfig.HP;
                    }
                    this.CurHP = this.MaxHP - bossCfg.DmgAccum;
                    if (CurHP <= 0) {
                        CurHP = 0;
                    }
                }
                else {
                    this.MaxHP = -1;
                }

                this.Name = LocalizationManager.GetTranslation(bossPoolConfig.Name);
                this.Icon = bossPoolConfig.Icon;
            }

            if (bossCfg.Killed) {
                Killer = new RoleBriefInfoModel((ulong)bossCfg.FinalKill.Uid);
            }
            else {
                Killer = null;
            }

            _buffConfigs.Clear();
            foreach (var buff in bossCfg.Buff) {
                var config = TableManager.GetInstance().GetTableItem<ClanBoss_Buff>(buff);
                if (config != null) {
                    _buffConfigs.Add(config);
                }
            }
        }

        public IReadOnlyList<ClanBoss_Buff> GetBuffConfigList() {
            if (_buffConfigs != null) {
                return _buffConfigs;
            }
            return null;
        }

        public IReadOnlyList<IPropModel> GetKillRewards() {
            List<IPropModel> killRewards = new List<IPropModel>();
            var bossLayerConfig = TableManager.GetInstance().GetTableItem<ClanBoss_BossLayer>(Layer);
            if (bossLayerConfig != null) {
                foreach (var award in bossLayerConfig.KillAwards) {
                    PropModel pm = new PropModel(award[0], award[1]);
                    killRewards.Add(pm);
                }
            }
            return killRewards;
        }

        public void PullRoleBriefInfo(List<long> uids) {
            if (this.Killer != null) {
                uids.Add((long)this.Killer.Uid);
            }
        }

        public void SetRoleInfo() {
            if (this.Killer != null) {
                RoleBriefInfoDataManager.Instance.UpdateBriefInfo(this.Killer);
            }
        }
    }

    #region GuildModel
    public class GuildModel {
        public ulong GuildId { get; private set; }
        public string Name { get; private set; }
        string _annouce; //公告（公会内）
        public string Annouce {
            get {
                if (!string.IsNullOrEmpty(this._annouce)) {
                    return this._annouce;
                }
                else {
                    return LocalizationManager.GetTranslation("NoAnnouncement");
                }
            }
        }
        string _introduce;
        public string Introduce {
            get {
                if (!string.IsNullOrEmpty(this._introduce)) {
                    return this._introduce;
                }
                else {
                    return LocalizationManager.GetTranslation("NoMessageFromLeader");
                }
            }
        }

        public int _headID;
        public int HeadID {
            get { return this._headID; }
            set {
                if (this._headID == value) return;
                this._headID = value;
                var table = TableManager.GetInstance().GetTableItem<Clan_Head>(HeadID);
                if (table != null) {
                    this.HeadIcon = table.Icon;
                }
            }
        }
        public string HeadIcon { get; private set; }
        public int MaxMember {
            get {
                var maxMember = 0;
                var lvlTable = TableManager.GetInstance().GetTableItem<Clan_Level>(this.Level);
                if (lvlTable != null) {
                    maxMember = lvlTable.Capacity;
                }
                return maxMember;
            }
        }
        public int Level {
            get {
                int level = 0;
                if (this._attrDic != null) {
                    this._attrDic.TryGetValue(ClanAttrType.KClanAttrTypeLevel, out level);
                }
                return level;
            }
        }
        public int Exp {
            get {
                int exp = 0;
                if (this._attrDic != null) {
                    this._attrDic.TryGetValue(ClanAttrType.KClanAttrTypeExp, out exp);
                }
                return exp;
            }
        }
        public int MaxExp {
            get {
                var maxExp = 0;
                var lvlTable = TableManager.GetInstance().GetTableItem<Clan_Level>(this.Level + 1);
                if (lvlTable != null) {
                    maxExp = lvlTable.Exp;
                }
                else {
                    lvlTable = TableManager.GetInstance().GetTableItem<Clan_Level>(this.Level);
                    if (lvlTable != null) {
                        maxExp = lvlTable.Exp;
                    }
                }
                return maxExp;
            }
        }
        public int RequireLevel { get; private set; }
        public string AuditName { get; private set; } // 入会条件文本
        public ulong RecallTick { get; private set; } // 罢免时间
        Dictionary<ClanAttrType, int> _attrDic;// 属性统计
        List<Item> _itemList; // 公会道具
        public List<RoleBriefInfoModel> ApplyList { get; private set; }//申请人信息
        public List<GuildMemberModel> Members { get; private set; } //公会成员
        public List<FriendModel> MemberFriendModels { get; private set; } //公会成员(用于邀请界面展示)
        public List<GuildRecordModel> GuildRecords { get; private set; } //公会记录
        //总活跃
        public long TotalLiveness { get; private set; }
        public int PeriodLiveness { get; private set; } // 七日活跃度
        public ulong CreateAt { get; private set; } //创建时间

        private ClanAuditType _auditType;
        public ClanAuditType AuditType {
            get {
                return _auditType;
            }
            private set {
                if (_auditType != value) {
                    _auditType = value;

                    switch (_auditType) {
                        case ClanAuditType.KClanAuditTypeAll: {
                                AuditName = LocalizationManager.GetTranslation("AllowJoin");
                            }
                            break;
                        case ClanAuditType.KClanAuditTypeVerify: {
                                AuditName = LocalizationManager.GetTranslation("JoinAfterVerification");
                            }
                            break;
                        case ClanAuditType.KClanAuditTypeNotAllowed: {
                                AuditName = LocalizationManager.GetTranslation("RejectJoin");
                            }
                            break;
                    }
                }
            }
        }

        public long Power { get; private set; }

        public GuildMemberModel MyModel { get; private set; } //我的公会信息

        #region BOSS
        public int BossPoolCfgId { get; private set; }
        public int BossConfigId { get; private set; }
        public int BossMaxLayer { get; private set; }
        public int BossLayer { get; private set; } = 1;
        public int BossSeason { get; private set; }
        public ulong BossCloseTime { get; private set; }
        public List<GuildBossRecordModel> GuildBossRecords { get; private set; } = new List<GuildBossRecordModel>(); //公会讨伐日志
        Dictionary<int, List<GuildBossModel>> _guildBossDic = new Dictionary<int, List<GuildBossModel>>(); //公会Bosss
        GuildRankModel _selfGuildRankModel = null; //公会排名
        #endregion

        public ClanPveModel ClanPveModel { get; private set; } //公会战

        private Dictionary<int, PropModel> _items { get; set; } //公会道具

        public Dictionary<int, Dictionary<ulong, GuildMemberModel>> MemberGroups { get; private set; } //公会成员根据小队分，用于更新小队数据

        public int PveInspireTimes { get; private set; } = 0; //鼓舞次数
        public ulong PveInspireOffTime { get; private set; } //鼓舞结束时间
        public int DailyAssembleCount { get; private set; } //当日公会Boss召集集结次数

        public GuildModel() { }

        public void SetData(ClanData data, bool isMyGuildInfo = false) {
            try {
                this.GuildId = (ulong)data.Uid;
                this.Name = data.Base.Name;
                this._annouce = data.Base.Announce;
                this._introduce = data.Base.Introduce;
                this.HeadID = data.Dress.Head;
                this.RecallTick = (ulong)data.Misc.RecallTick;

                if (_attrDic == null) {
                    _attrDic = new Dictionary<ClanAttrType, int>();
                }
                _attrDic.Clear();
                for (int i = 1; i < (int)ClanAttrType.KClanAttrTypeMax; ++i) {
                    if (!data.Attrs.ContainsKey(i)) {
                        continue;
                    }
                    if (_attrDic.TryGetValue((ClanAttrType)i, out int value)) {
                        _attrDic[(ClanAttrType)i] = data.Attrs[i];
                    }
                    else {
                        _attrDic.Add((ClanAttrType)i, data.Attrs[i]);
                    }
                }

                if (data.Items != null) {
                    if (_itemList == null) {
                        _itemList = new List<Item>(data.Items.Count);
                    }

                    _itemList.Clear();
                    foreach (var item in data.Items) {
                        UpdateTotalLiveness(item);
                        _itemList.Add(item);
                    }
                }

                SetApplyList(data.Applys);
                SetMemberList(data.Members);
                SetRecord(data.Records);
                UpdateStatDaily(data.Statistics);

                this.CreateAt = (ulong)data.CreateAt;
                this.RequireLevel = data.Config.RequireLevel;
                this.AuditType = data.Config.AuditType;

                if (isMyGuildInfo) {
                    //公会战
                    UpdateClanPveData(data.PveData.ActivityId, data.PveData);

                    //公会道具
                    UpdateItem(data.Items);

                    //公会Boss 放到最后
                    if ((AppManager.EnableSystemUnlock)) {
                        var tableInfo = HotFix_Project.Utility.GameUtility.GetSystem_SysUnlock(ESysType.SysClanBoss);
                        if (tableInfo != null) {
                            var commonConditions = ConditionDataManager.ParseCondition(tableInfo.Condition);
                            if (!ConditionDataManager.CheckCondition(commonConditions, out string tip)) {
                                return;
                            }
                        }
                    }
                    var count = PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanMisc, (int)StatModuleClanMisc.KStatModuleClanMiscEnter);
                    if (count > 0) {
                        return;
                    }
                    GuildDataManager.Instance.SendClanBossConfigReq((long)this.GuildId);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【GuildModel】 : " + ex.Message);
            }
        }

        private void UpdateTotalLiveness(Item item) {
            if (item.Id == 9030002) { //公会贡献
                TotalLiveness = item.Num;
            }
        }

        public void UpdateConfig(CSClanConfig clanConfig) {
            this._introduce = clanConfig.Introduce;
            this.HeadID = clanConfig.HeadId;
            this.RequireLevel = clanConfig.Config.RequireLevel;
            this.AuditType = clanConfig.Config.AuditType;
        }

        public void UpdateGuildName(string name) {
            this.Name = name;
        }

        public void UpdateGuildAnnounce(string announce) {
            this._annouce = announce;
        }

        public void UpdateAttrDic(MapField<int, int> attrs) {
            foreach (var kv in attrs) {
                if (this._attrDic.ContainsKey((ClanAttrType)kv.Key)) {
                    this._attrDic[(ClanAttrType)kv.Key] = kv.Value;
                }
                else {
                    this._attrDic.Add((ClanAttrType)kv.Key, kv.Value);
                }
            }
        }

        private void UpdatePeriodLiveness(RepeatedField<ClanStatDaily> statistics) {
            this.PeriodLiveness = 0;
            for (int i = 0; i < statistics.Count; ++i) {
                this.PeriodLiveness += statistics[i].Liveness;
            }
        }

        public void UpdateStatDaily(RepeatedField<ClanStatDaily> statistics) {
            UpdatePeriodLiveness(statistics);
            UpdatePveInspireTimes(statistics);
            UpdateBossCall(statistics);
        }


        #region 申请人列表
        /// <summary>
        /// 重制并刷新申请人列表
        /// </summary>
        public void ResetApplyList(RepeatedField<long> list) {
            List<long> uids = new List<long>(); //拉取简要信息
            uids.Capacity = list.Count;
            SetApplyList(list);
            for (int i = 0; i < ApplyList.Count; i++) {
                if (!uids.Contains((long)ApplyList[i].Uid)) {
                    uids.Add((long)ApplyList[i].Uid);
                }
            }
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        /// <summary>
        ///  设置申请人列表
        /// </summary>
        private void SetApplyList(RepeatedField<long> list) {
            if (this.ApplyList == null) {
                this.ApplyList = new List<RoleBriefInfoModel>();
            }
            this.ApplyList.Clear();
            for (int i = 0; i < list.Count; ++i) {
                RoleBriefInfoModel roleBriefInfoModel = new RoleBriefInfoModel((ulong)list[i]);
                this.ApplyList.Add(roleBriefInfoModel);
            }
        }

        public void RemoveApplicant(ulong uid) {
            for (int i = 0; i < ApplyList.Count; ++i) {
                if (ApplyList[i].Uid == uid) {
                    ApplyList.RemoveAt(i);
                    break;
                }
            }
        }
        #endregion

        #region 成员列表
        /// <summary>
        /// 重制并刷新成员列表
        /// </summary>
        public void ResetMemberList(RepeatedField<ClanMember> list) {
            List<long> uids = new List<long>(); //拉取简要信息
            uids.Capacity = list.Count;
            SetMemberList(list, uids);
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        /// <summary>
        /// 更新公会信息
        /// </summary>
        public void UpdateMemberList(RepeatedField<ClanMember> list) {
            List<long> uids = new List<long>(); //拉取简要信息
            uids.Capacity = list.Count;
            for (int i = 0; i < list.Count; ++i) {
                UpdateOneMember(list[i], uids);
            }
            this.Members.Sort(SortMemberList);
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }

            UpdateMemberFriendList();
            UpdateMemberGroupsDict();
        }

        private void UpdateOneMember(ClanMember member, List<long> uids) {
            GuildMemberModel memberModel = GetMember((ulong)member.Uid);
            if (memberModel == null) {
                memberModel = new GuildMemberModel((ulong)member.Uid);
                this.Members.Add(memberModel);
            }
            memberModel.SetClanMemberData(member, this.GuildId);
            if (!uids.Contains(member.Uid)) {
                uids.Add(member.Uid);
            }

            AddToMemberGroupDict(memberModel);
        }

        /// <summary>
        /// 更新某个成员信息
        /// </summary>
        public void UpdateOneMember(ClanMember member) {
            List<long> uids = new List<long>(); //拉取简要信息
            uids.Capacity = 1;
            UpdateOneMember(member, uids);
            this.Members.Sort(SortMemberList);
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }

            UpdateMemberFriendList();
        }

        public GuildMemberModel GetMember(ulong uid) {
            GuildMemberModel memberModel = null;
            for (int i = 0; i < this.Members.Count; ++i) {
                if (this.Members[i].Uid == uid) {
                    memberModel = this.Members[i];
                    break;
                }
            }
            return memberModel;
        }

        /// <summary>
        /// 设置成员列表
        /// </summary>
        private void SetMemberList(RepeatedField<ClanMember> list, List<long> uids = null) {
            if (this.Members == null) {
                this.Members = new List<GuildMemberModel>();
            }
            this.Members.Clear();
            this.Power = 0;
            for (int i = 0; i < list.Count; ++i) {
                GuildMemberModel memberModel = new GuildMemberModel((ulong)list[i].Uid);
                memberModel.SetClanMemberData(list[i], this.GuildId);
                this.Members.Add(memberModel);
                if (memberModel.Uid == (ulong)PlayerDataManager.Instance.UID) {
                    MyModel = memberModel;
                }
                Power += memberModel.Power;
            }
            this.Members.Sort(SortMemberList);
            AddToMemberRoleBriefInfoList(uids);
            UpdateMemberFriendList();
            UpdateMemberGroupsDict();
        }

        private void AddToMemberRoleBriefInfoList(List<long> uids) {
            for (int i = 0; i < Members.Count; ++i) {
                if (uids != null && !uids.Contains((long)Members[i].Uid)) {
                    uids.Add((long)Members[i].Uid);
                }
            }
        }

        public void PullGuildMemberRoleBriefInfo() {
            List<long> uids = new List<long>(Members.Count);
            AddToMemberRoleBriefInfoList(uids);
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        private int SortMemberList(GuildMemberModel a, GuildMemberModel b) {
            if ((int)a.ClanPost == (int)b.ClanPost) {
                if (a.PeriodLiveness == b.PeriodLiveness)
                    return 0;
                return a.PeriodLiveness < b.PeriodLiveness ? 1 : -1;
            }
            return (int)a.ClanPost < (int)b.ClanPost ? -1 : 1;
        }

        public void RemoveMember(ulong uid) {
            for (int i = 0; i < this.Members.Count; ++i) {
                if (this.Members[i].Uid == uid) {
                    this.Members.RemoveAt(i);
                    UpdateMemberFriendList();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
                    break;
                }
            }
        }


        private int SortMemberFriendList(FriendModel a, FriendModel b) {
            if (a.IsGuildPveGroup() && !b.IsGuildPveGroup()) {//是否是小队成员
                return -1;
            }
            else if (!a.IsGuildPveGroup() && b.IsGuildPveGroup()) {
                return 1;
            }
            else {
                if (a.AfkTime == 0 && b.AfkTime != 0) //是否在线
                    return -1;
                else if (a.AfkTime != 0 && b.AfkTime == 0)
                    return 1;
                else {
                    if (a.AfkTime < b.AfkTime) //离线时间
                        return 1;
                    else if (a.AfkTime > b.AfkTime)
                        return -1;
                    else {
                        if (a.Level < b.Level) //等级
                            return 1;
                        else if (a.Level > b.Level)
                            return -1;
                        else
                            return a.Uid < b.Uid ? 1 : -1; //UID
                    }
                }
            }

            return 0;
        }

        public void PullRoleBriefInfoForMemberFriendList() {
            List<long> uid = new List<long>();
            uid.Capacity = MemberFriendModels.Count;
            for (int i = 0; i < MemberFriendModels.Count; ++i) {
                if (!uid.Contains((long)MemberFriendModels[i].Uid)) {
                    uid.Add((long)MemberFriendModels[i].Uid);
                }
            }
            if (uid.Count > 0)
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uid, (int)EUIEventID.RefreshGuildMemberInfo);
        }
        public void UpdateMemberFriendList() {
            if (MemberFriendModels == null) {
                MemberFriendModels = new List<FriendModel>();
            }
            MemberFriendModels.Clear();
            foreach (var member in Members) {
                AddToMemberFriendList(member.Uid);
            }

            MemberFriendModels.Sort(SortMemberFriendList);
        }

        public void AddToMemberFriendList(ulong uid) {
            try {
                if (uid == (ulong)PlayerDataManager.Instance.UID) {
                    //剔除自己
                    return;
                }
                if (MemberFriendModels == null) {
                    MemberFriendModels = new List<FriendModel>();
                    var friendModel = new FriendModel(uid);
                    MemberFriendModels.Add(friendModel);
                    return;
                }
                bool exist = false;
                for (int i = 0; i < MemberFriendModels.Count; ++i) {
                    if (uid == MemberFriendModels[i].Uid) {
                        exist = true;
                        break;
                    }
                }
                if (!exist) {
                    FriendModel friendModel = null;
                    if (MemberFriendModels.Count >= 100) {
                        friendModel = MemberFriendModels[0];
                        MemberFriendModels.RemoveAt(0);
                    }
                    else {
                        friendModel = new FriendModel(uid);
                    }
                    MemberFriendModels.Add(friendModel);
                }
            }
            catch (Exception e) {
                DBug.LogError("【GuildDataManager】 AddToMemberFriendList err!" + e.Message);
            }
        }

        private void UpdateMemberGroupsDict() {
            if (MemberGroups == null) {
                MemberGroups = new Dictionary<int, Dictionary<ulong, GuildMemberModel>>(Members.Count);
            }
            MemberGroups.Clear();
            foreach (var member in Members) {
                AddToMemberGroupDict(member);
            }
        }

        private void AddToMemberGroupDict(GuildMemberModel member) {
            try {
                if (MemberGroups == null) {
                    MemberGroups = new Dictionary<int, Dictionary<ulong, GuildMemberModel>>(Members.Count);
                }

                var groupId = member?.Pve?.GroupId ?? 0;
                if (groupId == 0) {
                    return;
                }
                if (!MemberGroups.ContainsKey(groupId)) {
                    MemberGroups.Add(groupId, new Dictionary<ulong, GuildMemberModel>(3));
                }

                if (MemberGroups[groupId].ContainsKey(member.Uid)) {
                    MemberGroups[groupId][member.Uid] = member;
                }
                else {
                    MemberGroups[groupId].Add(member.Uid, member);
                }
            }
            catch (Exception e) {
                DBug.LogError("【GuildDataManager】 UpdateMemberGroupsDict err!" + e.Message);
            }
        }

        public void UpdateMemberGroupId(ulong uid, int groupId) {
            GuildMemberModel memberModel = GetMember(uid);
            if (memberModel != null && memberModel.Pve != null) {
                memberModel.SetGroudId(groupId);
                AddToMemberGroupDict(memberModel);
            }
        }

        public void UpdateMemberGroupId(int groupId, ClanPveGroup group) {
            try {
                if (MemberGroups == null) {
                    MemberGroups = new Dictionary<int, Dictionary<ulong, GuildMemberModel>>(Members.Count);
                }

                if (groupId == 0) {
                    return;
                }
                if (!MemberGroups.ContainsKey(groupId)) {
                    MemberGroups.Add(groupId, new Dictionary<ulong, GuildMemberModel>(3));
                }
                else {
                    foreach (var member in MemberGroups[groupId].Values) {
                        member.SetGroudId(0);
                    }
                }

                if (group != null) {
                    //解散小队的话 就不用再往里面加了
                    foreach (var member in group.Members) {
                        UpdateMemberGroupId((ulong)member.Key, groupId);
                    }
                }
            }
            catch (Exception e) {
                DBug.LogError("【GuildDataManager】 UpdateMemberGroupId err!" + e.Message);
            }
        }

        #endregion

        #region 公会记录
        /// <summary>
        /// 设置公会记录
        /// </summary>
        private void SetRecord(RepeatedField<ClanRecord> list) {
            if (GuildRecords == null)
                GuildRecords = new List<GuildRecordModel>();
            GuildRecords.Clear();
            for (int i = 0; i < list.Count; ++i) {
                GuildRecordModel recordModel = new GuildRecordModel(list[i]);
                recordModel.UpdateRoleInfo();
                GuildRecords.Add(recordModel);
            }
            GuildRecords.Sort(SortRecord);
        }

        private int SortRecord(GuildRecordModel a, GuildRecordModel b) {
            if (a.ClanRecord.Time == b.ClanRecord.Time) return 0;

            return a.ClanRecord.Time < b.ClanRecord.Time ? 1 : -1;
        }

        /// <summary>
        /// 重制并刷新公会记录
        /// </summary>
        public void ResetRecord(RepeatedField<ClanRecord> list) {
            List<long> uids = new List<long>();
            if (GuildRecords == null)
                GuildRecords = new List<GuildRecordModel>();
            GuildRecords.Clear();
            for (int i = 0; i < list.Count; ++i) {
                GuildRecordModel recordModel = new GuildRecordModel(list[i]);
                recordModel.UpdateRoleInfo(uids);
                GuildRecords.Add(recordModel);
            }
            GuildRecords.Sort(SortRecord);
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        /// <summary>
        /// 增加公会记录
        /// </summary>
        public void AddRecordRange(RepeatedField<ClanRecord> clanRecords) {
            List<long> uids = new List<long>(); //拉取简要信息
            if (GuildRecords == null)
                GuildRecords = new List<GuildRecordModel>();
            for (int i = 0; i < clanRecords.Count; ++i) {
                var clanRecord = clanRecords[i];
                GuildRecordModel recordModel = new GuildRecordModel(clanRecord);
                recordModel.UpdateRoleInfo(uids);
                GuildRecords.Add(recordModel);
            }
            GuildRecords.Sort(SortRecord);
            if (GuildRecords.Count >= (int)ClanMisc.KClanMiscMaxRecord) {
                GuildRecords.RemoveAt(0);
            }
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        public void PullRecordRoleBriefInfo() {
            List<long> uids = new List<long>(); //拉取简要信息
            for (int i = 0; i < GuildRecords.Count; ++i) {
                GuildRecords[i].PullRoleBriefInfo(uids);
            }
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
        }
        #endregion

        #region 公会Boss
        public void UpdateBossList(ClanBossBattleCfg clanBoss) {
            BossSeason = clanBoss.SeasonId;
            BossConfigId = clanBoss.CfgId;
            BossPoolCfgId = clanBoss.BossPoolCfgId;
            var bossTable = TableManager.GetInstance().GetTableItem<ClanBoss_BossCfg>(clanBoss.CfgId);
            if (bossTable != null) {
                if (bossTable.Layers != null && bossTable.Layers.Count > 0) {
                    BossMaxLayer = bossTable.Layers[bossTable.Layers.Count - 1];
                }
            }
            BossCloseTime = (ulong)clanBoss.CloseAt;
            var passedLayer = 0;
            foreach (var kv in clanBoss.LayerList) {
                var layer = kv.Key;
                var cfg = kv.Value;
                if (_guildBossDic.TryGetValue(layer, out var list)) {
                    bool passed = true;
                    foreach (var subKV in cfg.BossList) {
                        var index = subKV.Key;
                        var bossCfg = subKV.Value;
                        string indexName = GuildDataManager.Instance.GetBossIndexName(BossPoolCfgId, index);
                        if (!bossCfg.Killed) {
                            passed = false;
                        }
                        var model = list.Find(s => subKV.Key == s.Index);
                        if (model != null) {
                            model.SetData(GuildId, indexName, layer, subKV.Key, layer >= BossMaxLayer, bossCfg);
                        }
                        else {
                            var bossModel = new GuildBossModel(GuildId, indexName, layer, subKV.Key, layer >= BossMaxLayer, bossCfg);
                            list.Add(bossModel);
                        }
                    }
                    if (passed && passedLayer < layer) {
                        passedLayer = layer;
                    }
                    list.Sort(SortBossList);
                    _guildBossDic[layer] = list;
                }
                else {
                    var guildBossList = new List<GuildBossModel>(cfg.BossList.Values.Count);
                    bool passed = true;
                    foreach (var subKV in cfg.BossList) {
                        var index = subKV.Key;
                        var bossCfg = subKV.Value;
                        string indexName = GuildDataManager.Instance.GetBossIndexName(BossPoolCfgId, index);
                        if (!bossCfg.Killed) {
                            passed = false;
                        }
                        var bossModel = new GuildBossModel(GuildId, indexName, layer, subKV.Key, layer >= BossMaxLayer, bossCfg);
                        guildBossList.Add(bossModel);
                    }
                    if (passed && passedLayer < layer) {
                        passedLayer = layer;
                    }
                    guildBossList.Sort(SortBossList);
                    _guildBossDic.Add(layer, guildBossList);
                }
            }
            BossLayer = passedLayer + 1;
            if (BossLayer > clanBoss.LayerList.Count) {
                BossLayer = clanBoss.LayerList.Count;
            }
        }

        private int SortBossList(GuildBossModel a, GuildBossModel b) {
            return a.Index < b.Index ? -1 : 1;
        }

        public IReadOnlyList<GuildBossModel> GetBossList(int bossLayer) {
            if (_guildBossDic.TryGetValue(bossLayer, out var list)) {
                return list;
            }
            return new List<GuildBossModel>();
        }

        public GuildBossModel GetGuildBossModel(int bossLayer, int bossIndex) {
            var list = GetBossList(bossLayer);
            if (list != null) {
                for (int i = 0; i < list.Count; ++i) {
                    if (bossIndex == list[i].Index) {
                        return list[i];
                    }
                }
            }
            return null;
        }

        public IReadOnlyDictionary<int, List<GuildBossModel>> GetBossDic() {
            return _guildBossDic;
        }

        public IOrderedEnumerable<KeyValuePair<int, List<GuildBossModel>>> GetOrderBossDic() {
            return _guildBossDic.OrderBy(x => x.Key);
        }

        public void UpdateGuildRankModel(GuildRankModel guildRankModel) {
            this._selfGuildRankModel = guildRankModel;
        }

        public GuildRankModel GetSelfGuildRankModel() {
            return this._selfGuildRankModel;
        }

        public void ClearSelfGuildRankModel() {
            this._selfGuildRankModel = null;
        }

        public int GetOneLayerBossKillCount(int layer) {
            int count = 0;
            foreach (var kv in _guildBossDic) {
                var tempLayer = kv.Key;
                if (tempLayer > layer) continue;
                var bossList = kv.Value;
                if (bossList != null) {
                    for (int i = 0; i < bossList.Count; ++i) {
                        var boss = bossList[i];
                        if (boss.Killer != null) {
                            ++count;
                        }
                    }
                }
            }
            return count;
        }

        public void PullGuildBossKillerRoleBriefInfo() {
            if (_guildBossDic == null) return;
            List<long> uids = new List<long>(); //拉取简要信息
            if (_guildBossDic.TryGetValue(BossLayer, out var list)) {
                foreach (var model in list) {
                    model.PullRoleBriefInfo(uids);
                }
            }
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        private void SetGuildBossKillerRoleBriefInfo() {
            if (_guildBossDic == null) return;
            if (_guildBossDic.TryGetValue(BossLayer, out var list)) {
                foreach (var model in list) {
                    model.SetRoleInfo();
                }
            }
        }

        public void UpdateGuildBossRecordList(RepeatedField<ClanBossRecord> list) {
            if (GuildBossRecords == null) {
                GuildBossRecords = new List<GuildBossRecordModel>();
            }
            GuildBossRecords.Clear();
            List<long> uids = new List<long>();
            foreach (var item in list) {
                GuildBossRecordModel recordModels = new GuildBossRecordModel(item);
                recordModels.UpdateRoleInfo(uids);
                GuildBossRecords.Add(recordModels);
            }
            GuildBossRecords.Sort(SortGuildBossRecord);
            if (uids.Count > 0) {
                RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.RefreshGuildMemberInfo);
            }
        }

        private int SortGuildBossRecord(GuildBossRecordModel a, GuildBossRecordModel b) {
            if (a.BossRecord.Tick == b.BossRecord.Tick) {
                return 0;
            }
            return a.BossRecord.Tick < b.BossRecord.Tick ? 1 : -1;
        }

        public IReadOnlyList<GuildMemberModel> GetOneBossHurtRank(int layer, int bossIndex) {
            List<GuildMemberModel> list = new List<GuildMemberModel>();
            for (int i = 0; i < Members.Count; ++i) {
                var member = Members[i];
                var bossHurt = member.GetOneBossHurt(layer, bossIndex);
                if (bossHurt != null) {
                    list.Add(member);
                }
            }

            list.Sort((GuildMemberModel a, GuildMemberModel b) => {
                var aBossHurt = a.GetOneBossHurt(layer, bossIndex);
                var bBossHurt = b.GetOneBossHurt(layer, bossIndex);
                if (aBossHurt != null && bBossHurt != null) {
                    if (aBossHurt.Hurt == bBossHurt.Hurt) {
                        return 0;
                    }

                    return aBossHurt.Hurt > bBossHurt.Hurt ? -1 : 1;
                }
                return 0;
            });
            return list;
        }
        #endregion

        #region 公会战
        public void UpdateClanPveData(int activityId, ClanPveData clanPveData) {
            if (this.ClanPveModel == null) {
                this.ClanPveModel = new ClanPveModel();
            }
            var timeLimitBuffDic = clanPveData.TimeLimitBuff;
            UpdateClanPveTimeLimitBuff(timeLimitBuffDic);
            this.ClanPveModel?.UpdateData(activityId, clanPveData);
        }

        public void UpdateClanMapData(MapField<int, global::Datap.ClanPveMapData> pveMap) {
            this.ClanPveModel?.UpdataMapData(pveMap);
        }

        public void UpdateClanAreaData(int mapId, int areaId, ClanPveAreaData areaData) {
            this.ClanPveModel?.UpdataAreaData(mapId, areaId, areaData);
        }

        public void SetPveMessage(int activityId, RepeatedField<ClanPveMessage> messages) {
            if (ClanPveModel != null && ClanPveModel.ActivityId == activityId) {
                ClanPveModel.SetPveMessage(messages);
            }
        }

        public void UpdatePveMessage(int activityId, ClanPveMessage message) {
            if (ClanPveModel != null && ClanPveModel.ActivityId == activityId) {
                ClanPveModel.UpdatePveMessage(message);
            }
        }

        private void UpdatePveInspireTimes(RepeatedField<ClanStatDaily> statistics) {
            var data = statistics[statistics.Count - 1];
            if (data.Operate.TryGetValue((int)ClanStatOpt.KClanStatOptPveInspire, out var value)) {
                this.PveInspireTimes = value;
            }
        }

        public void UpdateClanPveTimeLimitBuff(MapField<int, long> buffs) {
            var inspireConfig = GuildDataManager.Instance.GetCurPveInspireConfig();
            if (inspireConfig != null && buffs.TryGetValue(inspireConfig.Buff, out var timeStemp)) {
                this.PveInspireOffTime = (ulong)timeStemp;
            }
        }

        private void UpdateBossCall(RepeatedField<ClanStatDaily> statistics) {
            var data = statistics[statistics.Count - 1];
            if (data.Operate.TryGetValue((int)ClanStatOpt.KClanStatOptBossCall, out var value)) {
                this.DailyAssembleCount = value;
            }
        }
        #endregion

        public void SetRoleInfo() {
            if (this.ApplyList != null)
                RoleBriefInfoDataManager.Instance.UpdateBriefInfo(this.ApplyList);
            if (this.Members != null)
                RoleBriefInfoDataManager.Instance.UpdateBriefInfo(this.Members);
            if (this.MemberFriendModels != null)
                RoleBriefInfoDataManager.Instance.UpdateBriefInfo(this.MemberFriendModels, SortMemberFriendList);
            if (this.GuildRecords != null) {
                for (int i = 0; i < this.GuildRecords.Count; ++i) {
                    this.GuildRecords[i].SetRoleInfo();
                }
            }
            if (this.GuildBossRecords != null) {
                for (int i = 0; i < this.GuildBossRecords.Count; ++i) {
                    this.GuildBossRecords[i].SetRoleInfo();
                }
            }
            this.SetGuildBossKillerRoleBriefInfo();
            this.ClanPveModel?.AllGroupModel?.SetRoleInfo();
        }

        public void SetPveMessageRoleInfo() {
            ClanPveModel?.SetMessageRoleInfo();
        }

        public IReadOnlyDictionary<int, PropModel> GetItem() {
            return _items;
        }

        public bool GetItem(int itemId, out PropModel item) {
            if (_items != null && _items.TryGetValue(itemId, out var target)) {
                item = target;
                return true;
            }

            item = null;
            return false;
        }

        public void UpdateItem(RepeatedField<Item> items) {
            if (_items == null) {
                _items = new Dictionary<int, PropModel>();
            }

            foreach (var item in items) {
                if (_items.TryGetValue(item.Id, out var target)) {
                    target.UpdateNum(item.Num);
                }
                else {
                    _items.Add(item.Id, new PropModel(item.Id, item.Num));
                }
                UpdateTotalLiveness(item);
            }
        }
    }
    #endregion

    #region GuildMemberModel
    public class GuildMemberModel : RoleBriefInfoModel {
        public ulong GuildId { get; private set; }
        ClanPost _clanPost = ClanPost.KClanPostNone;// 职位
        public ClanPost ClanPost {
            get { return _clanPost; }
            set {
                if (_clanPost != value) {
                    _clanPost = value;
                    var authTable = TableManager.GetInstance().GetTableItem<Clan_Auth>((int)_clanPost);
                    if (authTable != null) {
                        PostIcon = authTable.PostIcon;
                        PostName = LocalizationManager.GetTranslation(authTable.PostName);
                        PostDesc = LocalizationManager.GetTranslation(authTable.PostDesc);
                    }
                }
            }
        }
        public string PostDesc { get; private set; }
        public string PostName { get; private set; }
        public string PostIcon { get; private set; }
        public List<Item> Item { get; private set; }
        Dictionary<ClanAttrType, int> _attrDic; // 属性统计
        public int GuildLevel {
            get {
                int level = 0;
                if (this._attrDic != null) {
                    this._attrDic.TryGetValue(ClanAttrType.KClanAttrTypeLevel, out level);
                }
                return level;
            }
        }
        public int Exp {
            get {
                int exp = 0;
                if (this._attrDic != null) {
                    this._attrDic.TryGetValue(ClanAttrType.KClanAttrTypeExp, out exp);
                }
                return exp;
            }
        }
        public int TotelLiveness { //总活跃
            get {
                int liveness = 0;
                if (this._attrDic != null) {
                    this._attrDic.TryGetValue(ClanAttrType.KClanAttrTypeLiveness, out liveness);
                }
                return liveness;
            }
        }
        public int PeriodLiveness { get; private set; } // 七日活跃度

        Dictionary<int, ulong> _bossHurtDic = new Dictionary<int, ulong>();//对公会Boss造成的伤害 (天)
        Dictionary<int, ulong> _bossHurtTickDic = new Dictionary<int, ulong>();//对公会Boss造成伤害的时间 （天）

        public ulong BossTotalHurt { get; private set; } //对公会Boss造成的总伤害(周期)
        public ulong BossTotalHurtTick { get; private set; } //对公会Boss造成总伤害的时间（周期）

        public Dictionary<int, ClanMemberBossLayerInfo> _bossLayerInfo = new Dictionary<int, ClanMemberBossLayerInfo>(); //每层BOSS伤害

        public long Power { get; private set; } //战力
        public ClanMemberPveInfo Pve { get; private set; } //公会战信息
        public int DailyAssembleCount { get; private set; } //当日公会Boss召集集结次数

        public GuildMemberModel() : base() {

        }

        public GuildMemberModel(ulong uid) : base(uid) {

        }

        public void SetClanMemberData(ClanMember data, ulong guildId) {
            try {
                this.GuildId = guildId;
                this.ClanPost = data.Post;
                if (data.BossInfo.BossDmg != null) {
                    foreach (var kv in data.BossInfo.BossDmg) {
                        if (!this._bossHurtDic.ContainsKey(kv.Key)) {
                            this._bossHurtDic.Add(kv.Key, (ulong)kv.Value.Hurt);
                        }
                        if (!this._bossHurtTickDic.ContainsKey(kv.Key)) {
                            this._bossHurtTickDic.Add(kv.Key, (ulong)kv.Value.HurtTick);
                        }
                    }
                }
                if (data.BossInfo.LayerDmg != null) {
                    foreach (var kv in data.BossInfo.LayerDmg) {
                        if (!_bossLayerInfo.ContainsKey(kv.Key)) {
                            _bossLayerInfo.Add(kv.Key, kv.Value);
                        }
                        else {
                            _bossLayerInfo[kv.Key] = kv.Value;
                        }
                    }
                }
                this.BossTotalHurt = (ulong)data.BossInfo.AccumDmg.Hurt;
                this.BossTotalHurtTick = (ulong)data.BossInfo.AccumDmg.HurtTick;
                if (this.Item == null) {
                    this.Item = new List<Item>();
                }
                this.Item.Clear();
                this.Item.AddRange(data.Items);

                if (_attrDic == null) {
                    _attrDic = new Dictionary<ClanAttrType, int>();
                }
                for (int i = 1; i < (int)ClanAttrType.KClanAttrTypeMax; ++i) {
                    if (!data.Attrs.ContainsKey(i)) {
                        continue;
                    }
                    if (_attrDic.TryGetValue((ClanAttrType)i, out int value)) {
                        _attrDic[(ClanAttrType)i] = data.Attrs[i];
                    }
                    else {
                        _attrDic.Add((ClanAttrType)i, data.Attrs[i]);
                    }
                }

                this.PeriodLiveness = 0;
                for (int i = 0; i < data.Statistics.Count; ++i) {
                    this.PeriodLiveness += data.Statistics[i].Liveness;
                    if (i == data.Statistics.Count - 1) {
                        var operate = data.Statistics[i].Operate;
                        if (operate.TryGetValue((int)ClanStatOpt.KClanStatOptBossCall, out var p)) {
                            this.DailyAssembleCount = p;
                        }
                    }
                }

                this.Power = data.Power;
                this.Pve = data.Pve;
            }
            catch (Exception ex) {
                DBug.LogError("【GuildMemberModel】 : " + ex.Message);
            }
        }
        public void UpdateAttrDic(MapField<int, int> attrs) {
            foreach (var kv in attrs) {
                if (this._attrDic.ContainsKey((ClanAttrType)kv.Key)) {
                    this._attrDic[(ClanAttrType)kv.Key] = kv.Value;
                }
            }
        }

        public IReadOnlyDictionary<int, ulong> GetBossHurtDic() {
            return this._bossHurtDic;
        }

        public void SetGroudId(int groupId) {
            if (Pve != null) {
                Pve.GroupId = groupId;
            }
        }

        public void UpdateBossHurt(CSPveFinishClanBossResp clanBoss) {
            var hurt = (ulong)clanBoss.Hurt;
            this.BossTotalHurt += hurt;
            this.BossTotalHurtTick = TimeManager.Instance.GetServerTime();
            var index = clanBoss.Info.BossIdx;
            if (this._bossHurtDic != null) {
                if (this._bossHurtDic.ContainsKey(index)) {
                    this._bossHurtDic[index] += hurt;
                }
                else {
                    this._bossHurtDic.Add(index, hurt);
                }
            }
            if (this._bossHurtTickDic != null) {
                if (this._bossHurtTickDic.ContainsKey(index)) {
                    this._bossHurtTickDic[index] = TimeManager.Instance.GetServerTime();
                }
                else {
                    this._bossHurtTickDic.Add(index, TimeManager.Instance.GetServerTime());
                }
            }
        }

        public ClanMemberBossHurt GetOneBossHurt(int layer, int bossIndex) {
            ClanMemberBossHurt bossHurt = null;
            if (_bossLayerInfo.TryGetValue(layer, out var layerInfo)) {
                layerInfo.BossDmg.TryGetValue(bossIndex, out bossHurt);
            }
            return bossHurt;
        }
    }
    #endregion

    #region GuildRecordModel
    public interface IGuildRecord {
        long Time { get; }
        string GetRecordContent();

    }

    public class GuildRecordModel : IGuildRecord {
        public ClanRecord ClanRecord { get; private set; }
        public RoleBriefInfoModel Operater { get; private set; }
        public RoleBriefInfoModel Target { get; private set; }

        public long Time => ClanRecord != null ? ClanRecord.Time : 0;

        public GuildRecordModel() { }

        public GuildRecordModel(ClanRecord clanRecord) : base() {
            ClanRecord = clanRecord;
        }

        public void UpdateRoleInfo(List<long> uids = null) {
            if (Operater == null) {
                Operater = new RoleBriefInfoModel();
            }
            Operater.SetUid((ulong)ClanRecord.Operater.Uid);

            if (Target == null) {
                Target = new RoleBriefInfoModel();
            }
            Target.SetUid((ulong)ClanRecord.Target.Uid);

            PullRoleBriefInfo(uids);
        }

        public void PullRoleBriefInfo(List<long> uids) {
            if (uids != null && ClanRecord.Operater.Uid != 0 && !uids.Contains(ClanRecord.Operater.Uid)) {
                uids.Add(ClanRecord.Operater.Uid);
            }
            if (uids != null && ClanRecord.Target.Uid != 0 && !uids.Contains(ClanRecord.Target.Uid)) {
                uids.Add(ClanRecord.Target.Uid);
            }
        }

        public void SetRoleInfo() {
            RoleBriefInfoDataManager.Instance.UpdateBriefInfo(Operater);
            RoleBriefInfoDataManager.Instance.UpdateBriefInfo(Target);
        }

        StringBuilder sb = new StringBuilder();
        public string GetRecordContent() {
            string content = string.Empty;
            var startTime = TimeUtility.StartTime;
            var time = startTime.AddSeconds(ClanRecord.Time);
            sb.Clear();
            sb.Append("<color=#A46400>");
            sb.Append(time.ToString("HH:mm "));
            sb.Append("</color>");
            switch (ClanRecord.OptType) {
                case ClanRecordType.KClanRecordTypeCreate: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("CreatedClan"), Operater.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypeJoin: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("JoinedClan"), Target.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypePrompt: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("PromotetoLeader"), Operater.Name, Target.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypeDemote: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("DemotetoMember"), Operater.Name, Target.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypeAbdicate: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("TransferredLeadershipTo"), Operater.Name, Target.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypeLeave: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("LeftClan"), Operater.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypeKickout: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("KickedOutFromClan"), Target.Name));
                    }
                    break;
                case ClanRecordType.KClanRecordTypeRecall: {
                        sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("LeaderRemoved"), Target.Name, Operater.Name));
                    }
                    break;
            }
            content = sb.ToString();
            return content;
        }
    }

    public class GuildBossRecordModel : IGuildRecord {
        public ClanBossRecord BossRecord { get; private set; }
        public RoleBriefInfoModel Operater { get; private set; }

        public long Time => BossRecord != null ? BossRecord.Tick : 0;

        public GuildBossRecordModel(ClanBossRecord bossRecord) {
            this.BossRecord = bossRecord;
        }

        public void UpdateRoleInfo(List<long> uids = null) {
            if (Operater == null) {
                Operater = new RoleBriefInfoModel();
            }
            Operater.SetUid((ulong)BossRecord.Uid);
            PullRoleBriefInfo(uids);
        }

        private void PullRoleBriefInfo(List<long> uids) {
            if (uids != null && BossRecord.Uid != 0 && !uids.Contains(BossRecord.Uid)) {
                uids.Add(BossRecord.Uid);
            }
        }

        public void SetRoleInfo() {
            RoleBriefInfoDataManager.Instance.UpdateBriefInfo(Operater);
        }

        StringBuilder sb = new StringBuilder();
        public string GetRecordContent() {
            string content = string.Empty;
            var startTime = TimeUtility.StartTime;
            var time = startTime.AddSeconds(this.Time);
            string bossName = GuildDataManager.Instance.GetBossIndexName(this.BossRecord.BossPoolCfgId, this.BossRecord.BossIdx);
            sb.Clear();
            sb.Append("<color=#A46400>");
            sb.Append(time.ToString("HH:mm "));
            sb.Append("</color>");
            sb.Append(string.Format(LocalizationManager.GetTranslation("ClanBossCrusadeLogDetail"), Operater.Name, this.BossRecord.LayerId, bossName, this.BossRecord.Hurt.ToFoldString_MK()));
            content = sb.ToString();
            return content;
        }

        public string GetTimeAgoRecordContent() {
            string content = string.Empty;
            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            ulong time = 1;
            if(curTime > (ulong)this.Time) {
                time = curTime - (ulong)this.Time;
            }
            string bossName = GuildDataManager.Instance.GetBossIndexName(this.BossRecord.BossPoolCfgId, this.BossRecord.BossIdx);
            sb.Clear();
            sb.Append(string.Format(LocalizationManager.GetTranslation("ClanBossCrusadeLogTips"), Operater.Name, Utility.GameUtility.Time.GetRemainTimeDesc(time, false), this.BossRecord.LayerId, bossName, this.BossRecord.Hurt.ToFoldString_MK()));
            content = sb.ToString();
            return content;
        }
    }
    #endregion

    public class GuildBossLastSeasonData {
        public int Season => GuildDataManager.Instance.MyGuild != null ? GuildDataManager.Instance.MyGuild.BossSeason : 0;
        public int SeasonId { get; private set; }
        public string GuildName { get; private set; }
        public int Attendence { get; private set; }
        public int Raning { get; private set; }
        public int ReachLayer { get; private set; }
        public int HitBoss { get; private set; }
        public long AccumDmg { get; private set; }
        public long SelfDmg { get; private set; }
        public string GuildHead => GuildDataManager.Instance.MyGuild != null ? GuildDataManager.Instance.MyGuild.HeadIcon : string.Empty;

        public GuildBossLastSeasonData(int seasonId, string guildName, int attendence, int raning, int reachLayer, int hitBoss, long accumDmg, long selfDmg) {
            this.SeasonId = seasonId;
            this.GuildName = guildName;
            this.Attendence = attendence;
            this.Raning = raning;
            this.ReachLayer = reachLayer;
            this.HitBoss = hitBoss;
            this.AccumDmg = accumDmg;
            this.SelfDmg = selfDmg;
        }
    }

    public enum GuildClickType {
        None,
        Hall,
        Donate,
        Task,
        Shop,
        Boss,
        PVE,
    }

    public partial class GuildDataManager : DataManagerSingleton<GuildDataManager> {
        public GuildModel MyGuild { get; private set; } = null; //我的公会信息
        public GuildModel TargetGuild { get; private set; } = null; //查看的公会信息

        public List<CSClanBriefData> RecommendClanList { get; private set; } = new List<CSClanBriefData>(); //推荐公会信息

        public Dictionary<Datap.CDModule, ulong> ReqCDDic { get; private set; } = new Dictionary<Datap.CDModule, ulong>(); //拉取列表CD

        List<GuildRankModel> _bossProcessRankList = new List<GuildRankModel>(); //公会boss进度榜

        public GuildBossLastSeasonData GuildBossLastSeasonData { get; private set; } = null;

        public HardCode_CommonHardCode ClanSettingHardCode { get; private set; }

        private ulong _checkTaskRedPointTime = 0;

        private bool isFirstJoin;       // 是否首次加入/创建工会
        private bool isJoinStatusNotify;        // 目前加入/创建工会状态参数

        public void UpdateFirstJoinInfo(bool b1, bool b2) {
            isFirstJoin = b1;
            isJoinStatusNotify = b2;
        }

        public override void Init() {
            base.Init();

            MyGuild = null;
            TargetGuild = null;
            GuildBossLastSeasonData = null;
            ReqCDDic.Clear();

            ClanSettingHardCode = TableManager.GetInstance().GetTableItem<HardCode_CommonHardCode>((int)EHardCodeActionType.HardCodeActionTypeClanSetting);

            ReqCDDic.Add(Datap.CDModule.KCdmoduleClanSearch, 0);
            ReqCDDic.Add(Datap.CDModule.KCdmoduleClanRecommend, 0);
            ReqCDDic.Add(Datap.CDModule.KCdmoduleClanRename, 0);
            ReqCDDic.Add(Datap.CDModule.KCdmoduleClanReannounce, 0);
            ReqCDDic.Add(Datap.CDModule.KCdmoduleClanTaskRefresh, 0);
            ReqCDDic.Add(Datap.CDModule.KCdmoduleClanGetInfo, 0);

            #region 网络监听
            AddNetListener(CSMsgID.KCsmsgClanDataAll, OnClanDataAll);
            AddNetListener(CSMsgID.KCsmsgClanRecommend, OnClanRecommend);
            AddNetListener(CSMsgID.KCsmsgClanRoleDataNotify, OnClanRoleDataNotify);
            AddNetListener(CSMsgID.KCsmsgClanDataAllNotify, OnClanDataAllNotify);
            AddNetListener(CSMsgID.KCsmsgClanAttrsNotify, OnClanAttrsNotify);
            AddNetListener(CSMsgID.KCsmsgClanApplyListNotify, OnClanApplyListNotify);
            AddNetListener(CSMsgID.KCsmsgClanMemberListNotify, OnClanMemberListNotify);
            AddNetListener(CSMsgID.KCsmsgClanMemberOneNotify, OnClanMemberOneNotify);
            AddNetListener(CSMsgID.KCsmsgClanMemberUpdateNotify, OnClanMemberUpdateNotify);
            AddNetListener(CSMsgID.KCsmsgClanRecordListNotify, OnClanRecordListNotify);
            AddNetListener(CSMsgID.KCsmsgClanRecordUpdateNotify, OnClanRecordUpdateNotify);
            AddNetListener(CSMsgID.KCsmsgClanStatDailyListNotify, OnClanStatDailyListNotify);
            AddNetListener(CSMsgID.KCsmsgClanCreate, OnClanCreate);
            AddNetListener(CSMsgID.KCsmsgClanChangeConfig, OnClanChangeConfig);
            AddNetListener(CSMsgID.KCsmsgClanChangeName, OnClanChangeName);
            AddNetListener(CSMsgID.KCsmsgClanChangeAnnounce, OnClanChangeAnnounce);
            AddNetListener(CSMsgID.KCsmsgClanSearch, OnClanSearch);
            AddNetListener(CSMsgID.KCsmsgClanApply, OnClanApply);
            AddNetListener(CSMsgID.KCsmsgClanApplyReject, OnClanApplyReject);
            AddNetListener(CSMsgID.KCsmsgClanApplyAccept, OnClanApplyAccept);
            AddNetListener(CSMsgID.KCsmsgClanApplyRejectAll, OnClanApplyRejectAll);
            AddNetListener(CSMsgID.KCsmsgClanApplyAcceptAll, OnClanApplyAcceptAll);
            AddNetListener(CSMsgID.KCsmsgClanPromote, OnClanPromote);
            AddNetListener(CSMsgID.KCsmsgClanDemote, OnClanDemote);
            AddNetListener(CSMsgID.KCsmsgClanAbdicate, OnClanAbdicate);
            AddNetListener(CSMsgID.KCsmsgClanKickout, OnClanKickout);
            AddNetListener(CSMsgID.KCsmsgClanLeave, OnClanLeave);
            AddNetListener(CSMsgID.KCsmsgClanDismiss, OnClanDismiss);
            AddNetListener(CSMsgID.KCsmsgClanDonate, OnClanDonate);
            AddNetListener(CSMsgID.KCsmsgClanTaskNotify, OnClanTaskNotify);
            AddNetListener(CSMsgID.KCsmsgClanTaskRefresh, OnClanTaskRefresh);
            AddNetListener(CSMsgID.KCsmsgClanTaskLevelUp, OnTaskLevelUp);

            //公会boss
            AddNetListener(CSMsgID.KCsmsgClanBossTask, OnBossTask);
            AddNetListener(CSMsgID.KCsmsgClanBossTaskAll, OnBossTaskAll);
            AddNetListener(CSMsgID.KCsmsgClanBossDataUpdateAllNotify, OnBossDataUpdateAllNotify);
            AddNetListener(CSMsgID.KCsmsgClanBossTaskOneUpdateNotify, OnBossTaskOneUpdateNotify);
            AddNetListener(CSMsgID.KCsmsgClanBossConfigNotify, OnBossConfigNotify);
            AddNetListener(CSMsgID.KCsmsgClanBossLastSeasonNotify, OnBossLastSeasonNotify);
            AddNetListener(CSMsgID.KCsmsgClanBossRecordListNotify, OnBossRecordListNotify);
            AddNetListener(CSMsgID.KCsmsgClanBossCall, OnClanBossCall);

            //公会战
            AddClanPveNetListener();

            //公会道具
            AddNetListener(CSMsgID.KCsmsgClanItemUpdateNotify, OnClanItemUpdateNotify);

            AddNetListener(CSMsgID.KCsmsgSystemSyncNotify, OnSystemSyncNotify);
            AddNetListener(CSMsgID.KCsmsgCdoneNotify, OnCdoneNotify);
            #endregion
        }

        public override void Clear() {
            base.Clear();
            MyGuild = null;
            TargetGuild = null;
            GuildBossLastSeasonData = null;
            ReqCDDic.Clear();
            _bossProcessRankList.Clear();
            _nextDragonUpdateTime = 0;
        }

        float _timeDelta;
        float _timeInterval = 30000;
        public override void Update(int delta) {
            base.Update(delta);

            if (_checkTaskRedPointTime != 0) {
                _timeDelta += delta;
                if (_timeDelta >= _timeInterval) {
                    _timeDelta = 0;
                    if (TimeManager.Instance.GetServerTimeSeconds() > _checkTaskRedPointTime) {
                        CheckClanTaskRedpoint();
                    }
                }
            }
        }

        #region Functions
        public void ReqNetData() {
            if ((AppManager.EnableSystemUnlock)) {
                var tableInfo = HotFix_Project.Utility.GameUtility.GetSystem_SysUnlock(ESysType.SysClan);
                if (tableInfo != null) {
                    var commonConditions = ConditionDataManager.ParseCondition(tableInfo.Condition);
                    if (!ConditionDataManager.CheckCondition(commonConditions))
                        return;
                }
            }
            if (this.MyGuild == null && PlayerDataManager.Instance.RoleClanData != null && PlayerDataManager.Instance.RoleClanData.ClanId != 0) {
                SendClanDataAllReq(PlayerDataManager.Instance.RoleClanData.ClanId);
            }
            if (this.MyGuild == null && PlayerDataManager.Instance.RoleClanData != null && PlayerDataManager.Instance.RoleClanData.ClanId != 0) {
                SendClanStatDailyListReq(PlayerDataManager.Instance.RoleClanData.ClanId);
            }

            SendClanPveHistoryReq();
        }

        private void CheckApplyRedpoint() {
            try {
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewApply, 0);
                if (MyGuild == null) return;
                if (MyGuild.MyModel == null) return;
                if (MyGuild.ApplyList == null) return;
                var authTable = TableManager.GetInstance().GetTableItem<Clan_Auth>((int)MyGuild.MyModel.ClanPost);
                if (authTable == null) return;
                bool hasAuth = false;
                for (int i = 0; i < authTable.Auth.Count; ++i) {
                    var type = (EClanAuthType)authTable.Auth[i];
                    if (type == EClanAuthType.ClanAuthTypeDealApply) {
                        hasAuth = true;
                        break;
                    }
                }
                if (!hasAuth) return;

                if (MyGuild.ApplyList.Count > 0) {
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewApply, 1);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【GuildDataManager】 CheckApplyRedpoint" + ex.Message);
            }
        }

        public void CheckGuildNewHeadRedpoint() {
            try {
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewHead, 0);
                if (MyGuild == null) return;
                if (MyGuild.MyModel == null) return;
                if (MyGuild.ApplyList == null) return;
                var authTable = TableManager.GetInstance().GetTableItem<Clan_Auth>((int)MyGuild.MyModel.ClanPost);
                if (authTable == null) return;
                bool hasAuth = false;
                for (int i = 0; i < authTable.Auth.Count; ++i) {
                    if ((EClanAuthType)authTable.Auth[i] == EClanAuthType.ClanAuthTypeChangeConfig) {
                        hasAuth = true;
                        break;
                    }
                }
                if (!hasAuth) return;
                int showNewHead = 0;
                var historyRanks = MyGuild?.ClanPveModel?.GetPveHistoryModel()?.GetPlayerHistoryDic() ?? null;
                var table = TableManager.GetInstance().GetTable<Clan_Head>();
                if (table != null) {
                    for (int i = 0; i < table.Count; ++i) {
                        var head = table[i];
                        var status = GetHeadReddotState(head.ID, MyGuild.GuildId);
                        if(status == 1) {
                            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewHead, 0, -1, head.ID);
                            continue;
                        }
                        bool levelCond = MyGuild.Level >= head.Level ? true : false;
                        bool rankCond = false;
                        
                        if (head.ClanPveRankCond != null && head.ClanPveRankCond.Count >= 3) {
                            var activityTemId = head.ClanPveRankCond[0];
                            var minRank = head.ClanPveRankCond[1];
                            var maxRank = head.ClanPveRankCond[2];
                            if (historyRanks != null) {
                                foreach (var historyInfo in historyRanks.Values) {
                                    if (historyInfo.ActTmplId != activityTemId) {
                                        continue;
                                    }
                                    if (historyInfo.Ranking >= minRank && historyInfo.Ranking <= maxRank) {
                                        rankCond = true;
                                        goto Next;
                                    }
                                }
                            }
                        }
                        else {
                            rankCond = true;
                        }
                    Next:
                        {
                            if(showNewHead == 0) {
                                showNewHead = levelCond && rankCond ? 1 : 0;
                            }
                            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewHead, levelCond && rankCond ? 1 : 0, -1, head.ID);
                        }
                    }
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewHead, showNewHead);
            }
            catch (Exception ex) {
                DBug.LogError("【GuildDataManager】 CheckGuildNewHeadRedpoint" + ex.Message);
            }
        }

        private void ClearGuildNewHeadRedpoint() {
            var table = TableManager.GetInstance().GetTable<Clan_Head>();
            if (table != null) {
                for (int i = 0; i < table.Count; ++i) {
                    var head = table[i];
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewHead, 0, -1, head.ID);
                }
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildNewHead, 0);
        }

        public int GetHeadReddotState(int id, ulong guildID) {
            return PlayerPrefs.GetInt($"{guildID}-GuildHead_{id}", 0); //0: 未读  1：已读;
        }

        public void SetHeadSubReddot(int id, int value, ulong guildID) {
            if (GetHeadReddotState(id, guildID) == 1) return;
            PlayerPrefs.SetInt($"{guildID}-GuildHead_{id}", value);
            if (value == 1) {
                CheckGuildNewHeadRedpoint();
            }
        }

        public void CheckClanTaskLevelUpRedpoint() {
            if (MyGuild == null) {
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskLevelUp, 0);
                return;
            }
            if (PlayerDataManager.Instance.RoleClanData == null || PlayerDataManager.Instance.RoleClanData.Task == null) {
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskLevelUp, 0);
                return;
            }

            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskLevelUp, 0);
            var curExp = PlayerDataManager.Instance.RoleClanData.Task.Exp;
            var nextLevel = PlayerDataManager.Instance.RoleClanData.Task.Level + 1;
            var nextLvlConfig = TableManager.GetInstance().GetTableItem<ClanTask_Level>(nextLevel);
            if (nextLvlConfig != null) {
                if (curExp >= nextLvlConfig.Exp) {
                    var enoughProp = true;
                    foreach (var item in nextLvlConfig.Cost) {
                        var CurCount = PropDataManager.Instance.GetUserPropCount(item[0]);
                        var Count = item[1];
                        if (CurCount < Count) {
                            enoughProp = false;
                        }
                    }
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskLevelUp, enoughProp ? 1 : 0);
                }
            }
        }

        private void CheckDonateRedpoint() {
            try {
                var donateTimes = PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanMisc, (int)StatModuleClanMisc.KStatModuleClanMiscDonateTimes);
                var limit = ClanSettingHardCode.List[6];
                bool donated = limit - donateTimes <= 0 ? true : false;

                var tables = TableManager.GetInstance().GetTable<Clan_Donate>();
                for (int i = 0; i < tables.Count; ++i) {
                    var table = tables[i];
                    var donatePropId = table.Cost[0][0];
                    var donateCount = table.Cost[0][1];

                    if (!donated && PropDataManager.Instance.GetUserPropCount(donatePropId) >= donateCount) {
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildDonate, 1, -1, table.ID);
                    }
                    else {
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildDonate, 0, -1, table.ID);
                    }
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildDonate, donated ? 0 : 1);
            }
            catch (Exception ex) {
                DBug.LogError("【GuildDataManager】 CheckDonateRedpoint" + ex.Message);
            }
        }

        private void ClearDonateRedpoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildDonate, 0);
        }

        public void CheckClanTaskRedpoint() {
            try {
                _checkTaskRedPointTime = 0;
                if (PlayerDataManager.Instance.RoleClanData == null || PlayerDataManager.Instance.RoleClanData.ClanId == 0) {
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskRecive, 0);
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskStart, 0);
                    return;
                }
                var clanTasks = PlayerDataManager.Instance.RoleClanData.Task.TaskList;
                int showReciveRed = 0;
                int showStartRed = 0;
                for (int i = 0; i < clanTasks.Count; ++i) {
                    var task = clanTasks[i];
                    int reciveRed = 0;
                    if (task.Status == ClanTaskStatus.KClanTaskStatusStart) {
                        var table = TableManager.GetInstance().GetTableItem<ClanTask_Tasks>(task.Id);
                        var receiveTime = (ulong)(task.StartTick) + (ulong)table.Duration * 60;
                        if (_checkTaskRedPointTime == 0 || receiveTime < _checkTaskRedPointTime) {
                            _checkTaskRedPointTime = receiveTime;
                        }
                        var curTime = TimeManager.Instance.GetServerTimeSeconds();
                        if (curTime >= receiveTime) {
                            showReciveRed = 1;
                            reciveRed = 1;
                        }
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskRecive, reciveRed, -1, task.Id);
                    }
                    else if (task.Status == ClanTaskStatus.KClanTaskStatusNone) { //还未开始
                        showStartRed = 1;
                    }
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskRecive, showReciveRed);
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildTaskStart, showStartRed);
            }
            catch (Exception ex) {
                _checkTaskRedPointTime = 0;
                DBug.LogError("【GuildDataManager】 CheckClanTaskRedpoint" + ex.Message);
            }
        }

        public void CheckDailyGuildBossRedpoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.DailyGuildBoss, 0);
            if (PlayerDataManager.Instance.RoleClanData.ClanId == 0) {
                return;
            }
            var count = PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanMisc, (int)StatModuleClanMisc.KStatModuleClanMiscEnter);
            if (count > 0) {
                return;
            }
            if ((AppManager.EnableSystemUnlock)) {
                var tableInfo = HotFix_Project.Utility.GameUtility.GetSystem_SysUnlock(ESysType.SysClanBoss);
                if (tableInfo != null) {
                    var commonConditions = ConditionDataManager.ParseCondition(tableInfo.Condition);
                    if (!ConditionDataManager.CheckCondition(commonConditions, out string tip)) {
                        return;
                    }
                }
            }

            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            var nextDayTime = GetNextDayTime();
            var showStatus = GetDailyGuildBossRedShowStatus();
            if (showStatus || curTime >= nextDayTime) {
                ResetNextDayTime();
                SetDailyGuildBossRedwShowStatus(true);
                RedPointDataManager.GetInstance().SetValue(ERedPointId.DailyGuildBoss, 1);
            }
        }

        private ulong GetNextDayTime() {
            return PlayerDataManager.Instance.GetSaveData("DailyClanBossNextDayTime", 0);
        }

        private void SetNextDayTime() {
            PlayerDataManager.Instance.SaveData("DailyClanBossNextDayTime", PlayerDataManager.GetInstance().GetResetDailyTime());
        }

        private void ResetNextDayTime() {
            PlayerDataManager.Instance.SaveData("DailyClanBossNextDayTime", 0);
        }

        private bool GetDailyGuildBossRedShowStatus() {
            return PlayerDataManager.Instance.GetSaveData("DailyClanBossShowStatus", 1) == 1 ? true : false;
        }

        public void SetDailyGuildBossRedwShowStatus(bool show) {
            var value = show ? 1 : 0;
            PlayerDataManager.Instance.SaveData("DailyClanBossShowStatus", (ulong)value);
            if (!show) {
                SetNextDayTime();
                RedPointDataManager.GetInstance().SetValue(ERedPointId.DailyGuildBoss, 0);
            }
        }

        public void SetRoleBriefInfo(EUIEventID eventID) {
            if (eventID == EUIEventID.RefreshGuildMemberInfo) {
                if (MyGuild != null)
                    MyGuild.SetRoleInfo();
                if (TargetGuild != null)
                    TargetGuild.SetRoleInfo();
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildMemberInfo);
            }
            else if (eventID == EUIEventID.OnClanPveMessage) {
                if (MyGuild != null) {
                    MyGuild.SetPveMessageRoleInfo();
                }
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveMessage);
            }
            else if (eventID == EUIEventID.OnClanPveHistoryLaderBrief) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveHistoryLaderBrief);
            }
        }

        private int SortRecommendClanList(CSClanBriefData a, CSClanBriefData b) {
            try {
                if (a.Info.Attrs[(int)ClanAttrType.KClanAttrTypeLevel] == b.Info.Attrs[(int)ClanAttrType.KClanAttrTypeLevel]) {
                    if (a.LatestLiveness == b.LatestLiveness) {
                        return 0;
                    }
                    return a.LatestLiveness < b.LatestLiveness ? 1 : -1;
                }
                return a.Info.Attrs[(int)ClanAttrType.KClanAttrTypeLevel] < b.Info.Attrs[(int)ClanAttrType.KClanAttrTypeLevel] ? 1 : -1;
            }
            catch (Exception ex) {
                DBug.LogError("【GuildEnterController】 : " + ex.Message);
                return 0;
            }
        }

        public bool IsAchieveTargetLv(int targetLv) {
            return MyGuild != null && MyGuild.Level >= targetLv;
        }

        public void PullGuildMemberRoleBriefInfo() {
            if (MyGuild != null) {
                MyGuild.PullGuildMemberRoleBriefInfo();
            }
        }

        public void PullGuildLogRoleBriefInfo() {
            if (MyGuild != null) {
                MyGuild.PullRecordRoleBriefInfo();
            }
        }

        public void PullGuildBossKillerRoleBriefInfo() {
            if (MyGuild != null) {
                MyGuild.PullGuildBossKillerRoleBriefInfo();
            }
        }

        public int GetChapterIdByBossId(int bossId) {
            int chapterId = -1;
            var bossPool = TableManager.GetInstance().GetTableItem<ClanBoss_BossPool>(bossId);
            if (bossPool != null) {
                chapterId = bossPool.Chapter;
            }

            return chapterId;
        }

        public IReadOnlyList<IRankModel> GetGuildRankModels(ERankType rankType) {
            if (rankType == ERankType.RankTypeClanBossProcess) {
                return this._bossProcessRankList;
            }
            else if (rankType == ERankType.RankTypeClanPveProgress) {
                return this._pveProcessRankList;
            }
            else {
                if (RankDataManager.Instance.RankDataDic.TryGetValue(rankType, out var list)) {
                    return list;
                }
            }
            return new List<IRankModel>();
        }

        public IReadOnlyList<IRoleBriefInfo> GetGuildRankBriefInfos(ERankType rankType) {
            if (rankType == ERankType.RankTypeClanBossProcess) {
                return this._bossProcessRankList;
            }
            else if (rankType == ERankType.RankTypeClanPveProgress) {
                return this._pveProcessRankList;
            }
            else {
                if (RankDataManager.Instance.RankDataDic.TryGetValue(rankType, out var list)) {
                    return list;
                }
            }
            return new List<IRoleBriefInfo>();
        }

        public IRankModel GetSelfGuildRankModel(ERankType rankType) {
            if (rankType == ERankType.RankTypeClanBossProcess) {
                if (MyGuild != null) {
                    return MyGuild.GetSelfGuildRankModel();
                }
            }
            else if (rankType == ERankType.RankTypeClanPveProgress) {
                return this._pveProcessRankPlayer;
            }
            else {
                if (RankDataManager.Instance.SelfRankDataDic.TryGetValue(rankType, out var model)) {
                    return model;
                }
            }
            return null;
        }

        public IRoleBriefInfo GetSelfGuildRankBriefInfo(ERankType rankType) {
            if (rankType == ERankType.RankTypeClanBossProcess) {
                if (MyGuild != null) {
                    return MyGuild.GetSelfGuildRankModel();
                }
            }
            else if (rankType == ERankType.RankTypeClanPveProgress) {
                return this._pveProcessRankPlayer;
            }
            else {
                if (RankDataManager.Instance.SelfRankDataDic.TryGetValue(rankType, out var model)) {
                    return model;
                }
            }
            return null;
        }

        public void UpdateBossProcessRankList(CSRankGetResp rankGetS) {
            ERankType type = (ERankType)rankGetS.PageRank.Type;
            int subType = rankGetS.PageRank.Subtype;
            MyGuild?.ClearSelfGuildRankModel();
            _bossProcessRankList.Clear();
            if (rankGetS.PageRank.RankItem.Count > 0) {
                List<long> uidList = new List<long>();
                for (int i = 0; i < rankGetS.PageRank.RankItem.Count; ++i) {
                    var rankItem = rankGetS.PageRank.RankItem[i];
                    string UID = rankItem.Uid;
                    if (ulong.TryParse(UID, out ulong uid)) {
                        var rankModel = new GuildRankModel(uid);
                        _bossProcessRankList.Add(rankModel);
                        rankModel?.SetRankDataItem(type, rankItem);
                        if (MyGuild != null && uid == MyGuild.GuildId) {
                            MyGuild.UpdateGuildRankModel(rankModel);
                        }
                        if (i <= 50)
                            uidList.Add((long)uid);
                    }
                }
                _bossProcessRankList.Sort(SortProcessRankList);
                GuildBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uidList, (int)EUIEventID.OnClanBriefInfo);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanBriefInfo);
            }
        }

        private int SortProcessRankList(GuildRankModel a, GuildRankModel b) {
            int a_rank = int.Parse(a.Rank);
            int b_rank = int.Parse(b.Rank);
            if (a_rank == b_rank)
                return 0;

            return a_rank < b_rank ? -1 : 1;
        }

        public void PullBossProcessRankBriefInfo() {
            try {
                List<long> uidList = new List<long>();
                for (int i = 50; i < _bossProcessRankList.Count; ++i) {
                    uidList.Add((long)_bossProcessRankList[i].Uid);
                }

                if (uidList.Count > 0)
                    GuildBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uidList, (int)EUIEventID.OnClanBriefInfo);
            }
            catch (Exception ex) {
                DBug.Log("【RankSystem】 PullRoleBriefInfo : " + ex.Message);
            }
        }

        public GuildRankModel GetGuildRankModel(ulong UID) {
            return _bossProcessRankList.Find(s => s.Uid == UID);
        }

        public GuildMemberModel GetGuildMember(ulong UID) {
            if (MyGuild != null && MyGuild.Members != null) {
                foreach (var member in MyGuild.Members) {
                    if (UID == member.Uid) {
                        return member;
                    }
                }
            }
            return null;
        }

        public HardCode_CommonHardCode GetClanBossHardCode() {
            var hardCodeIndex = Utility.GameUtility.ConstValue.GetGlobalIntValue(EGlobalConfig.Global_GuildBossHardCode);
            return TableManager.GetInstance().GetTableItem<HardCode_CommonHardCode>(hardCodeIndex);
        }

        public void GetGuildBossRemainTimes(out int curTimes, out int maxTimes) {
            curTimes = 0;
            maxTimes = 0;

            var hardCodeCfg = GetClanBossHardCode();
            if (hardCodeCfg != null && hardCodeCfg.List != null && hardCodeCfg.List.Count > 2) {
                maxTimes = hardCodeCfg.List[0];
                var shopId = hardCodeCfg.List[1];
                var usedTimes = (int)PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanMisc, (int)StatModuleClanMisc.KStatModuleClanMiscBossBattleTimes);
                var shopCfg = TableManager.GetInstance().GetTableItem<Shop_Goods>(shopId);
                if (shopCfg != null) {
                    var extraTimes = (int)PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatShop, shopId);
                    usedTimes -= extraTimes;
                }
                curTimes = maxTimes - usedTimes;
            }
        }

        public void GuildBossFinish(CSPveFinishResp data) {
            var clanBoss = data.Spec.ClanBoss;
            var bossInfo = clanBoss.Info;
            PlayerDataManager.Instance.UpdateClanBossMaxDmg(bossInfo.BossIdx, clanBoss.BossMaxDmg);
            HotFix_Project.UI.UIManager.GetInstance().OpenUI<UIGameOverGuildBossController>(new UIParam<CSPveFinishResp>(data));
        }

        public void SetClanBriefInfo(EUIEventID eventID) {
            if (eventID == EUIEventID.OnClanBriefInfo) {
                GuildBriefInfoDataManager.Instance.UpdateBriefInfo(_bossProcessRankList);
                UIEventSystem.GetInstance().SendUIEvent((int)eventID);
            }
            else if (eventID == EUIEventID.OnClanPveHistoryGuildBrief) {
                UIEventSystem.GetInstance().SendUIEvent(eventID);
            }
            else if (eventID == EUIEventID.OnClanPveRankUpdate) {
                GuildBriefInfoDataManager.Instance.UpdateBriefInfo(_pveProcessRankList);
                UIEventSystem.GetInstance().SendUIEvent(eventID);
            }
        }

        public void CheckGuildBossTaskRedPoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossTaskRedPoint, 0);
            if (MyGuild == null) {
                return;
            }

            var count = PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanMisc, (int)StatModuleClanMisc.KStatModuleClanMiscEnter);
            if (count > 0) {
                return;
            }

            var bossLayerConfigs = TableManager.GetInstance().GetTable<ClanBoss_BossLayer>();
            int layer = 1;
            int showRed = 0;
            int showLayerRed = 0;
            foreach (var config in bossLayerConfigs) {
                if (PlayerDataManager.Instance.RoleClanData.ClanBoss.Layers.TryGetValue(layer, out var layerData)) {
                    if (layerData.BonusStatus == TaskProcessStatus.Done) {
                        showRed = 1;
                        showLayerRed = 1;
                        break;
                    }
                }
                ++layer;
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossTaskRedPoint, showLayerRed, -1, 1);

            int showKillBossRed = 0;
            var bossDic = MyGuild.GetOrderBossDic();
            foreach (var kv in bossDic) {
                layer = kv.Key;
                var bossList = kv.Value;
                for (int i = 0; i < bossList.Count; ++i) {
                    var boss = bossList[i];
                    if (PlayerDataManager.Instance.RoleClanData.ClanBoss.Layers.TryGetValue(layer, out var layerData)) {
                        if (layerData.Boss.TryGetValue(boss.Index, out var bossData)) {
                            if (bossData.BonusStatus == TaskProcessStatus.Done) {
                                showRed = 1;
                                showKillBossRed = 1;
                                break;
                            }
                        }
                    }
                }
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossTaskRedPoint, showKillBossRed, -1, 2);

            int showDmgRed = 0;
            int showBossIndexRed = 0;
            var dmgAwardConfigs = TableManager.GetInstance().GetTable<ClanBoss_BossDmgAwards>();
            var bossIndex = 0;
            foreach (var config in dmgAwardConfigs) {
                if (bossIndex != config.BossIdx) {
                    showBossIndexRed = 0;
                    bossIndex = config.BossIdx;
                }

                var dmgIndex = config.DmgIdx;
                var statValueIndex = (int)(bossIndex * Math.Pow(10, (int)ClanBossMisc.KClanBossMiscMaxDmgGears) + dmgIndex);
                var taskStatus = (ETaskStatus)PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanBossDmgBonusStatus, statValueIndex);
                if (taskStatus != ETaskStatus.GotAward) {
                    var myHurt = PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodDaily, StatModel.KStatClanBossAccumDmg, bossIndex);
                    if (myHurt >= config.Dmg) {
                        showDmgRed = 1;
                        showRed = 1;
                        showBossIndexRed = 1;
                    }
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossTaskRedPoint, showBossIndexRed, bossIndex, 3);
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossTaskRedPoint, showDmgRed, -1, 3);

            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossTaskRedPoint, showRed);
        }

        public void CheckBossCallRedpoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossCallRedpoint, 0);
            if (GetDailyBossCallStatus()) {
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildBossCallRedpoint, 1);
            }
        }

        private bool GetDailyBossCallStatus() {
            if (MyGuild != null) {
                int curTimes = 0;
                GetGuildBossRemainTimes(out curTimes, out var maxTimes);
                var time = TimeManager.Instance.GetServerTimeSeconds();
                var value = PlayerDataManager.Instance.GetSaveData($"{MyGuild.GuildId}", 0);
                if (curTimes > 0 && time > value && MyGuild.DailyAssembleCount > 0) {
                    return true;
                }
            }
            return false;
        }

        public void SetDailyBossCallStatus() {
            if (GetDailyBossCallStatus()) {
                var time = PlayerDataManager.GetInstance().GetResetDailyTime();
                PlayerDataManager.Instance.SaveData($"{MyGuild.GuildId}", time);
                CheckBossCallRedpoint();
            }
        }

        public void ClearGuildBossLastSeasonData() {
            this.GuildBossLastSeasonData = null;
        }

        public IReadOnlyList<GuildMemberModel> GetOneBossHurtRank(int layer, int bossIndex) {
            if (MyGuild != null) {
                return MyGuild.GetOneBossHurtRank(layer, bossIndex);
            }
            return null;
        }

        public string GetBossIndexName(int bossPoolCfgId, int bossIndex) {
            string indexName = string.Empty;
            var bossPoolCfgConfig = TableManager.GetInstance().GetTableItem<ClanBoss_BossPoolCfg>(bossPoolCfgId);
            if (bossPoolCfgConfig != null) {
                var names = bossPoolCfgConfig.IndexNames.Split(',');
                if (bossIndex != 0 && names != null && names.Length >= bossIndex) {
                    indexName = LocalizationManager.GetTranslation(names[bossIndex - 1]);
                }
            }
            return indexName;
        }

        //获取公会职位名称
        public string GetGuildPostNameByClanPost(ClanPost post) {
            var authTable = TableManager.GetInstance().GetTableItem<Clan_Auth>((int)post);
            if (authTable != null) {
                return LocalizationManager.GetTranslation(authTable.PostName);
            }
            return string.Empty;
        }

        public ClanPost GetMyGuildPost() {
            var uid = PlayerDataManager.Instance.UID;

            if (MyGuild != null) {
                var model = MyGuild.GetMember((ulong)uid);
                if (model != null) {
                    return model.ClanPost;
                }
            }

            return ClanPost.KClanPostNone;
        }

        public long GetSelfBossMaxDmg(int bossIndex) {
            if (PlayerDataManager.Instance.RoleClanData != null && PlayerDataManager.Instance.RoleClanData.ClanBoss != null) {
                var clanBoss = PlayerDataManager.Instance.RoleClanData.ClanBoss;
                if (clanBoss.BossMaxDmg != null && clanBoss.BossMaxDmg.TryGetValue(bossIndex, out var maxDmg)) {
                    return maxDmg;
                }
            }

            return 0;
        }
        #endregion

        #region SendMsg
        /// <summary>
        /// 公会推荐
        /// </summary>
        public void SendClanRecommendReq() {
            if (ReqCDDic.TryGetValue(Datap.CDModule.KCdmoduleClanRecommend, out ulong nextTime)) {
                if (TimeManager.Instance.GetServerTimeSeconds() < nextTime) {
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanRecommend);
                    return;
                }
            }
            SendPkgUtility.C2S_ClanRecommendReq();
        }

        /// <summary>
        /// 玩家公会信息
        /// </summary>
        public void SendClanRoleDataReq() {
            SendPkgUtility.C2S_ClanRoleDataReq();
        }

        /// <summary>
        /// 公会数据
        /// </summary>
        public bool SendClanDataAllReq(long clanId, bool checkCD = true) {
            if (checkCD && clanId == PlayerDataManager.Instance.RoleClanData.ClanId && ReqCDDic.TryGetValue(Datap.CDModule.KCdmoduleClanGetInfo, out ulong nextTime)) {
                if (TimeManager.Instance.GetServerTimeSeconds() < nextTime) {
                    return false;
                }
            }
            SendPkgUtility.C2S_ClanDataAllReq(clanId);
            return true;
        }

        /// <summary>
        /// 公会申请人列表
        /// </summary>
        public void SendClanApplyListReq(long clanId) {
            SendPkgUtility.C2S_ClanApplyListReq(clanId);
        }

        /// <summary>
        /// 公会成员列表
        /// </summary>
        public void SendClanMemberListReq(long clanId) {
            SendPkgUtility.C2S_ClanMemberListReq(clanId);
        }

        /// <summary>
        /// 公会成员信息
        /// </summary>
        public void SendClanMemberOneReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanMemberOneReq(clanId, roleId);
        }

        /// <summary>
        /// 公会消息列表
        /// </summary>
        public void SendClanRecordListReq(long clanId) {
            SendPkgUtility.C2S_ClanRecordListReq(clanId);
        }

        /// <summary>
        /// 公会每日统计列表
        /// </summary>
        public void SendClanStatDailyListReq(long clanId) {
            SendPkgUtility.C2S_ClanStatDailyListReq(clanId);
        }

        /// <summary>
        /// 创建公会
        /// </summary>
        public void SendClanCreateReq(CSClanConfig config, bool dftName = false) {
            SendPkgUtility.C2S_ClanCreateReq(config, dftName);
        }

        /// <summary>
        /// 修改公会设置
        /// </summary>
        public void SendClanChangeConfigReq(long clanId, CSClanConfig config) {
            SendPkgUtility.C2S_ClanChangeConfigReq(clanId, config);
        }

        /// <summary>
        /// 公会改名
        /// </summary>
        public void SendClanChangeNameReq(long clanId, string name) {
            if (ReqCDDic.TryGetValue(Datap.CDModule.KCdmoduleClanRename, out ulong nextTime)) {
                if (TimeManager.Instance.GetServerTimeSeconds() < nextTime) {
                    var errCode = (int)CSErrorCode.KCserrorSystemCdlimit;
                    LogPanel.Log(LocalizationManager.GetTranslation("ErrorCode" + errCode.ToString()));
                    return;
                }
            }
            SendPkgUtility.C2S_ClanChangeNameReq(clanId, name);
        }

        /// <summary>
        /// 公会改公告（对内）
        /// </summary>
        public void SendClanChangeAnnounceReq(long clanId, string announce) {
            if (ReqCDDic.TryGetValue(Datap.CDModule.KCdmoduleClanReannounce, out ulong nextTime)) {
                if (TimeManager.Instance.GetServerTimeSeconds() < nextTime) {
                    var errCode = (int)CSErrorCode.KCserrorSystemCdlimit;
                    LogPanel.Log(LocalizationManager.GetTranslation("ErrorCode" + errCode.ToString()));
                    return;
                }
            }
            SendPkgUtility.C2S_ClanChangeAnnounceReq(clanId, announce);
        }

        /// <summary>
        /// 公会搜索
        /// </summary>
        public void SendClanSearchReq(string content) {
            if (ReqCDDic.TryGetValue(Datap.CDModule.KCdmoduleClanSearch, out ulong nextTime)) {
                if (TimeManager.Instance.GetServerTimeSeconds() < nextTime) {
                    var errCode = (int)CSErrorCode.KCserrorSystemCdlimit;
                    LogPanel.Log(LocalizationManager.GetTranslation("ErrorCode" + errCode.ToString()));
                    return;
                }
            }
            SendPkgUtility.C2S_ClanSearchReq(content);
        }

        /// <summary>
        /// 申请公会
        /// </summary>
        public void SendClanApplyReq(long clanId) {
            SendPkgUtility.C2S_ClanApplyReq(clanId);
        }

        /// <summary>
        /// 拒绝入会申请
        /// </summary>
        public void SendClanApplyRejectReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanApplyRejectReq(clanId, roleId);
        }

        /// <summary>
        /// 同意入会申请
        /// </summary>
        public void SendClanApplyAcceptReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanApplyAcceptReq(clanId, roleId);
        }

        /// <summary>
        /// 批量拒绝入会申请
        /// </summary>
        public void SendClanApplyRejectAllReq(long clanId) {
            SendPkgUtility.C2S_ClanApplyRejectAllReq(clanId);
        }

        /// <summary>
        /// 同意入会申请
        /// </summary>
        public void SendClanApplyAcceptAllReq(long clanId) {
            SendPkgUtility.C2S_ClanApplyAcceptAllReq(clanId);
        }

        /// <summary>
        /// 公会晋升长老
        /// </summary>
        public void SendClanPromoteReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanPromoteReq(clanId, roleId);
        }

        /// <summary>
        /// 公会长老降级
        /// </summary>
        public void SendClanDemoteReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanDemoteReq(clanId, roleId);
        }

        /// <summary>
        /// 公会会长让位
        /// </summary>
        public void SendClanAbdicateReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanAbdicateReq(clanId, roleId);
        }

        /// <summary>
        /// 公会踢人
        /// </summary>
        public void SendClanKickoutReq(long clanId, long roleId) {
            SendPkgUtility.C2S_ClanKickoutReq(clanId, roleId);
        }

        /// <summary>
        /// 离开公会
        /// </summary>
        public void SendClanLeaveReq(long clanId) {
            SendPkgUtility.C2S_ClanLeaveReq(clanId);
        }

        /// <summary>
        /// 解散
        /// </summary>
        public void SendClanDismissReq(long clanId) {
            SendPkgUtility.C2S_ClanDismissReq(clanId);
        }

        /// <summary>
        /// 公会捐赠
        /// </summary>
        public void SendClanDonateReq(long clanId, int donateId, int times = 1) {
            SendPkgUtility.C2S_ClanDonateReq(clanId, donateId, times);
        }

        /// <summary>
        /// 内政任务 开始/领取
        /// </summary>
        public void SendClanTaskReq(long clanId, int taskId, ClanTaskStatus nextStatus, int dragonId) {
            SendPkgUtility.C2S_ClanTaskReq(clanId, taskId, nextStatus, dragonId);
        }

        /// <summary>
        /// 内政任务 开始(批量)
        /// </summary>
        public void SendClanTaskBatchStartReq(long clanId, IReadOnlyDictionary<int, CSClanTaskStartInfo> taskStartInfo) {
            SendPkgUtility.C2S_ClanTaskBatchStartReq(clanId, taskStartInfo);
        }

        /// <summary>
        /// 内政一键领取
        /// </summary>
        public void SendClanTaskReceiveAllReq(long clanId) {
            SendPkgUtility.C2S_ClanTaskReceiveAllReq(clanId);
        }

        /// <summary>
        /// 内政手动更新
        /// </summary>
        public void SendClanTaskRefreshReq(long clanId) {
            if (ReqCDDic.TryGetValue(Datap.CDModule.KCdmoduleClanTaskRefresh, out ulong nextTime)) {
                if (TimeManager.Instance.GetServerTimeSeconds() < nextTime) {
                    var errCode = (int)CSErrorCode.KCserrorSystemCdlimit;
                    LogPanel.Log(LocalizationManager.GetTranslation("ErrorCode" + errCode.ToString()));
                    return;
                }
            }
            SendPkgUtility.C2S_ClanTaskRefreshReq(clanId);
        }

        /// <summary>
        /// 内政升级
        /// </summary>
        public void SendClanTaskLevelUpReq(long clanId, int curLevel) {
            SendPkgUtility.C2S_ClanTaskLevelUpReq(clanId, curLevel);
        }

        /// <summary>
        /// 拉取公会Boss信息
        /// </summary>
        public void SendClanBossConfigReq(long clanId) {
            SendPkgUtility.C2S_ClanBossConfigReq(clanId);
        }

        /// <summary>
        /// 公会Boss任务
        /// </summary>
        public void SendClanBossTaskReq(CSClanBossTaskType bossTaskType, int param1, int param2) {
            SendPkgUtility.C2S_ClanBossAllTaskReq(bossTaskType);
        }

        /// <summary>
        /// 公会Boss讨伐日志
        /// </summary>
        public void SendClanBossRecordListReq(long clanID) {
            SendPkgUtility.C2S_ClanBossRecordListReq(clanID);
        }

        /// <summary>
        /// 公会Boss集结
        /// </summary>
        public void SendClanBossCallReq(long clanID) {
            SendPkgUtility.C2S_ClanBossCallReq(clanID);
        }

        /// <summary>
        /// 公会BOSS扫荡
        /// </summary>
        /// <param name="param">参数（公会boss：幻化ID、公会ID、赛季ID、层数、挑战boss序号、挑战bossID）[数组]</param>
        public void SendClanBossClearUp(int chaperId, int times, List<long> param) {
            SendPkgUtility.C2S_BattleClearUp(chaperId, times, param: param);
        }
        #endregion

        #region Response
        private void OnClanDataAll(ServerPkg pkg) {
            if (pkg.Head.Ecode != CSErrorCode.KCserrorNone) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanDataAllFail);
            }
        }

        /// <summary>
        /// 公会推荐
        /// </summary>
        private void OnClanRecommend(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanRecommendS != null) {
                    var list = pkg.ClanRecommendS.List;
                    RecommendClanList.Clear();
                    RecommendClanList.AddRange(list);
                    RecommendClanList.Sort(SortRecommendClanList);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanRecommend);
                }
            }
        }

        /// <summary>
        /// 玩家公会信息
        /// </summary>
        private void OnClanRoleDataNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanRoleDataNotify != null) {
                    var roleClanData = pkg.ClanRoleDataNotify.Data;
                    if (roleClanData.FirstJoin) {
                        if (roleClanData.JoinStatusNotify && !isJoinStatusNotify) {
                            SDKAutoLogService.ReportJoin_GuildEvent();
                        }
                    }

                    var clanId = PlayerDataManager.Instance.RoleClanData.ClanId;
                    PlayerDataManager.Instance.UpdateClanInfo(roleClanData);
                    if (PlayerDataManager.Instance.RoleClanData != null) {
                        if (PlayerDataManager.Instance.RoleClanData.ClanId == 0) {
                            MyGuild = null;
                            this.SetSelectMapId(0);
                            if (clanId != 0) {
                                ChatDataManager.Instance.RemoveChatList(CSChatChannelType.KCschatChannelTypeClan, (ulong)clanId);
                            }
                            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanLeave);
                            CheckApplyRedpoint();
                            CheckClanTaskRedpoint();
                            ClearGuildNewHeadRedpoint();
                            ClearDonateRedpoint();
                            CheckBossCallRedpoint();
                        }
                        else {
                            if (clanId == 0) { //说明第一次加入公会
                                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanJoin);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 公会数据
        /// </summary>
        private void OnClanDataAllNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanDataAllNotify != null) {
                    var clanData = pkg.ClanDataAllNotify.Data;
                    if (PlayerDataManager.Instance.RoleClanData != null) {
                        if (PlayerDataManager.Instance.RoleClanData.ClanId == clanData.Uid) {
                            if (MyGuild == null) {
                                MyGuild = new GuildModel();
                            }
                            MyGuild.SetData(clanData, isMyGuildInfo: true);
                            CheckApplyRedpoint();
                            CheckDonateRedpoint();
                            CheckClanTaskRedpoint();
                            CheckGuildNewHeadRedpoint();
                            CheckGuildBossTaskRedPoint();
                            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanDataAllMyGuild);
                        }
                    }
                    if (TargetGuild == null) {
                        TargetGuild = new GuildModel();
                    }
                    TargetGuild.SetData(clanData);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanDataAllTargetGuild);
                }
            }
        }

        /// <summary>
        /// 更新公会等级/经验/活跃度
        /// </summary>
        private void OnClanAttrsNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanAttrsNotify != null) {
                    var clanId = pkg.ClanAttrsNotify?.ClanId;
                    var attrs = pkg.ClanAttrsNotify?.Attrs;
                    var statistics = pkg.ClanAttrsNotify?.Statistics;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.UpdateAttrDic(attrs);
                        MyGuild.UpdateStatDaily(statistics);
                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanAttrsChange);
                    }
                }
            }
        }

        /// <summary>
        /// 公会申请人列表
        /// </summary>
        private void OnClanApplyListNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanApplyListNotify != null) {
                    var clanId = pkg.ClanApplyListNotify.ClanId;
                    var list = pkg.ClanApplyListNotify.List;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.ResetApplyList(list);
                        CheckApplyRedpoint();
                    }
                }
            }
        }

        /// <summary>
        /// 公会成员列表
        /// </summary>
        private void OnClanMemberListNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanMemberListNotify != null) {
                    var clanId = pkg.ClanMemberListNotify.ClanId;
                    var list = pkg.ClanMemberListNotify.List;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.ResetMemberList(list);
                    }
                }
            }
        }

        /// <summary>
        /// 公会成员信息
        /// </summary>
        private void OnClanMemberOneNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanMemberOneNotify != null) {
                    var clanId = pkg.ClanMemberOneNotify.ClanId;
                    var clanMember = pkg.ClanMemberOneNotify.Member;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.UpdateOneMember(clanMember);
                    }
                }
            }
        }

        /// <summary>
        /// 更新部分公会成员信息
        /// </summary>
        private void OnClanMemberUpdateNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanMemberUpdateNotify != null) {
                    var clanId = pkg.ClanMemberUpdateNotify.ClanId;
                    var members = pkg.ClanMemberUpdateNotify.List;

                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.UpdateMemberList(members);
                    }
                }
            }
        }

        /// <summary>
        /// 公会消息列表
        /// </summary>
        private void OnClanRecordListNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanRecordListNotify != null) {
                    var clanId = pkg.ClanRecordListNotify.ClanId;
                    var list = pkg.ClanRecordListNotify.List;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.ResetRecord(list);
                    }
                }
            }
        }

        private void OnClanRecordUpdateNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanRecordUpdateNotify != null) {
                    var clanId = pkg.ClanRecordUpdateNotify.ClanId;
                    var list = pkg.ClanRecordUpdateNotify.List;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.AddRecordRange(list);
                    }
                }
            }
        }

        /// <summary>
        /// 公会每日统计列表
        /// </summary>
        private void OnClanStatDailyListNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanStatDailyListNotify != null) {
                    var clanId = pkg.ClanStatDailyListNotify.ClanId;
                    var list = pkg.ClanStatDailyListNotify.List;
                    MyGuild?.UpdateStatDaily(list);
                    CheckBossCallRedpoint();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanAttrsChange);
                }
            }
        }

        /// <summary>
        /// 创建公会
        /// </summary>
        private void OnClanCreate(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanCreateS != null) {
                    var clanId = pkg.ClanCreateS.ClanId;
                    var clanData = pkg.ClanCreateS.Data;
                    if (MyGuild == null) {
                        MyGuild = new GuildModel();
                    }
                    MyGuild.SetData(clanData, isMyGuildInfo: true);
                    if (PlayerDataManager.Instance.RoleClanData != null) {
                        PlayerDataManager.Instance.RoleClanData.ClanId = clanId;
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanCreate);
                }
            }
        }

        /// <summary>
        /// 修改公会设置
        /// </summary>
        private void OnClanChangeConfig(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanChangeConfigS != null) {
                    var clanId = pkg.ClanChangeConfigS.ClanId;
                    var config = pkg.ClanChangeConfigS.Config;
                    if (MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.UpdateConfig(config);
                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanChangeConfig);
                    }
                }
            }
        }

        /// <summary>
        /// 公会改名
        /// </summary>
        private void OnClanChangeName(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanChangeNameS != null) {
                    var clanId = pkg.ClanChangeNameS.ClanId;
                    var name = pkg.ClanChangeNameS.Name;
                    if (MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.UpdateGuildName(name);
                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanChangeName);
                    }
                }
            }
        }

        /// <summary>
        /// 公会改公告（对内）
        /// </summary>
        private void OnClanChangeAnnounce(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanChangeAnnounceS != null) {
                    var clanId = pkg.ClanChangeAnnounceS.ClanId;
                    var announce = pkg.ClanChangeAnnounceS.Announce;
                    if (MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.UpdateGuildAnnounce(announce);
                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanChangeAnnounce);
                    }
                }
            }
        }

        /// <summary>
        /// 公会搜索
        /// </summary>
        private void OnClanSearch(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanSearchS != null) {
                    var list = pkg.ClanSearchS.List;
                    List<CSClanBriefData> clanList = new List<CSClanBriefData>();
                    clanList.AddRange(list);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanSearch, clanList);
                }
            }
        }

        /// <summary>
        /// 申请公会
        /// </summary>
        private void OnClanApply(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanApplyS != null) {
                    if (pkg.ClanApplyS.Data != null) {
                        var clanId = pkg.ClanApplyS.Data.Uid;
                        var clanData = pkg.ClanApplyS.Data;
                        if (MyGuild == null) {
                            MyGuild = new GuildModel();
                        }
                        MyGuild.SetData(clanData, isMyGuildInfo: true);
                        if (PlayerDataManager.Instance.RoleClanData != null) {
                            PlayerDataManager.Instance.RoleClanData.ClanId = clanId;
                        }

                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanCreate);
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanApply);
                }
            }
        }

        /// <summary>
        /// 拒绝入会申请
        /// </summary>
        private void OnClanApplyReject(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanApplyRejectS != null) {

                }
            }
        }

        /// <summary>
        /// 同意入会申请
        /// </summary>
        private void OnClanApplyAccept(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanApplyAcceptS != null) {

                }
            }
        }

        /// <summary>
        /// 批量同意入会申请
        /// </summary>
        private void OnClanApplyAcceptAll(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanApplyAcceptAllS != null) {
                    if (pkg.ClanApplyAcceptAllS.Fail != null && pkg.ClanApplyAcceptAllS.Fail.Count > 0) {
                        foreach (var kv in pkg.ClanApplyAcceptAllS.Fail) {
                            LogPanel.Log(LocalizationManager.GetTranslation(kv.Value.ToString()));
                            break;
                        }
                    }

                }
            }
        }

        /// <summary>
        /// 批量拒绝入会申请
        /// </summary>
        private void OnClanApplyRejectAll(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanApplyRejectAllS != null) {

                }
            }
        }

        /// <summary>
        /// 公会晋升长老
        /// </summary>
        private void OnClanPromote(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanPromoteS != null) {
                    LogPanel.Log(LocalizationManager.GetTranslation("PromoteToCommanderToast"));
                }
            }
        }

        /// <summary>
        /// 公会长老降级
        /// </summary>
        private void OnClanDemote(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanDemoteS != null) {
                    LogPanel.Log(LocalizationManager.GetTranslation("DemoteToMemberToast"));
                }
            }
        }

        /// <summary>
        /// 公会会长让位
        /// </summary>
        private void OnClanAbdicate(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanAbdicateS != null) {
                    LogPanel.Log(LocalizationManager.GetTranslation("PromoteToLeaderToast"));
                }
            }
        }

        /// <summary>
        /// 公会踢人
        /// </summary>
        private void OnClanKickout(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanKickoutS != null) {
                    var clanId = pkg.ClanKickoutS.ClanId;
                    var targetUid = pkg.ClanKickoutS.RoleId;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        MyGuild.RemoveMember((ulong)targetUid);
                    }
                }
            }
        }

        /// <summary>
        /// 离开公会
        /// </summary>
        private void OnClanLeave(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanLeaveS != null) {

                }
            }
        }

        /// <summary>
        /// 解散公会
        /// </summary>
        /// <param name="obj"></param>
        private void OnClanDismiss(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanDismissS != null) {

                }
            }
        }

        /// <summary>
        /// 公会捐赠
        /// </summary>
        private void OnClanDonate(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanDonateS != null) {
                    CheckDonateRedpoint();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanDonate);
                }
            }
        }

        /// <summary>
        /// 内政任务 
        /// </summary>
        private void OnClanTaskNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanTaskNotify != null) {
                    var clanId = pkg.ClanTaskNotify.ClanId;
                    var task = pkg.ClanTaskNotify.Task;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        PlayerDataManager.Instance.RoleClanData.Task = task;

                        CheckClanTaskRedpoint();
                        CheckClanTaskLevelUpRedpoint();
                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.RefreshGuildTasks);
                    }
                }
            }
        }

        /// <summary>
        /// 内政手动更新
        /// </summary>
        private void OnClanTaskRefresh(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanTaskRefreshS != null) {

                }
            }
        }

        /// <summary>
        /// 内政升级
        /// </summary>
        private void OnTaskLevelUp(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanTaskLevelUpS != null) {
                    var clanId = pkg.ClanTaskLevelUpS.ClanId;
                    var exp = pkg.ClanTaskLevelUpS.Exp;
                    var level = pkg.ClanTaskLevelUpS.Level;
                    if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                        PlayerDataManager.Instance.RoleClanData.Task.Exp = exp;
                        PlayerDataManager.Instance.RoleClanData.Task.Level = level;
                        CheckClanTaskLevelUpRedpoint();
                        UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanTaskLevelUp);
                    }
                }
            }
        }

        /// <summary>
        /// 公会Boss任务
        /// </summary>
        private void OnBossTask(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossTaskS != null) {
                    var taskType = pkg.ClanBossTaskS.TaskType;
                    var level = pkg.ClanBossTaskS.Param1;
                    var bossIndex = pkg.ClanBossTaskS.Param2;
                    if (taskType == CSClanBossTaskType.Layer) {
                        PlayerDataManager.Instance.UpdateClanBossLayer(level, TaskProcessStatus.GotAward);
                    }
                    else if (taskType == CSClanBossTaskType.Boss) {
                        PlayerDataManager.Instance.UpdateClanBossOneData(level, bossIndex, TaskProcessStatus.GotAward);
                    }
                    else if (taskType == CSClanBossTaskType.Dmg) {
                        CheckGuildBossTaskRedPoint();
                    }
                }
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanBossTask);
            }
        }

        /// <summary>
        /// 公会Boss任务
        /// </summary>
        private void OnBossTaskAll(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossTaskAllS != null) {
                    var taskType = pkg.ClanBossTaskAllS.TaskType;
                    foreach (var param in pkg.ClanBossTaskAllS.Params) {
                        var level = param.Param1;
                        var bossIndex = param.Param2;
                        if (taskType == CSClanBossTaskType.Layer) {
                            PlayerDataManager.Instance.UpdateClanBossLayer(level, TaskProcessStatus.GotAward);
                        }
                        else if (taskType == CSClanBossTaskType.Boss) {
                            PlayerDataManager.Instance.UpdateClanBossOneData(level, bossIndex, TaskProcessStatus.GotAward);
                        }
                        else if (taskType == CSClanBossTaskType.Dmg) {
                            CheckGuildBossTaskRedPoint();
                        }
                    }
                }
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanBossTask);
            }
        }

        /// <summary>
        /// 公会boss任务信息全量更新
        /// </summary>
        /// <param name="obj"></param>
        private void OnBossDataUpdateAllNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossDataUpdateAllNotify != null && pkg.ClanBossDataUpdateAllNotify.ClanBoss != null) {
                    PlayerDataManager.Instance.UpdateClanBossData(pkg.ClanBossDataUpdateAllNotify.ClanBoss);
                    CheckGuildBossTaskRedPoint();
                }
            }
        }

        /// <summary>
        /// 公会BOSS任务推送
        /// </summary>
        /// <param name="pkg"></param>
        private void OnBossTaskOneUpdateNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossTaskOneUpdateNotify != null) {
                    var layer = pkg.ClanBossTaskOneUpdateNotify.LayerId;
                    var bossIdx = pkg.ClanBossTaskOneUpdateNotify.BossIdx;
                    var bossData = pkg.ClanBossTaskOneUpdateNotify.BossData;
                    PlayerDataManager.Instance.UpdateClanBossOneData(layer, bossIdx, bossData);
                    CheckGuildBossTaskRedPoint();
                }
            }
        }

        /// <summary>
        /// 公会Boss推送
        /// </summary>
        /// <param name="pkg"></param>
        /// <param name="pkg"></param>
        private void OnBossConfigNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossConfigNotify != null) {
                    var clanBoss = pkg.ClanBossConfigNotify.ClanBoss;
                    MyGuild?.UpdateBossList(clanBoss);
                    MyGuild?.UpdateGuildBossRecordList(clanBoss.Records);
                }
            }
        }

        /// <summary>
        /// 公会BOSS上赛季信息
        /// </summary>
        /// <param name="pkg"></param>
        private void OnBossLastSeasonNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossLastSeasonNotify != null) {
                    var data = pkg.ClanBossLastSeasonNotify;
                    GuildBossLastSeasonData = new GuildBossLastSeasonData(data.SeasonId, data.ClanName, data.Attendence, data.Ranking, data.ReachLayer, data.HitBoss, data.AccumDmg, data.SelfDmg);
                }
            }
        }

        /// <summary>
        /// 公会BOSS讨伐日志
        /// </summary>
        /// <param name="obj"></param>
        private void OnBossRecordListNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBossRecordListNotify != null) {
                    var clanID = pkg.ClanBossRecordListNotify.ClanId;
                    var list = pkg.ClanBossRecordListNotify.List;
                    if (MyGuild != null && (long)MyGuild.GuildId == clanID) {
                        MyGuild.UpdateGuildBossRecordList(list);
                    }
                }
            }
        }

        /// <summary>
        /// 公会Boss集结
        /// </summary>
        /// <param name="obj"></param>
        private void OnClanBossCall(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanBossCall);
            }
        }

        /// <summary>
        /// 服务器主动推送  通知模块变化
        /// </summary>
        private void OnSystemSyncNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.SystemSyncNotify != null) {
                    var systems = pkg.SystemSyncNotify.ChangedList;
                    foreach (var item in systems) {
                        if (item == CSSystem.KCssystemClan) {
                            SendClanRoleDataReq();
                            break;
                        }
                        else if (item == CSSystem.KCssystemClanStat) {
                            var clanId = PlayerDataManager.Instance?.RoleClanData?.ClanId ?? 0;
                            if (clanId != 0) {
                                SendClanStatDailyListReq(PlayerDataManager.Instance.RoleClanData.ClanId);
                            }
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 获取ListCD
        /// </summary>
        private void OnCdoneNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.CDOneNotify != null) {
                    var module = pkg.CDOneNotify.Module;
                    var time = pkg.CDOneNotify.UpdateTick;
                    var cd = pkg.CDOneNotify.CdDura;
                    if (ReqCDDic.TryGetValue(module, out ulong nextTime)) {
                        ReqCDDic[module] = (ulong)(time + cd + 1);
                    }
                }
            }
        }

        private void OnClanItemUpdateNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanItemUpdateNotify == null) {
                    return;
                }

                MyGuild?.UpdateItem(pkg.ClanItemUpdateNotify.Items);
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanItemUpdate);
            }
        }
        #endregion
    }
}

