using Csp;
using System;
using System.Collections;
using System.Collections.Generic;
using HotFix_Project.UI;
using HotFix_Project.Table;
using Datap;
using Google.Protobuf.Collections;

namespace HotFix_Project.Model {
    public partial class GuildDataManager {
        public RoleActivityClanPveData RoleActivityClanPveData { get; private set; }
        ulong _nextDragonUpdateTime = 0;

        private MapField<int, ClanPveHistoryRankList> _clanPveHistoryRank;

        private readonly List<GuildRankModel> _pveProcessRankList = new List<GuildRankModel>();
        private GuildRankModel _pveProcessRankPlayer;

        private void AddClanPveNetListener() {
            AddNetListener(CSMsgID.KCsmsgClanPveData, OnClanPveDataNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveDataNotify, OnClanPveDataNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveMapInfo, OnClanPveMapInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveMapInfoNotify, OnClanPveMapInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveAreaInfo, OnClanPveAreaInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveAreaInfoNotify, OnClanPveAreaInfoNotify);

            AddNetListener(CSMsgID.KCsmsgClanPveDragonInfoNotify, OnClanPveDragonInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveDragonChoose, OnClanPveDragonChoose);
            AddNetListener(CSMsgID.KCsmsgClanPveDragonRelicChoose, OnClanPveDragonRelicChoose);

            AddNetListener(CSMsgID.KCsmsgClanPveGrowInfo, OnClanPveGrowInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveGrowInfoNotify, OnClanPveGrowInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveGrowLevelUp, OnClanPveGrowLevelUp);
            AddNetListener(CSMsgID.KCsmsgClanPveEvent, OnClanPveEvent);
            AddNetListener(CSMsgID.KCsmsgClanPveCollectEnded, OnClanPveCollectEnded);
            AddNetListener(CSMsgID.KCsmsgClanPveHistory, OnClanPveHistory);

            AddNetListener(CSMsgID.KCsmsgClanPveGroupInfoNotify, OnClanPveGroupInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveGroupOneInfoNotify, OnClanPveGroupOneInfoNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveGroupDeleteNotify, OnClanPveGroupDeleteNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveGroupSetBuff, OnClanPveGroupSetBuff);

            AddNetListener(CSMsgID.KCsmsgClanPveTimeLimitBuffNotify, OnClanPveLimitBuffNotify);
            AddNetListener(CSMsgID.KCsmsgClanPveInspire, OnClanPveInspire);
            AddNetListener(CSMsgID.KCsmsgClanPveMessage, OnClanPveMessage);
            AddNetListener(CSMsgID.KCsmsgClanPveAllMessage, OnClanPveAllMessage);

            AddNetListener(CSMsgID.KCsmsgClanPvePersonalScoreNotify, OnClanPvePersonalScoreNotify);
        }

        #region Functions
        public void SetRoleActivityClanPveData(RoleActivityClanPveData data) {
            this.RoleActivityClanPveData = data;
            CheckPveEmptyDragonSlotRedpoint();
            CheckPveEmptyRelicRedpoint();
        }

        public void SetClanPveDragonList(RepeatedField<RoleClanPveDragonSlot> dragons) {
            if (this.RoleActivityClanPveData != null) {
                this.RoleActivityClanPveData.DragonSlots.Clear();
                this.RoleActivityClanPveData.DragonSlots.AddRange(dragons);
                CheckPveEmptyDragonSlotRedpoint();
                CheckPveEmptyRelicRedpoint();
            }
        }

        public RepeatedField<RoleClanPveDragonSlot> GetClanPveDragonSlots() {
            if (RoleActivityClanPveData != null && RoleActivityClanPveData.DragonSlots != null) {
                return RoleActivityClanPveData.DragonSlots;
            }
            return null;
        }

        public int GetClanPveDragonSlotEnergy(int dragonId) {
            var dragonSlotList = GetClanPveDragonSlots();
            for (int i = 0; i < dragonSlotList.Count; ++i) {
                RoleClanPveDragonSlot slotInfo = null;
                if (dragonSlotList != null && i < dragonSlotList.Count) {
                    slotInfo = dragonSlotList[i];
                    if (slotInfo.DragonId == dragonId) {
                        return slotInfo.Energy;
                    }
                }
            }

            return 0;
        }

        public void SetSelectMapId(int id) {
            PlayerDataManager.Instance.SaveData("ChatPveId", id);
        }

        public int GetSelectMapId() {
            return PlayerDataManager.Instance.GetSaveDataInt("ChatPveId", 0);
        }

