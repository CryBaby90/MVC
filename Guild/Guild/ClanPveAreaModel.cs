using Datap;
using System.Collections;
using System.Collections.Generic;
using HotFix_Project.Table;
using UnityEngine;

namespace HotFix_Project.Model {
    public struct ClanPveMonsterTalentData {
        public string Name;
        public string Desc;
        public string Icon;
        public int Level;
        public bool IsGrowTreePress;
    }

    public class ClanPveAreaModel {
        #region 区域数据
        public int AreaId { get; private set; } // 区域ID
        public int MapId { get; private set; } // 地图ID
        private ClanPveNodeStatus _clanPveNodeStatus = ClanPveNodeStatus.KClanPveNodeStatusDone;
        //区域状态
        public ClanPveNodeStatus ClanPveNodeStatus {
            get {
                if (_clanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusNone) {
                    bool unlock = false;
                    if (_areaTable.PreAreas != null && _areaTable.PreAreas.Count > 0) {
                        foreach (var id in _areaTable.PreAreas) {
                            var area = GuildDataManager.Instance.GetPveAreaModel(MapId, id);
                            if (area != null) {
                                if (area.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusDone) {
                                    unlock = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (!unlock && _areaTable.UnlockItems != null && _areaTable.UnlockItems.Length > 0) {
                        for (int i = 0; i < _areaTable.UnlockItems.Length; ++i) {
                            var itemId = _areaTable.UnlockItems[i][0];
                            var itemCount = _areaTable.UnlockItems[i][1];

                            var myGuild = GuildDataManager.Instance.MyGuild;
                            if (myGuild != null && myGuild.GetItem(itemId, out var item)) {
                                if (item.Num >= itemCount) {
                                    unlock = true;
                                }
                            }
                        }
                    }
                    if (unlock) {
                        SetStatus(ClanPveNodeStatus.KClanPveNodeStatusOpen);
                    }
                }

                return _clanPveNodeStatus;
            }
        }
        #endregion

        #region 战斗区域
        public long DmgAccum { get; private set; } //伤害累计
        public long MyMaxDmg {
            get {
                long dmg = 0;
                if (_fightTable != null && GuildDataManager.Instance.RoleActivityClanPveData != null) {
                    var roleData = GuildDataManager.Instance.RoleActivityClanPveData;
                    if (roleData.Chapters != null && roleData.Chapters.TryGetValue(_fightTable.ID, out var chpaterData)) {
                        dmg = chpaterData.MaxPassDmg;
                    }
                }
                return dmg;
            }
        }
        Dictionary<long, long> _relayWaitForSettleDic = new Dictionary<long, long>(); // 等待结算的relayID

        public string FightChapterName => _fightTable == null ? string.Empty : LocalizationManager.GetTranslation(_fightTable.ChapterName);
        public long MonsterMaxHp => _fightTable == null ? 0 : (long)_fightTable.Hp;
        public long MonsterBossCurHp => (MonsterMaxHp - DmgAccum) < 0 ? 0 : MonsterMaxHp - DmgAccum;
        public string FightBgPath => _fightTable == null ? string.Empty : _fightTable.Bg_path;
        public string MonsterPath => _fightTable == null ? string.Empty : _fightTable.MonsterPath;
        public float MonsterScale => _fightTable == null ? 1 : _fightTable.MosterScale;
        public int FightChapterId => _fightTable == null ? 1 : _fightTable.ChapterID;
        public int EnergyCost => _fightTable == null ? 0 : _fightTable.Cost;
        public Vector3 FightRTCameraPosGap => (_fightTable != null && _fightTable.CameraPosGap != null && _fightTable.CameraPosGap.Count >= 3) ? new Vector3(_fightTable.CameraPosGap[0], _fightTable.CameraPosGap[1], _fightTable.CameraPosGap[1]) : new Vector3(0, 0, 0);
        private ClanPve_Fight _fightTable;
        #endregion

        #region 事件区域
        Dictionary<int, long> _eventDonePlayerDic = new Dictionary<int, long>(); //完成事件的人
        public bool EventAwarded { get; private set; } // 事件是否奖励过
        #endregion

        #region 采集区域
        Dictionary<int, ClanPveAreaCollectPointModel> _pveAreaCollectPointDic = new Dictionary<int, ClanPveAreaCollectPointModel>(); // 采集点位信息
        public bool CollectAwarded { get; private set; } // 采集是否发放过完成奖励
        #endregion

        #region 表数据
        public int NodePos => _areaTable == null ? 0 : _areaTable.NodePos;
        public int ContentId => _areaTable?.ContentID ?? default;
        public EClanPveNodeType ClanPveNodeType => _areaTable == null ? EClanPveNodeType.ClanPveNodeTypeNone : _areaTable.NodeType;
        public EClanPveAreaType ClanPveAreaType => _areaTable == null ? EClanPveAreaType.ClanPveAreaTypeNone : _areaTable.AreaType;
        public List<int> PreAreas => _areaTable == null ? null : _areaTable.PreAreas;
        public int[][] UnlockItems => _areaTable == null ? null : _areaTable.UnlockItems;

        public string StageIcon => _areaTable?.StageIcon; //地台上的icon资源
        public string MapStage => _areaTable?.MapStage;

        private ClanPve_Area _areaTable;
        #endregion

        public readonly int ActivityId;

        public ClanPveAreaModel(int activityId, int areaId, int mapId) {
            ActivityId = activityId;
            this.AreaId = areaId;
            this.MapId = mapId;

            var tables = TableManager.GetInstance().GetTable<ClanPve_Area>();
            foreach (var item in tables) {
                if (item.AreaID == areaId && item.MapID == mapId) {
                    _areaTable = item;
                    break;
                }
            }

            InitSubTable();
        }

        private void InitSubTable() {
            if (_areaTable == null) return;

            if (ClanPveAreaType == EClanPveAreaType.ClanPveAreaTypeFight) {
                _fightTable = TableManager.GetInstance().GetTableItem<ClanPve_Fight>(_areaTable.ContentID);
            }
            else if (ClanPveAreaType == EClanPveAreaType.ClanPveAreaTypeEvent) {

            }
            else if (ClanPveAreaType == EClanPveAreaType.ClanPveAreaTypeCollect) {

            }
        }

        public void InitData() {
            if (ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeStart) {
                _clanPveNodeStatus = ClanPveNodeStatus.KClanPveNodeStatusOpen;
            }
            else {
                if (_areaTable.PreAreas == null || _areaTable.PreAreas.Count <= 0) {
                    _clanPveNodeStatus = ClanPveNodeStatus.KClanPveNodeStatusOpen;
                }
                else {
                    _clanPveNodeStatus = ClanPveNodeStatus.KClanPveNodeStatusNone;
                }
            }
        }

        public void SetMaxDamage(long damage) {
            if (_fightTable != null && GuildDataManager.Instance.RoleActivityClanPveData != null) {
                var roleData = GuildDataManager.Instance.RoleActivityClanPveData;
                if (roleData.Chapters != null) {
                    if (!roleData.Chapters.TryGetValue(_fightTable.ID, out var chpaterData)) {
                        chpaterData = new RoleClanPveChapterData();
                        chpaterData.MaxPassDmg = damage;
                        roleData.Chapters.Add(_fightTable.ID, chpaterData);
                    }
                    chpaterData.MaxPassDmg = damage;
                }
            }
        }
        public void SetStatus(ClanPveNodeStatus clanPveNodeStatus) {
            this._clanPveNodeStatus = clanPveNodeStatus;
        }

        public void UpdateAreaData(ClanPveAreaData areaData) {
            _clanPveNodeStatus = areaData.Common.Status;
            DmgAccum = (long)areaData.Fight.DmgAccum;
            foreach (var kv in areaData.Fight.RelayWaitForSettle) {
                if (!_relayWaitForSettleDic.ContainsKey(kv.Key)) {
                    _relayWaitForSettleDic.Add(kv.Key, kv.Value);
                }
            }
            foreach (var kv in areaData.Event.Done) {
                if (!_eventDonePlayerDic.ContainsKey(kv.Key)) {
                    _eventDonePlayerDic.Add(kv.Key, kv.Value);
                }
            }
            EventAwarded = areaData.Event.Awarded;
            foreach (var kv in areaData.Collect.Points) {
                if (!_pveAreaCollectPointDic.TryGetValue(kv.Key, out var pointModel)) {
                    pointModel = new ClanPveAreaCollectPointModel(kv.Key);
                    _pveAreaCollectPointDic.Add(kv.Key, pointModel);
                }
                pointModel?.UpdateData(kv.Value);
            }
            CollectAwarded = areaData.Collect.Awarded;
        }

        public IReadOnlyDictionary<long, long> GetRelayWaitForSettleDic() {
            return this._relayWaitForSettleDic;
        }

        public IReadOnlyDictionary<int, ClanPveAreaCollectPointModel> GetCollectPointDic() {
            return _pveAreaCollectPointDic;
        }

        public bool GetCollectPointModel(int pointId, out ClanPveAreaCollectPointModel pointModel) {
            return _pveAreaCollectPointDic.TryGetValue(pointId, out pointModel);
        }

        public int GetCollectPlotMaxCount() {
            var count = 0;

            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_CollectItem));
            if (tables != null) {
                foreach (var item in tables) {
                    if (!(item is ClanPve_CollectItem table)) {
                        continue;
                    }

                    if (table.CollectID != ContentId) {
                        continue;
                    }

                    if (table.Order.Count < 2) {
                        continue;
                    }

                    var start = table.Order[0];
                    var ended = table.Order[1];
                    count += ended - start + 1;
                }
            }

            return count;
        }

        public int GetCollectPlotDoneCount() {
            var count = 0;

            foreach (var item in _pveAreaCollectPointDic) {
                if (item.Value.Done) {
                    count++;
                }
            }

            return count;
        }

        public bool GetCollectItemTable(int order, out ClanPve_CollectItem value) {
            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_CollectItem));
            if (tables != null) {
                foreach (var item in tables) {
                    if (!(item is ClanPve_CollectItem table)) {
                        continue;
                    }

                    if (table.CollectID != ContentId) {
                        continue;
                    }

                    if (table.Order.Count < 2 || table.Order[0] > order || table.Order[1] < order) {
                        continue;
                    }

                    value = table;
                    return true;
                }
            }

            value = null;
            return false;
        }

