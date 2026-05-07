using Datap;
using Google.Protobuf;
using Google.Protobuf.Collections;
using HotFix_Project.Table;
using HotFix_Project.UI;
using System.Collections.Generic;

namespace HotFix_Project.Model {
    public class ClanPveMessageModel : RoleBriefInfoModel, IGuildRecord {
        private ClanPveMessage _message = null;

        public long Time => _message != null ? _message.Timestamp : 0;

        public ClanPveMessageModel(ClanPveMessage message) : base((ulong)message.Author) {
            _message = message;
        }

        public string GetRecordContent() {
            string content = "<color=#AA7308>" + Name + ":</color>";
            if(_message != null && _message.Content != null) {
                content += _message.Content.ToStringUtf8();
            }
            return content;
        }
    }

    public class ClanPveModel {
        public int ActivityId { get; private set; } // 活动ID
        public int ActivityTemplateId {
            get {
                int id = 0;
                var activityModel = ActivityModel;
                if (activityModel != null) {
                    id = activityModel.TemplateId;
                }

                return id;
            }
        }
        public ActivityModel ActivityModel {
            get {
                return ActivityDataManager.Instance.GetActivity(ActivityId);
            }
        }
        public bool Unlocked { get; private set; } // 公会相关要求是否解锁服务器判断-是否通关xx层公会boss 
        public bool ActivityUnlocked {
            get {
                bool unlocked = false;
                if(ActivityModel != null) {
                    unlocked = ActivityModel.IsOpen;
                }

                return unlocked;
            }
        }
        public int GroupCnt { get; private set; }  // 小队索引（生成ID用）

        Dictionary<int, ClanPveMapModel> _pveMapDic = new Dictionary<int, ClanPveMapModel>(); // 一级地图数据
        Dictionary<int, long> _timeLimitBuffDic = new Dictionary<int, long>(); // 限时buff
        private ClanPveGrowInfoModel _growModel; // 科技树
        private ClanPveHistoryModel _historyModel;// 历史赛季信息
        private List<ClanPveMessageModel> _pveMessages = new List<ClanPveMessageModel>();
        private Dictionary<int, IReadOnlyList<IRelicPosModel>> _relicPosDic = new Dictionary<int, IReadOnlyList<IRelicPosModel>>();

        public int InitDragonEnergy => _miscTable == null ? 0 : _miscTable.InitDragonEnergy;
        public int DrgonEnergyLimit => _miscTable == null ? 0 : _miscTable.DrgonEnergyLimit;
        public int GroupCreateLiveness => _miscTable == null ? 0 : _miscTable.GroupCreateLiveness;
        public int CollectGroupAddition => _miscTable?.CollectGroupAddition ?? default;
        public int[][] CollectDragonStar => _miscTable?.CollectDragonStar ?? default;
        public int[][] CollectDragonQuality => _miscTable?.CollectDragonQuality ?? default;
        public List<int> DragonEnergyExchange => _miscTable?.DragonEnergyExchange ?? default;
        public int WorldPersonalRankMailPool => _miscTable?.WorldPersonalRankMailPool ?? default;

        public int DragonListCount { 
            get {
                int count = 0;
                if(_miscTable != null) {
                    count += _miscTable.InitDragonCount;
                }
                if(_growModel != null) {
                    count += (int)_growModel.GetBuffValue(EClanPveBuffType.ClanPveBuffTypeDragonCount);
                }

                return count;
            }
        }

        private ClanPve_Misc _miscTable;

        public ClanPveAllGroupModel AllGroupModel { get; private set; }


        public ClanPveModel() {
            
        }

        public void UpdateData(int activityId, ClanPveData clanPveData) {
            if(this.ActivityId != activityId) {
                _pveMapDic.Clear();
            }
            this.ActivityId = activityId;
            Unlocked = clanPveData.Unlocked;
            var miscTables = TableManager.GetInstance().GetTable<ClanPve_Misc>();
            foreach (var item in miscTables) {
                if(item.ActivityID == ActivityTemplateId) {
                    _miscTable = item;
                }
            }

            #region 一级地图
            UpdataMapData(clanPveData.PveMap);
            #endregion

            #region 历史赛季

            UpdateHistoryData(clanPveData?.History);

            #endregion

            #region 成长

            UpdateGrowData(clanPveData?.Grow);

            #endregion
        }