        public ClanPveGrowInfoModel GetPveGrowModel() {
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                return MyGuild.ClanPveModel.GetPveGrowModel();
            }

            return null;
        }

        public IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> GetPveDragonList() {
            int initDragonCount = 5;
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                initDragonCount = MyGuild.ClanPveModel.DragonListCount;
            }
            Dictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> dragonDic = new Dictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)>();
            var dragonSlotList = GetClanPveDragonSlots();
            for (int i = 0; i < initDragonCount; ++i) {
                RoleClanPveDragonSlot slotInfo = null;
                ElementDragonModel dragonModel = null;
                if (dragonSlotList != null && i < dragonSlotList.Count) {
                    slotInfo = dragonSlotList[i];
                    dragonModel = ElementDragonDataManager.Instance.GetDragon(slotInfo.DragonId);
                }
                dragonDic.Add(i + 1, (slotInfo, dragonModel));
            }

            return dragonDic;
        }

        public IReadOnlyDictionary<int, IReadOnlyList<IRelicPosModel>> GetAndCreatePveRelicPosDic() {
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                return MyGuild.ClanPveModel.GetAndCreateSlotDic();
            }

            return null;
        }

        public IReadOnlyList<IRelicModel> GetPveRelicList(int dragonId) {
            List<IRelicModel> list = new List<IRelicModel>();
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                var tables = TableManager.GetInstance().GetTable<ClanPve_Relic>();
                foreach (var item in tables) {
                    var relicModel = new ClanPveRelicModel(item.ID, item.RelicID, item.Quality, dragonId, MyGuild.ClanPveModel);
                    list.Add(relicModel);
                }
            }
            return list;
        }

        public int GetPveGragonEnergyLimit() {
            int limit = 0;
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                limit = MyGuild.ClanPveModel.DrgonEnergyLimit;
            }

            return limit;
        }

        public ActivityModel GetPveActivityModel() {
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                return MyGuild.ClanPveModel.ActivityModel;
            }
            return null;
        }

        public ClanPve_Inspire GetCurPveInspireConfig() {
            return TableManager.GetInstance().GetTableItem<ClanPve_Inspire>(1);
        }

        public ClanPveMapModel GetPveMapModel(int mapId) {
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                return MyGuild.ClanPveModel.GetPveMapModel(mapId);
            }
            return null;
        }

        public ClanPveAreaModel GetPveAreaModel(int mapId, int areaId) {
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                var map = MyGuild.ClanPveModel.GetPveMapModel(mapId);
                if (map != null) {
                    return map.GetPveAreaModel(areaId);
                }
            }
            return null;
        }

        /// <summary>
        /// 更新公会战历史信息
        /// </summary>
        public void SetPveHistoryRank(MapField<int, ClanPveHistoryRankList> data) {
            _clanPveHistoryRank = data;
        }

        /// <summary>
        /// 获取公会战历史信息
        /// </summary>
        public IReadOnlyDictionary<int, ClanPveHistoryRankList> GetPveHistoryRank() {
            return _clanPveHistoryRank;
        }

        /// <summary>
        /// 获取公会战历史信息
        /// </summary>
        public bool GetPveHistoryRank(int activityId, out ClanPveHistoryRankList rankList) {
            return _clanPveHistoryRank.TryGetValue(activityId, out rankList);
        }

        /// <summary>
        /// 获取公会战历史信息
        /// </summary>
        public bool GetPveHistoryRank(int activityId, long clanId, out ClanPveHistoryRankOne rankInfo) {
            if (_clanPveHistoryRank.TryGetValue(activityId, out var rankList)) {
                foreach (var item in rankList.RankList) {
                    if (item.ClanId == clanId) {
                        rankInfo = item;
                        return true;
                    }
                }
            }

            rankInfo = null;
            return false;
        }

        public void UpdatePveProcessRankList(CSRankGetResp rankData) {
            var type = (ERankType)rankData.PageRank.Type;

            _pveProcessRankPlayer = null;
            _pveProcessRankList.Clear();

            if (rankData.PageRank.RankItem.Count > 0) {
                var uidList = new List<long>();

                for (var i = 0; i < rankData.PageRank.RankItem.Count; ++i) {
                    var rankItem = rankData.PageRank.RankItem[i];

                    if (ulong.TryParse(rankItem.Uid, out var uid)) {
                        var rankModel = new GuildRankModel(uid);
                        rankModel.SetPveRankDataItem(type, rankItem);

                        if (MyGuild != null && uid == MyGuild.GuildId) {
                            _pveProcessRankPlayer = rankModel;
                        }

                        if (i <= 50) {
                            uidList.Add((long)uid);
                        }

                        _pveProcessRankList.Add(rankModel);
                    }
                }

                _pveProcessRankList.Sort(SortProcessRankList);
                GuildBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uidList, (int)EUIEventID.OnClanPveRankUpdate);
            }
            else {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveRankUpdate);
            }
        }

        public void PullPveProcessRankBriefInfo() {
            try {
                var uidList = new List<long>();

                for (var i = 50; i < _pveProcessRankList.Count; ++i) {
                    uidList.Add((long)_pveProcessRankList[i].Uid);
                }

                if (uidList.Count > 0) {
                    GuildBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uidList, (int)EUIEventID.OnClanPveRankUpdate);
                }

            }
            catch (Exception ex) {
                DBug.Log("【RankSystem】 PullRoleBriefInfo : " + ex.Message);
            }
        }

        public GuildRankModel GetPveProgressRankPlayer()
        {
            return _pveProcessRankPlayer;
        }

        public void CheckPveNewMapRedpoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveNewMap, 0);
            if (MyGuild == null) return;
            var pveModel = MyGuild.ClanPveModel;
            if (pveModel == null) return;

            int mainValue = 0;
            foreach (var kv in pveModel.GetPveMapDic()) {
                var mapId = kv.Key;
                var mapModel = kv.Value;

                if (mapModel.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusOpen && GetPveNewMapReddotState(mapId) == 0) {
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveNewMap, 1, 0, mapId);
                    mainValue = 1;
                }
                else {
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveNewMap, 0, 0, mapId);
                }
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveNewMap, mainValue);
        }

        private int GetPveNewMapReddotState(int mapId) {
            var activityId = MyGuild?.ClanPveModel?.ActivityId ?? 0;
            return PlayerDataManager.Instance.GetSaveDataInt($"GuildPveNewMap_{activityId}_{mapId}", 0);
        }

        public void SetPveNewMapReddot(int mapId, int value) {
            if (GetPveNewMapReddotState(mapId) == 1) return;
            var activityId = MyGuild?.ClanPveModel?.ActivityId ?? 0;
            PlayerDataManager.Instance.SaveData($"GuildPveNewMap_{activityId}_{mapId}", value);
            if (value == 1) {
                CheckPveNewMapRedpoint();
            }
        }

        private void CheckPveEmptyDragonSlotRedpoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyDragonSlot, 0);
            if (RoleActivityClanPveData == null) return;
            var dragonSlots = RoleActivityClanPveData.DragonSlots;
            if (dragonSlots == null) return;
            if (MyGuild == null) return;
            var pveModel = MyGuild.ClanPveModel;
            if (pveModel == null) return;

            int mainValue = 0;
            var curDragonSlotCount = pveModel.DragonListCount;
            for (int i = 0; i < dragonSlots.Count; ++i) {
                var slot = dragonSlots[i];
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyDragonSlot, 0, -1, i + 1);
                if (i < curDragonSlotCount && slot != null && slot.DragonId == 0) {
                    mainValue = 1;
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyDragonSlot, 1, -1, i + 1);
                }
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyDragonSlot, mainValue);
        }

        private void CheckPveEmptyRelicRedpoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyRelic, 0);
            if (RoleActivityClanPveData == null) return;
            var dragonSlots = RoleActivityClanPveData.DragonSlots;
            if (dragonSlots == null) return;
            if (MyGuild == null) return;
            var pveModel = MyGuild.ClanPveModel;
            if (pveModel == null) return;

            int mainValue = 0;
            var curDragonSlotCount = pveModel.DragonListCount;
            var posDic = GetAndCreatePveRelicPosDic();
            foreach (var kv in posDic) {
                var slotIndex = kv.Key;
                var slots = kv.Value;
                int typeValue = 0;
                if (slotIndex > curDragonSlotCount) continue;

                var dragonId = 0;
                if(slotIndex - 1 < dragonSlots.Count) {
                    var dragonSlot = dragonSlots[slotIndex - 1];
                    if(dragonSlot != null) {
                        dragonId = dragonSlot.DragonId;
                    }
                }

                int canUseRelicCount = 0;
                if (slotIndex - 1 < dragonSlots.Count) {
                    var slot = dragonSlots[slotIndex - 1];
                    if(slot != null && slot.DragonId != 0) {
                        var relicList = GetPveRelicList(slot.DragonId);
                        for (int i = 0; i < relicList.Count; ++i) {
                            var relicModel = relicList[i];
                            if (relicModel.Unlock && relicModel.DragonID == 0) {
                                canUseRelicCount = 1;
                                break;
                            }
                        }
                    }
                }
                
                if (canUseRelicCount > 0 && slots != null) {
                    for (int i = 0; i < slots.Count; ++i) {
                        var slot = slots[i];
                        int subType = 0;
                        if (dragonId != 0 && slot.Unlock && slot.RelicModel == null) {
                            mainValue = 1;
                            typeValue = 1;
                            subType = 1;
                        }
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyRelic, subType, slot.Position, slotIndex);
                    }
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyRelic, typeValue, -1, dragonId);
            }

            RedPointDataManager.GetInstance().SetValue(ERedPointId.GuildPveEmptyRelic, mainValue);
        }

        public bool GetCloolectItemIsPass(int mapId, int areaId, int pointId) {
            if(MyGuild != null && MyGuild.ClanPveModel != null) {
                var mapModel = MyGuild.ClanPveModel.GetPveMapModel(mapId);
                if(mapModel != null) {
                    var areaModel = mapModel.GetPveAreaModel(areaId);
                    if(areaModel != null) {
                        return areaModel.GetCollectItemIsPass(pointId);
                    }
                }
            }

            return false;
        }

        public EActivityStatus GetPveActivityStatus() {
            if (MyGuild != null && MyGuild.ClanPveModel != null && MyGuild.ClanPveModel.ActivityModel != null) {
                return MyGuild.ClanPveModel.ActivityModel.Status;
            }
            return EActivityStatus.Close;
        }

        public void OpenDragonList(Action action) {
            bool openListPanel = true;
            if (Instance.RoleActivityClanPveData != null && Instance.RoleActivityClanPveData.DragonSlots != null) {
                foreach (var item in Instance.RoleActivityClanPveData.DragonSlots) {
                    if (item != null && item.DragonId != 0) {
                        openListPanel = false;
                        break;
                    }
                }
            }
            if (openListPanel) {
                var controller = HotFix_Project.UI.UIManager.Instance.OpenUI<UIGuildPveDragonListPanelController>();
                (controller as UIGuildPveDragonListPanelController)?.SetCloseCallBack(action);
            }
            else {
                action?.Invoke();
            }
        }

        private bool CheckPveActivity() {
            var activityId = PlayerDataManager.Instance.RoleClanData?.ClanPveActivityId ?? 0;
            var activity = ActivityDataManager.Instance.GetActivity(activityId);
            return activity?.IsOpen ?? false; 
        }

        public void SetPveAreaMaxDamage(BattleClanPveInfo battleInfo, long maxHurt) {
            var clanPveModel = MyGuild?.ClanPveModel?? null;
            if(clanPveModel != null) {
                var mapModel = clanPveModel.GetPveMapModel(battleInfo.MapId);
                if (mapModel != null) {
                    var areaModel = mapModel.GetPveAreaModel(battleInfo.AreaId);
                    areaModel?.SetMaxDamage(maxHurt);
                }
            }
        }

        public int GetPveGuideState() {
            return PlayerDataManager.Instance.GetSaveDataInt($"GuildPveGuideState", 0);
        }

        public void SetPveGuideState() {
            PlayerDataManager.Instance.SaveData($"GuildPveGuideState", 1);
        }

        #region 缓存上一次历史排行

        private const int StatLastHistoryRankCount = 5; //统计上一次历史排行前5名
        private List<long> _lastHistoryRankClanIdList = null;
        public IReadOnlyList<long> LastHistoryRankClanIdList {
            get {
                if (_lastHistoryRankClanIdList == null) {
                    _lastHistoryRankClanIdList = new List<long>(StatLastHistoryRankCount);
                }
                return _lastHistoryRankClanIdList;
            }
        }
        private void UpdateLastHistoryRankClanCache() {
            if (_lastHistoryRankClanIdList == null) {
                _lastHistoryRankClanIdList = new List<long>(StatLastHistoryRankCount);
            }
            else {
                _lastHistoryRankClanIdList.Clear();
            }
            if (_clanPveHistoryRank == null) return;
            int currActivityId = 0;
            if (MyGuild != null && MyGuild.ClanPveModel != null) {
                currActivityId = MyGuild.ClanPveModel.ActivityId;
            }
            var rankKeyList = _clanPveHistoryRank.Keys;
            if (rankKeyList == null || rankKeyList.Count <= 0) return;
            int lastActivityId = 0;
            foreach (var key in rankKeyList) {
                if (currActivityId > 0 && key == currActivityId) {//只取上一次的活动排行数据
                    continue;
                }
                lastActivityId = Math.Max(key, lastActivityId);//取最大的活动ID，即上一次活动ID
            }
            if (_clanPveHistoryRank.TryGetValue(lastActivityId, out var rankItem)) {
                if (rankItem == null || rankItem.RankList == null) {
                    return;
                }
                for (int i = 0; i < rankItem.RankList.Count; i++) {
                    if (i >= StatLastHistoryRankCount) {
                        break;
                    }
                    _lastHistoryRankClanIdList.Add(rankItem.RankList[i].ClanId);
                }
            }
        }

        #endregion 缓存上一次历史排行
        #endregion

        #region SendMsg
        /// <summary>
        /// 拉取公会战信息
        /// </summary>
        public void SendClanPveDataReq() {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }

            var activityId = PlayerDataManager.Instance.RoleClanData.ClanPveActivityId;
            var clanId = GetInstance().MyGuild?.GuildId ?? 0;
            SendPkgUtility.C2S_ClanPveDataReq((long)clanId, activityId);
        }

        /// <summary>
        /// 拉取公会战一级地图信息
        /// </summary>
        public void SendClanPveMapInfoReq(long guildId, int activityId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveMapInfoReq(guildId, activityId);
        }

        /// <summary>
        /// 拉取公会战二级地图信息
        /// </summary>
        public void SendClanPveAreaInfoReq(long guildId, int activityId, int mapId, int areaId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveAreaInfoReq(guildId, activityId, mapId, areaId);
        }

        /// <summary>
        /// 拉取公会战元素龙信息
        /// </summary>
        public void SendClanPveDragonInfoReq(bool checkCD = true) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            if (checkCD) {
                if (TimeManager.Instance.GetServerTimeSeconds() < _nextDragonUpdateTime) {
                    return;
                }
                _nextDragonUpdateTime = TimeManager.Instance.GetServerTimeSeconds() + 1;
            }
            var activityId = PlayerDataManager.Instance.RoleClanData.ClanPveActivityId;
            var clanId = GetInstance().MyGuild?.GuildId ?? 0;
            SendPkgUtility.C2S_ClanPveDragonInfoReq((long)clanId, activityId);
        }

        /// <summary>
        /// 选择公会战元素龙
        /// </summary>
        public void SendClanPveDragonChooseReq(long guildId, int activityId, IReadOnlyList<int> dragonList) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveDragonChooseReq(guildId, activityId, dragonList);
        }

        /// <summary>
        /// 装配公会战元素龙祝福
        /// </summary>
        public void SendClanPveDragonRelicChooseReq(long guildId, int activityId, int dragonId, IReadOnlyList<int> relicList) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveDragonRelicChooseReq(guildId, activityId, dragonId, relicList);
        }

        /// <summary>
        /// 拉取公会战科技树信息
        /// </summary>
        public void SendClanPveGrowInfoReq(int activityId, long clanId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveGrowInfoReq(activityId, clanId);
        }

        /// <summary>
        /// 升级公会战科技树节点
        /// </summary>
        public void SendClanPveGrowLevelUpReq(int activityId, long clanId, int growId, int nextLv) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveGrowLevelUpReq(activityId, clanId, growId, nextLv);
        }

        /// <summary>
        /// 发送事件节点事件完成
        /// </summary>
        public void SendClanPveEventReq(int activityId, long clanId, int mapId, int areaId, int eventId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveEventReq(activityId, clanId, mapId, areaId, eventId);
        }

        /// <summary>
        /// 发送采集节点开始采集
        /// </summary>
        public void SendClanPveCollectStartReq(int activityId, long clanId, int mapId, int areaId, int collectId,
            List<int> dragonList) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveCollectStartReq(activityId, clanId, mapId, areaId, collectId, dragonList);
        }

        /// <summary>
        /// 发送采集节点结束采集
        /// </summary>
        public void SendClanPveCollectEndedReq(int activityId, long clanId, int mapId, int areaId, int collectId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveCollectEndedReq(activityId, clanId, mapId, areaId, collectId);
        }

        /// <summary>
        /// 发送拉取历史赛季信息
        /// </summary>
        public void SendClanPveHistoryReq() {
            SendPkgUtility.C2S_ClanPveHistoryReq();
        }

        /// <summary>
        /// 公会小队信息
        /// </summary>
        public void SendClanPveGroupInfoReq() {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            var activityId = PlayerDataManager.Instance.RoleClanData.ClanPveActivityId;
            var clanId = GetInstance().MyGuild?.GuildId ?? 0;
            SendPkgUtility.C2S_CSClanPveGroupInfoReq((long)clanId, activityId);
        }

        /// <summary>
        /// 公会战鼓舞
        /// </summary>
        public void SendClanPveInspireReq(int inspireId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            var activityId = PlayerDataManager.Instance.RoleClanData.ClanPveActivityId;
            var clanId = MyGuild?.GuildId ?? 0;
            SendPkgUtility.C2S_ClanPveInspireReq((long)clanId, activityId, inspireId);
        }

        /// <summary>
        /// 公会战留言
        /// </summary>
        public void SendClanPveMessageReq(long clanId, int activityId, string message) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveMessageReq(clanId, activityId, message);
        }

        /// <summary>
        /// 获取公会战所有留言
        /// </summary>
        public void SendClanPveAllMessageReq(long clanId, int activityId) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_ClanPveAllMessageReq(clanId, activityId);
        }

        /// <summary>
        /// 公会战扫荡
        /// </summary>
        /// <param name="param">参数（公会战：幻化ID、公会ID、地图ID、区域ID）[数组]</param>
        public void SendClanPveBattleClearUp(int chaperId, int times, List<long> param) {
            if (!CheckPveActivity()) {
                DBug.Log("【GuildDataManager】 CheckPveActivity 活动暂未开启");
                return;
            }
            SendPkgUtility.C2S_BattleClearUp(chaperId, times, param: param);
        }
        #endregion

        #region Response

        /// <summary>
        /// 公会战信息
        /// </summary>
        private void OnClanPveDataNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanPveDataNotify != null) {
                    var guildId = (ulong)pkg.ClanPveDataNotify.ClanId;
                    var activityId = pkg.ClanPveDataNotify.ActivityId;
                    var pveData = pkg.ClanPveDataNotify.PveData;

                    if (MyGuild != null && MyGuild.GuildId == guildId) {
                        MyGuild.UpdateClanPveData(activityId, pveData);
                        CheckPveNewMapRedpoint();
                        CheckPveEmptyDragonSlotRedpoint();
                        CheckPveEmptyRelicRedpoint();
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveMapInfoNotify, pkg.Head.Ecode);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveAreaInfoNotify, pkg.Head.Ecode);
                }
            }
        }

        /// <summary>
        /// 公会战一级地图信息
        /// </summary>
        private void OnClanPveMapInfoNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanPveMapInfoNotify != null) {
                    var guildId = (ulong)pkg.ClanPveMapInfoNotify.ClanId;
                    var activityId = pkg.ClanPveMapInfoNotify.ActivityId;
                    var mapData = pkg.ClanPveMapInfoNotify.MapData;

                    if (MyGuild != null && MyGuild.GuildId == guildId) {
                        MyGuild.UpdateClanMapData(mapData);
                        CheckPveNewMapRedpoint();
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveMapInfoNotify, pkg.Head.Ecode);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveAreaInfoNotify, pkg.Head.Ecode);
                }
            }
        }

        /// <summary>
        /// 公会战二级地图信息
        /// </summary>
        private void OnClanPveAreaInfoNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanPveAreaInfoNotify != null) {
                    var guildId = (ulong)pkg.ClanPveAreaInfoNotify.ClanId;
                    var activityId = pkg.ClanPveAreaInfoNotify.ActivityId;
                    var mapId = pkg.ClanPveAreaInfoNotify.MapId;
                    var areaId = pkg.ClanPveAreaInfoNotify.AreaId;
                    var areaData = pkg.ClanPveAreaInfoNotify.AreaData;

                    if (MyGuild != null && MyGuild.GuildId == guildId) {
                        MyGuild.UpdateClanAreaData(mapId, areaId, areaData);
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveAreaInfoNotify, pkg.Head.Ecode);
                }
            }
        }

        /// <summary>
        /// 拉取公会战元素龙信息
        /// </summary>
        private void OnClanPveDragonInfoNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanPveDragonInfoNotify != null) {
                    var guildId = (ulong)pkg.ClanPveDragonInfoNotify.ClanId;
                    var activityId = pkg.ClanPveDragonInfoNotify.ActivityId;
                    var dragons = pkg.ClanPveDragonInfoNotify.Dragons;

                    SetClanPveDragonList(dragons);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveDragonNotify);
                }
            }
        }

        /// <summary>
        /// 选择公会战元素龙
        /// </summary>
        private void OnClanPveDragonChoose(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveDragonChoose);
            }
        }

        /// <summary>
        /// 装配公会战元素龙祝福
        /// </summary>
        private void OnClanPveDragonRelicChoose(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
            }
        }

        /// <summary>
        /// 拉取公会战科技树信息
        /// </summary>
        private void OnClanPveGrowInfoNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveGrowInfoNotify != null) {
                var guildId = (ulong)pkg.ClanPveGrowInfoNotify.ClanId;
                var activityId = pkg.ClanPveGrowInfoNotify.ActivityId;
                if (MyGuild != null && MyGuild.GuildId == guildId && MyGuild.ClanPveModel?.ActivityId == activityId) {
                    MyGuild.ClanPveModel.UpdateGrowData(pkg.ClanPveGrowInfoNotify.Grow);
                    CheckPveEmptyDragonSlotRedpoint();
                    CheckPveEmptyRelicRedpoint();
                }
            }

            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveGrowInfoNotify, pkg.Head.Ecode);
        }

        /// <summary>
        /// 升级公会战科技树节点
        /// </summary>
        private void OnClanPveGrowLevelUp(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveGrowLevelUpS != null) {
                var guildId = (ulong)pkg.ClanPveGrowLevelUpS.ClanId;
                var activityId = pkg.ClanPveGrowLevelUpS.ActivityId;
                var growId = pkg.ClanPveGrowLevelUpS.GrowId;
                var growlv = pkg.ClanPveGrowLevelUpS.Level;
                if (MyGuild != null && MyGuild.GuildId == guildId && MyGuild.ClanPveModel?.ActivityId == activityId) {
                    MyGuild.ClanPveModel.UpdateGrowData(growId, growlv);
                    CheckPveEmptyDragonSlotRedpoint();
                    CheckPveEmptyRelicRedpoint();
                }
            }

            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveGrowLevelUp, pkg.Head.Ecode);
        }

        private void OnClanPveEvent(ServerPkg pkg)
        {
            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveEventFinish, pkg.Head.Ecode);
        }

        /// <summary>
        /// 结束公会战个人采集
        /// </summary>
        private void OnClanPveCollectEnded(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveCollectEndedS != null) {
                var clanItems = pkg.ClanPveCollectEndedS.ClanAwards;
                var personalItems = pkg.ClanPveCollectEndedS.PersonalAwards;
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveCollectEnded, pkg.Head.Ecode, clanItems, personalItems);
            }
        }

        /// <summary>
        /// 更新历史赛季信息
        /// </summary>
        private void OnClanPveHistory(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveHistoryS != null) {
                if (MyGuild != null) {
                    SetPveHistoryRank(pkg.ClanPveHistoryS.List);
                    UpdateLastHistoryRankClanCache();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveHistory);
                }
            }
        }

        /// <summary>
        /// 更新小队信息
        /// </summary>
        private void OnClanPveGroupInfoNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveGroupInfoNotify != null) {
                var guildId = (ulong)pkg.ClanPveGroupInfoNotify.ClanId;
                var activityId = pkg.ClanPveGroupInfoNotify.ActivityId;
                if (MyGuild != null && MyGuild.GuildId == guildId && MyGuild.ClanPveModel?.ActivityId == activityId) {
                    MyGuild.ClanPveModel.UpdateGroupData(pkg.ClanPveGroupInfoNotify.Groups);
                    foreach (var group in pkg.ClanPveGroupInfoNotify.Groups) {
                        MyGuild.UpdateMemberGroupId(group.Key, group.Value);
                    }
                }
            }

            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveGroupInfoNotify, pkg.Head.Ecode);
            CheckPveTeamCollectBuffRedPoint();
        }

        /// <summary>
        /// 功能：在创建、申请、审核、退出、设置采集加成点位等操作时小队更新某一个小队信息
        /// </summary>
        private void OnClanPveGroupOneInfoNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveGroupOneInfoNotify != null) {
                var guildId = (ulong)pkg.ClanPveGroupOneInfoNotify.ClanId;
                var activityId = pkg.ClanPveGroupOneInfoNotify.ActivityId;
                if (MyGuild != null && MyGuild.GuildId == guildId && MyGuild.ClanPveModel?.ActivityId == activityId) {
                    var myGroupId = MyGuild.ClanPveModel.GetMyPveGroupId();
                    MyGuild.ClanPveModel.UpdateOneGroupData(pkg.ClanPveGroupOneInfoNotify.GroupId,
                        pkg.ClanPveGroupOneInfoNotify.GroupInfo);
                    MyGuild.UpdateMemberGroupId(pkg.ClanPveGroupOneInfoNotify.GroupId, pkg.ClanPveGroupOneInfoNotify.GroupInfo);
                    if (myGroupId == pkg.ClanPveGroupOneInfoNotify.GroupId) {
                        CheckPveTeamCollectBuffRedPoint();
                    }
                }
            }

            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveGroupOneInfoNotify, pkg.Head.Ecode);
        }

        /// <summary>
        /// 在退出（可能）、解散等操作时，同步下发删除小队
        /// </summary>
        private void OnClanPveGroupDeleteNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveGroupDeleteNotify != null) {
                var guildId = (ulong)pkg.ClanPveGroupDeleteNotify.ClanId;
                var activityId = pkg.ClanPveGroupDeleteNotify.ActivityId;
                if (MyGuild != null && MyGuild.GuildId == guildId && MyGuild.ClanPveModel?.ActivityId == activityId) {
                    var myGroupId = MyGuild.ClanPveModel.GetMyPveGroupId();
                    MyGuild.ClanPveModel.DeleteOneGroupData(pkg.ClanPveGroupDeleteNotify.GroupId);
                    MyGuild.UpdateMemberGroupId(pkg.ClanPveGroupDeleteNotify.GroupId, null);
                    if (myGroupId == pkg.ClanPveGroupDeleteNotify.GroupId) {
                        CheckPveTeamCollectBuffRedPoint();
                    }
                }
            }

            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveGroupDeleteNotify, pkg.Head.Ecode);
        }

        /// <summary>
        /// 设置采集加成点位
        /// </summary>
        private void OnClanPveGroupSetBuff(ServerPkg pkg) {
            if (pkg.Head.Ecode != CSErrorCode.KCserrorNone) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveGroupSetBuffFail);
            }
        }

        /// <summary>
        /// 公会战限时Buff更新
        /// </summary>
        private void OnClanPveLimitBuffNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanPveTimeLimitBuffNotify != null) {
                    var buffs = pkg.ClanPveTimeLimitBuffNotify.Buffs;
                    MyGuild?.UpdateClanPveTimeLimitBuff(buffs);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanAttrsChange);
                }
            }
        }

        /// <summary>
        /// 公会战鼓舞
        /// </summary>
        private void OnClanPveInspire(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPveInspire);
            }
        }

        /// <summary>
        /// 公会战留言
        /// </summary>
        private void OnClanPveMessage(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveMessageS != null) {
                var clanId = pkg.ClanPveMessageS.ClanId;
                var activityId = pkg.ClanPveMessageS.ActivityId;
                var message = pkg.ClanPveMessageS.Message;
                if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                    MyGuild?.UpdatePveMessage(activityId, message);
                }
            }
        }

        /// <summary>
        /// 获取公会战所有留言
        /// </summary>
        private void OnClanPveAllMessage(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPveAllMessageS != null) {
                var clanId = pkg.ClanPveAllMessageS.ClanId;
                var activityId = pkg.ClanPveAllMessageS.ActivityId;
                var messages = pkg.ClanPveAllMessageS.List;

                if (MyGuild != null && MyGuild.GuildId == (ulong)clanId) {
                    MyGuild?.SetPveMessage(activityId, messages);
                }
            }
        }

        /// <summary>
        /// 获取公会战所有留言
        /// </summary>
        private void OnClanPvePersonalScoreNotify(ServerPkg pkg)
        {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone && pkg.ClanPvePersonalScoreNotify != null)
            {
                var pveModel = MyGuild.MyModel?.Pve;
                if (pveModel != null)
                {
                    pveModel.Score = pkg.ClanPvePersonalScoreNotify.Score;
                }
                
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClanPvePersonalScoreUpdate);
            }
        }

        #endregion

        #region redpoint

        public void CheckPveTeamCollectBuffRedPoint() {
            try {
                RedPointDataManager.GetInstance().SetValue(ERedPointId.PveTeamCollectBuff, 0);
                if (MyGuild == null) return;
                if (MyGuild.ClanPveModel == null) return;

                var showRed = 0;
                var grouModel = MyGuild.ClanPveModel?.GetMyPveGroupModel();
                if (grouModel != null) {
                    showRed = grouModel.HasSetBuffInfo() ? 0 : 1;
                }

                RedPointDataManager.GetInstance().SetValue(ERedPointId.PveTeamCollectBuff, showRed);
            }
            catch (Exception ex) {
                DBug.LogError("【GuildDataManager】 CheckPveTeamCollectBuffRedPoint" + ex.Message);
            }
        }

        #endregion
    }
}