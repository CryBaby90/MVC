using Datap;
using System.Collections;
using System.Collections.Generic;
using HotFix_Project.Table;

namespace HotFix_Project.Model {
    public class ClanPveMapModel {
        public int ActivityId { get; private set; } // 活动ID
        public ActivityModel ActivityModel {
            get {
                return ActivityDataManager.Instance.GetActivity(ActivityId);
            }
        }
        public int MapId { get; private set; } // 地图ID
        public ClanPveNodeStatus ClanPveNodeStatus { get; private set; } = ClanPveNodeStatus.KClanPveNodeStatusNone; //地图状态

        #region 表数据
        public EClanPveNodeType ClanPveNodeType => _mapTable == null ? EClanPveNodeType.ClanPveNodeTypeNone : _mapTable.NodeType;
        public string MapBossIcon => _mapTable == null ? string.Empty : _mapTable.MapBossIcon;
        public string MapName => _mapTable == null ? string.Empty : LocalizationManager.GetTranslation(_mapTable.MapName);
        public IReadOnlyList<int> Neighbor => _mapTable == null ? null : _mapTable.Neighbor;
        public string MapBg => _mapTable == null ? string.Empty : _mapTable.MapBg;

        private ClanPve_Map _mapTable;
        #endregion

        Dictionary<int, ClanPveAreaModel> _pveAreaDic = new Dictionary<int, ClanPveAreaModel>(); // 区域数据

        public ClanPveMapModel(int mapId, int activityId) {
            this.ActivityId = activityId;
            this.MapId = mapId;

            int activityTemplateId = 0;
            if(this.ActivityModel != null) {
                activityTemplateId = this.ActivityModel.TemplateId;
            }
            var tables = TableManager.GetInstance().GetTable<ClanPve_Map>();
            foreach (var item in tables) {
                if(item.MapID == mapId && item.ActivityID == activityTemplateId) {
                    _mapTable = item;
                    break;
                }
            }
        }

        public void InitAreaData() {
            ClanPveNodeStatus = ClanPveNodeStatus.KClanPveNodeStatusNone;

            var areaConfigDic = GetAreaConfigs();
            foreach (var kv in areaConfigDic) {
                int areaId = kv.Key;
                var config = kv.Value;
                if (!_pveAreaDic.TryGetValue(areaId, out var areaModel)) {
                    areaModel = new ClanPveAreaModel(ActivityId, areaId, MapId);
                    areaModel.InitData();
                    _pveAreaDic.Add(areaId, areaModel);
                }
                DBug.Log("【GuildDataManager】ClanPveModel AreaData mapId : " + MapId + "\n" + "areaId : " + areaId + "\n" + "Status : " + ClanPveNodeStatus);
            }
        }

        private IReadOnlyDictionary<int, ClanPve_Area> GetAreaConfigs() {
            Dictionary<int, ClanPve_Area> dic = new Dictionary<int, ClanPve_Area>(9); //目前最多9个
            var configs = TableManager.GetInstance().GetTable<ClanPve_Area>();
            foreach (var item in configs) {
                if(item.MapID == MapId) {
                    if (!dic.ContainsKey(item.AreaID)) {
                        dic.Add(item.AreaID, item);
                    }
                }
            }
            return dic;
        } 

        public void SetNodeStatus(ClanPveNodeStatus status) {
            this.ClanPveNodeStatus = status;
        }

        public void UpdateMapData(ClanPveMapData mapData) {
            if(mapData != null && mapData.Areas != null) {
                this.ClanPveNodeStatus = mapData.Status;
                foreach (var kv in mapData.Areas) {
                    var areaId = kv.Key;
                    var areaData = kv.Value;
                    if (!_pveAreaDic.TryGetValue(areaId, out var areaModel)) {
                        areaModel = new ClanPveAreaModel(ActivityId, areaId, MapId);
                        _pveAreaDic.Add(areaId, areaModel);
                    }
                    areaModel?.SetStatus(areaData.Common.Status);
                    areaModel?.UpdateAreaData(areaData);
                }
            }
            
            //初始化服务器未下发的数据
            var areaConfigDic = GetAreaConfigs();
            foreach (var kv in areaConfigDic) {
                int areaId = kv.Key;
                var config = kv.Value;
                if (!_pveAreaDic.TryGetValue(areaId, out var areaModel)) {
                    areaModel = new ClanPveAreaModel(ActivityId, areaId, MapId);
                    areaModel.InitData();
                    bool unlock = true;
                    foreach (var item in config.PreAreas) {
                        if (_pveAreaDic.TryGetValue(item, out var preAreaModel)) {
                            if(preAreaModel.ClanPveNodeStatus != ClanPveNodeStatus.KClanPveNodeStatusDone) {
                                unlock = false;
                            }
                        }
                    }
                    if (unlock) {
                        areaModel.SetStatus(ClanPveNodeStatus.KClanPveNodeStatusOpen);
                    }

                    _pveAreaDic.Add(areaId, areaModel);
                }
            }
        }

        public void UpdataAreaData(int areaId, ClanPveAreaData areaData) {
            if(_pveAreaDic.TryGetValue(areaId, out var areaModel)) {
                areaModel?.UpdateAreaData(areaData);
            }
        }

        public IReadOnlyDictionary<int, ClanPveAreaModel> GetPveAreaDic() {
            return this._pveAreaDic;
        }
        
        public ClanPveAreaModel GetPveAreaModel(int areaId) {
            if (_pveAreaDic == null) return null;

            if(_pveAreaDic.TryGetValue(areaId, out var areaModel))
            {
                return areaModel;
            }

            return null;
        }

        public ClanPveAreaModel GetLastPveAreaModel() {
            ClanPveAreaModel areaModel = null;
            int key = int.MinValue;
            foreach (var kv in _pveAreaDic) {
                if(key < kv.Key) {
                    key = kv.Key;
                    areaModel = kv.Value;
                }
            }
            return areaModel;
        }

        public bool BossKilled() {
            if(this.ClanPveNodeType != EClanPveNodeType.ClanPveNodeTypeEnded) {
                return ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusDone ? true : false;
            }
            else if(this.ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeEnded) { //最后一张地图特殊处理
                foreach (var area in _pveAreaDic.Values) {
                    if(area.ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeStart && area.ClanPveAreaType == EClanPveAreaType.ClanPveAreaTypeFight) {
                        return area.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusDone ? true : false;
                    }
                }
            }

            return false;
        }
    }
}