        public void UpdataMapData(MapField<int, global::Datap.ClanPveMapData> pveMap) {
            List<int> nextOpenNode = new List<int>();
            bool unlockEndedNode = true;

            if(pveMap != null) {
                foreach (var kv in pveMap) {
                    var mapId = kv.Key;
                    var mapData = kv.Value;
                    if (!_pveMapDic.TryGetValue(mapId, out var mapModel)) {
                        mapModel = new ClanPveMapModel(mapId, ActivityId);
                        _pveMapDic.Add(mapId, mapModel);
                    }
                    mapModel?.UpdateMapData(mapData);
                    var neighbor = mapModel.Neighbor;
                    foreach (var id in neighbor) {
                        if (!nextOpenNode.Contains(id) && mapModel.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusDone) {
                            nextOpenNode.Add(id);
                        }
                    }
                    if (mapModel.ClanPveNodeStatus != ClanPveNodeStatus.KClanPveNodeStatusDone) {
                        unlockEndedNode = false;
                    }
                }
            }
            
            //初始化服务器未下发的数据
            var mapConfigDic = GetMapConfigs(ActivityTemplateId);
            foreach (var kv in mapConfigDic) {
                var mapId = kv.Key;
                if (!_pveMapDic.TryGetValue(mapId, out var mapModel)) {
                    mapModel = new ClanPveMapModel(mapId, ActivityId);
                    mapModel.InitAreaData();
                    if (mapModel.ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeStart) {
                        if (mapModel.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusNone) {
                            mapModel.SetNodeStatus(ClanPveNodeStatus.KClanPveNodeStatusOpen);
                            unlockEndedNode = false;
                        }
                    }
                    else if (mapModel.ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeEnded) {
                        if (mapModel.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusNone && unlockEndedNode) {
                            mapModel.SetNodeStatus(ClanPveNodeStatus.KClanPveNodeStatusOpen);
                        }
                    }
                    else {
                        unlockEndedNode = false;
                        for (int i = 0; i < nextOpenNode.Count; ++i) {
                            if (nextOpenNode[i] == mapId) {
                                mapModel.SetNodeStatus(ClanPveNodeStatus.KClanPveNodeStatusOpen);
                                break;
                            }
                        }
                    }
                    DBug.Log("【GuildDataManager】ClanPveModel InitMap mapId " + mapModel.MapId + "\n" + "MapStatus : " + mapModel.ClanPveNodeStatus);
                    _pveMapDic.Add(mapId, mapModel);
                }
            }
        }

        public void UpdataAreaData(int mapId, int areaId, ClanPveAreaData areaData) {
            if(_pveMapDic.TryGetValue(mapId, out var mapModel)) {
                mapModel?.UpdataAreaData(areaId, areaData);
            }
        }

        public void UpdateGrowData(MapField<int, ClanPveGrowInfo> growData)
        {
            if (_growModel == null)
            {
                _growModel = new ClanPveGrowInfoModel(this);
            }
            _growModel.OnRefresh(growData);
        }
        
        public void UpdateGrowData(int growId, int level)
        {
            if (_growModel == null)
            {
                _growModel = new ClanPveGrowInfoModel(this);
            }
            _growModel.OnRefresh(growId, level);
        }
        
        public void UpdateGroupData(MapField<int, ClanPveGroup> groupData)
        {
            if (AllGroupModel == null)
            {
                AllGroupModel = new ClanPveAllGroupModel(ActivityId,_pveMapDic);
            }
            AllGroupModel.OnRefresh(groupData);
        }
        
        public void DeleteOneGroupData(int groupId)
        {
            if (AllGroupModel == null)
            {
                AllGroupModel = new ClanPveAllGroupModel(ActivityId,_pveMapDic);
            }
            AllGroupModel.DeleteOneGroupData(groupId);
        }
        
        public void UpdateOneGroupData(int groupId,ClanPveGroup data)
        {
            if (AllGroupModel == null)
            {
                AllGroupModel = new ClanPveAllGroupModel(ActivityId,_pveMapDic);
            }
            AllGroupModel.UpdateOneGroupData(groupId,data);
        }

        private void SetupHistoryModel()
        {
            _historyModel = new ClanPveHistoryModel(ActivityId);
        }

        public void UpdateHistoryData(MapField<int, ClanPveHistoryInfo> data)
        {
            if (_historyModel == null)
            {
                SetupHistoryModel();
            }

            _historyModel.OnRefreshPlayerData(data);
        }

        private IReadOnlyDictionary<int, ClanPve_Map> GetMapConfigs(int activityId) {
            var configs = TableManager.GetInstance().GetTable<ClanPve_Map>();
            Dictionary<int, ClanPve_Map> dic = new Dictionary<int, ClanPve_Map>(6); //目前最多6个区域

            foreach (var item in configs) {
                if (item.ActivityID != activityId) continue;
                if (dic.ContainsKey(item.MapID)) continue;

                dic.Add(item.MapID, item);
            }

            return dic;
        }