        public int GetCollectItemDoneCount() {
            var count = 0;

            foreach (var item in _pveAreaCollectPointDic) {
                if (item.Value.Done) {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 获取采集点位是否采集完毕（待领取状态）
        /// </summary>
        /// <param name="order">采集点Id</param>
        /// <returns>是否完成</returns>
        public bool GetCollectItemIsPass(int order)
        {
            if (!_pveAreaCollectPointDic.TryGetValue(order, out var pointModel))
            {
                return false;
            }

            if (pointModel.Done)
            {
                return false;
            }

            if (!GetCollectItemTable(order, out var pointTable))
            {
                return false;
            }

            return pointModel.GetWorkPass() >= pointTable.Dura;
        }

        public bool GetCollectDragonAddition(out int element, out int sect) {
            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(ContentId);
            if (collectTable != null) {
                //策划说了只配一个，所以这里写死取第一个

                if (collectTable.AdditionElement.Count != 0) {
                    element = (int)collectTable.AdditionElement[0];
                    sect = default;
                    return true;
                }

                if (collectTable.AdditionSect.Count != 0) {
                    sect = (int)collectTable.AdditionSect[0];
                    element = default;
                    return true;
                }
            }

            element = default;
            sect = default;
            return false;
        }

        public float GetCollectDragonAddRate(int quality, int star) {
            var rateQuality = 0f;

            var dragonQuality = GuildDataManager.GetInstance().MyGuild?.ClanPveModel?.CollectDragonQuality;
            if (dragonQuality != null) {
                foreach (var item in dragonQuality) {
                    if (item.Length < 2) {
                        continue;
                    }

                    var limit = item[0];
                    var value = item[1];

                    if (quality == limit) {
                        rateQuality = value / 1000f;
                        break;
                    }
                }
            }

            var rateStar = 0f;

            var dragonStar = GuildDataManager.GetInstance().MyGuild?.ClanPveModel?.CollectDragonStar;
            if (dragonStar != null) {
                foreach (var item in dragonStar) {
                    if (item.Length < 2) {
                        continue;
                    }

                    var limit = item[0];
                    var value = item[1];

                    if (star == limit) {
                        rateStar = value / 1000f;
                        break;
                    }
                }
            }

            return rateQuality * rateStar;
        }

        public IReadOnlyDictionary<int, long> GetEventDonePlayerDic() {
            return _eventDonePlayerDic;
        }

        public bool IsEventTaskPlayerDone() {
            foreach (var item in _eventDonePlayerDic) {
                if (item.Value == PlayerDataManager.Instance.UID) {
                    return true;
                }
            }

            return false;
        }

        public bool GetEventTaskConditionEnough(int eventTaskId) {
            var eventTable = TableManager.GetInstance().GetTableItem<ClanPve_EventTask>(eventTaskId);
            if (eventTable == null) {
                return false;
            }

            if (eventTable.Condition.Length > 0) {
                foreach (var condition in eventTable.Condition) {
                    if (condition.Length >= 2) {
                        var id = condition[0];
                        var aim = condition[1];

                        var conditionTable = TableManager.GetInstance().GetTableItem<Condition_Condition>(id);
                        if (conditionTable != null) {
                            var value = ConditionDataManager.GetCounterValue(id);
                            if (value < aim) {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        public IReadOnlyList<IPropModel> GetFightAwards() {
            List<IPropModel> list = new List<IPropModel>();
            if (_fightTable != null && _fightTable.Awards != null && _fightTable.Awards.Length > 0) {
                foreach (var award in _fightTable.Awards) {
                    PropModel pm = new PropModel(award[0], award[1]);
                    list.Add(pm);
                }
            }

            return list;
        }

        public IReadOnlyList<string> GetAwardDmgList() {
            List<string> list = new List<string>();
            if(_fightTable != null && _fightTable.DmgSection != null && _fightTable.DmgSection.Count > 0) {
                foreach (var item in _fightTable.DmgSection) {
                    list.Add(item.ToFoldString());
                }
            }

            return list;
        }

        public IReadOnlyList<ClanPve_BossBuff> GetBossDebuffList() {
            List<ClanPve_BossBuff> list = new List<ClanPve_BossBuff>();
            if (_fightTable != null && _fightTable.Debuffs != null && _fightTable.Debuffs.Count > 0) {
                for (int i = 0; i < _fightTable.Debuffs.Count; ++i) {
                    var buffConfig = TableManager.GetInstance().GetTableItem<ClanPve_BossBuff>(_fightTable.Debuffs[i]);
                    if (buffConfig != null) {
                        list.Add(buffConfig);
                    }
                }
            }

            return list;
        }

        public IReadOnlyList<ClanPveMonsterTalentData> GetMonsterTalentList() {
            List<ClanPveMonsterTalentData> list = new List<ClanPveMonsterTalentData>();
            if (_fightTable != null &&
                _fightTable.BossSkill != null && _fightTable.BossSkill.Count > 0
                && _fightTable.OriSkillLevel != null && _fightTable.OriSkillLevel.Count > 0) {
                for (int i = 0; i < _fightTable.BossSkill.Count; ++i) {
                    var buffConfig = TableManager.GetInstance().GetTableItem<ClanPve_BossBuff>(_fightTable.BossSkill[i]);
                    if (buffConfig != null) {
                        var data = new ClanPveMonsterTalentData();
                        data.Name = LocalizationManager.GetTranslation(buffConfig.BuffName);
                        data.Icon = buffConfig.Buff_icon;
                        data.IsGrowTreePress = false;
                        var growModel = GuildDataManager.Instance.GetPveGrowModel();
                        int skillLevel = 0;
                        if (i < _fightTable.OriSkillLevel.Count && growModel != null) {
                            var oriLvl = _fightTable.OriSkillLevel[i];
                            data.Level = oriLvl;
                            var curGrowSkill = growModel.GetGrowData(buffConfig.EffetedGrowID);
                            if (curGrowSkill != null) {
                                data.IsGrowTreePress = true;
                                data.Level = oriLvl - curGrowSkill.Lv;
                                skillLevel = curGrowSkill.Lv;
                            }
                            if (data.Level <= 0) {
                                data.Level = 0;
                            }
                        }

                        var paramList = buffConfig.ShowNumber.Split(',');
                        var param = string.Empty;
                        if (skillLevel < paramList.Length) {
                            param = paramList[skillLevel];
                        }
                        data.Desc = ExtensionLocalizationString.Format(LocalizationManager.GetTranslation(buffConfig.Desc), param);
                        list.Add(data);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 能不能组队
        /// </summary>
        /// <returns></returns>
        public bool IsTeamArea() {
            bool team = true;
            var mapModel = GuildDataManager.Instance.GetPveMapModel(MapId);
            if(mapModel != null) {
                if (ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeEnded || mapModel.ClanPveNodeType == EClanPveNodeType.ClanPveNodeTypeEnded) {
                    team = false;
                }
            }

            return team;
        }
    }
}