        public IReadOnlyDictionary<int, ClanPveMapModel> GetPveMapDic() {
            return _pveMapDic;
        }
        
        public ClanPveMapModel GetPveMapModel(int map_id) {
            var mapDic = GetPveMapDic();
            if (mapDic == null) return null;

            if(mapDic.TryGetValue(map_id, out var mapModel))
            {
                return mapModel;
            }

            return null;
        }

        public ClanPveGroupModel GetMyPveGroupModel()
        {
            var groupId = GetPveGroupId((ulong)PlayerDataManager.Instance.UID);
            if (groupId > 0 && AllGroupModel!= null)
            {
                if (AllGroupModel.GroupDataDict.TryGetValue(groupId, out var groupModel))
                {
                    return groupModel;
                }
            }

            return null;
        }

        public int GetPveGroupId(ulong uid) {
            var guildMemberModel= GuildDataManager.Instance.MyGuild?.GetMember(uid);
            if (guildMemberModel != null && guildMemberModel.Pve!=null && guildMemberModel.Pve.GroupId > 0) {
                return guildMemberModel.Pve.GroupId;
            }
            return 0;
        }
        
        public int GetMyPveGroupId() {
            return GetPveGroupId((ulong)PlayerDataManager.Instance.UID);
        }
        
        public ClanPveGrowInfoModel GetPveGrowModel()
        {
            return _growModel;
        }

        public ClanPveHistoryModel GetPveHistoryModel()
        {
            return _historyModel;
        }

        public IReadOnlyList<ClanPveMessageModel> GetPveMessages() {
            return _pveMessages;
        }

        public void SetMessageRoleInfo() {
            RoleBriefInfoDataManager.Instance.UpdateBriefInfo(_pveMessages);
        }

        private void AddToMessageList(ClanPveMessage message) {
            if (message == null) return;

            var messageModel = new ClanPveMessageModel(message);
            _pveMessages.Add(messageModel);
            if(_pveMessages.Count > (int)ClanPveMisc.KClanPveMiscMaxMessage) {
                _pveMessages.RemoveAt(0);
            }
        }

        private void PullPveMessagesRoleBriefInfo() {
            List<long> uids = new List<long>(_pveMessages.Count);
            foreach (var item in _pveMessages) {
                if(!uids.Contains((long)item.Uid)) {
                    uids.Add((long)item.Uid);
                }
            }
            RoleBriefInfoDataManager.Instance.SendSocialBatchInfoReq(uids, (int)EUIEventID.OnClanPveMessage);
        }

        private int SortPveMessageList(ClanPveMessageModel a, ClanPveMessageModel b) {
            if (a.Time == b.Time) return 0;

            return a.Time < b.Time ? -1 : 1;
        }

        public void UpdatePveMessage(ClanPveMessage message) {
            AddToMessageList(message);
            PullPveMessagesRoleBriefInfo();
        }

        public void SetPveMessage(RepeatedField<ClanPveMessage> messages) {
            _pveMessages.Clear();
            foreach (var item in messages) {
                AddToMessageList(item);
            }
            _pveMessages.Sort(SortPveMessageList);
            PullPveMessagesRoleBriefInfo();
        }

        public IReadOnlyDictionary<int, IReadOnlyList<IRelicPosModel>> GetAndCreateSlotDic() {
            var roleClanPveData = GuildDataManager.Instance.RoleActivityClanPveData;
            if(roleClanPveData != null && roleClanPveData.DragonSlots != null) {
                var slots = roleClanPveData.DragonSlots;
                for (int i = 0; i < slots.Count; ++i) {
                    var slot = slots[i];
                    var slotIndex = i + 1;
                    if(!_relicPosDic.TryGetValue(slotIndex, out var posList)) {
                        var relicPosTables = TableManager.GetInstance().GetTable<ClanPve_RelicItem>();
                        var list = new List<ClanPveRelicPosModel>();
                        if (relicPosTables != null) {
                            foreach (var table in relicPosTables) {
                                var posModel = new ClanPveRelicPosModel(i, table, this);
                                list.Add(posModel);
                            }
                            list.Sort(SortPosList);
                        }
                        _relicPosDic.Add(slotIndex, list);
                    }
                }
            }
            return _relicPosDic;
        }

        private int SortPosList(ClanPveRelicPosModel a, ClanPveRelicPosModel b) {
            return a.Position < b.Position ? -1 : 1;
        }
    }
}
