using Csp;
using Datap;
using HotFix_Project.Table;
using HotFix_Project.UI;
using I2.Loc;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace HotFix_Project.Model {
    #region Model
    public enum EAirspaceOneLayerStatus {
        Lock,
        Unlock,
        Passed,
    }

    public enum EAirspaceLayerLevel {
        None,
        One,
        Two,
        Three,
        MaxLevel,
    }

    /// <summary>
    /// 每一层的Model
    /// </summary>
    public class AirSpaceOneLayerModel {
        public int ID { get; private set; } //RegionID
        public int Layer { get; private set; }
        public int Star { get; private set; }
        public int TimeCostSeconds { get; private set; }
        public int MaxStar { get; private set; }
        public EAirspaceOneLayerStatus LayerStatus { get; private set; }
        Dictionary<AirSpaceTaskIndex, TaskProcessStatus> _taskStatusDic = new Dictionary<AirSpaceTaskIndex, TaskProcessStatus>();
        public Airspace_Layer LayerConfig { get; private set; }

        public string LayerConfigLevel1Desc => LayerConfig == null ? string.Empty : HotFix_Project.Utility.GameUtility.GetLocalizationText(LayerConfig.Level1Desc, LayerConfig.Level1DescParm);
        public string LayerConfigLevel2Desc => LayerConfig == null ? string.Empty : HotFix_Project.Utility.GameUtility.GetLocalizationText(LayerConfig.Level2Desc, LayerConfig.Level2DescParm);
        public string LayerConfigLevel3Desc => LayerConfig == null ? string.Empty : HotFix_Project.Utility.GameUtility.GetLocalizationText(LayerConfig.Level3Desc, LayerConfig.Level3DescParm);

        public ETaskStatus TotalTaskStatus { get; private set; }

        public AirSpaceOneLayerModel() { }

        public AirSpaceOneLayerModel(int iD, int layer, Airspace_Layer layerConfig) : this() {
            this.ID = iD;
            this.Layer = layer;
            UpdateLayerConfig(layerConfig);
            this._taskStatusDic.Clear();
            if (layerConfig.State1Reward != null && layerConfig.State1Reward.Length > 0) {
                this._taskStatusDic.Add(AirSpaceTaskIndex.KAirSpaceTaskIndexStar1, TaskProcessStatus.InProgress);
            }
            if (layerConfig.State2Reward != null && layerConfig.State2Reward.Length > 0) {
                this._taskStatusDic.Add(AirSpaceTaskIndex.KAirSpaceTaskIndexStar2, TaskProcessStatus.InProgress);
            }
            if (layerConfig.State3Reward != null && layerConfig.State3Reward.Length > 0) {
                this._taskStatusDic.Add(AirSpaceTaskIndex.KAirSpaceTaskIndexStar3, TaskProcessStatus.InProgress);
            }
        }

        public void UpdateLayerConfig(Airspace_Layer layerConfig) {
            this.LayerConfig = layerConfig;
            this.MaxStar = this.LayerConfig.LevelNum * 2;
        }

        public void SetData(RoleBattleAirSpaceOneLayer layer, EAirspaceOneLayerStatus layerStatus) {
            Dictionary<int, TaskProcessStatus> taskStatus = new Dictionary<int, TaskProcessStatus>();
            foreach (var kv in layer.Tasks) {
                taskStatus.Add(kv.Key, kv.Value);
            }
            this.SetData(layer.Star, layer.MinPassTimeOfLastLayer, layerStatus, taskStatus);
        }

        public void SetData(int star, int timeCostSeconds, EAirspaceOneLayerStatus layerStatus, Dictionary<int, TaskProcessStatus> tasks) {
            this.Star = star;
            this.TimeCostSeconds = timeCostSeconds;
            this.LayerStatus = layerStatus;
            UpdateTaskInfo(tasks);
        }

        /// <summary>
        /// 根据当前关卡获取chapterID
        /// </summary>
        /// <param name="level">当前关卡</param>
        /// <returns>ChapterID</returns>
        public int GetChapterId(EAirspaceLayerLevel level) {
            int levelIndex = (int)level - 1;
            if (LayerConfig.ChapterID != null && levelIndex < LayerConfig.ChapterID.Count) {
                return LayerConfig.ChapterID[levelIndex];
            }
            return -1;
        }


        public void UpdateLayerStatus(EAirspaceOneLayerStatus status) {
            this.LayerStatus = status;
        }

        public void UpdateStar(int star) {
            if (star > this.Star)
                this.Star = star;
        }

        public void UpdateCostSeconds(int timeCostSeconds) {
            if (timeCostSeconds > this.TimeCostSeconds) {
                this.TimeCostSeconds = timeCostSeconds;
            }
        }

        public void UpdateTaskInfo(Dictionary<int, TaskProcessStatus> tasks) {
            if (tasks != null) {
                foreach (var kv in tasks) {
                    var index = (AirSpaceTaskIndex)kv.Key;
                    var status = kv.Value;
                    if (_taskStatusDic.ContainsKey(index)) {
                        _taskStatusDic[index] = status;
                    }
                }
            }

            this.TotalTaskStatus = LayerStatus == EAirspaceOneLayerStatus.Lock ? ETaskStatus.Unlock : ETaskStatus.InProgress;
            if (this.TotalTaskStatus != ETaskStatus.Unlock) {
                for (int i = (int)AirSpaceTaskIndex.KAirSpaceTaskIndexStar1; i <= (int)AirSpaceTaskIndex.KAirSpaceTaskIndexStar3; ++i) {
                    if (this._taskStatusDic.TryGetValue((AirSpaceTaskIndex)i, out TaskProcessStatus taskStatus)) {
                        if (taskStatus == TaskProcessStatus.Done) {
                            this.TotalTaskStatus = ETaskStatus.Done;
                            break;
                        }
                        else if (taskStatus == TaskProcessStatus.GotAward) {
                            this.TotalTaskStatus = ETaskStatus.GotAward;
                        }
                        else if (taskStatus == TaskProcessStatus.InProgress) {
                            this.TotalTaskStatus = ETaskStatus.InProgress;
                        }
                    }
                }
            }
        }

        public AirSpaceTaskIndex GetDoneReward() {
            AirSpaceTaskIndex index = AirSpaceTaskIndex.KAirSpaceTaskIndexNone;
            for (int i = (int)AirSpaceTaskIndex.KAirSpaceTaskIndexStar1; i <= (int)AirSpaceTaskIndex.KAirSpaceTaskIndexStar3; ++i) {
                if (this._taskStatusDic.TryGetValue((AirSpaceTaskIndex)i, out TaskProcessStatus taskStatus)) {
                    if (taskStatus == TaskProcessStatus.Done) {
                        index = (AirSpaceTaskIndex)i;
                        break;
                    }
                }
            }

            return index;
        }

        public IReadOnlyDictionary<AirSpaceTaskIndex, TaskProcessStatus> GetTaskStatusDic() {
            return _taskStatusDic;
        }
    }

    /// <summary>
    /// 赛季Model
    /// </summary>
    public class AirSpaceOneSeasonModel {
        Dictionary<int, AirSpaceOneLayerModel> _oneLayerDic = new Dictionary<int, AirSpaceOneLayerModel>();
        Dictionary<int, AirSpaceSquadModel> _squadDic = new Dictionary<int, AirSpaceSquadModel>(); //编队信息

        public int MaxLayer { get; private set; } = 0;
        public int PassedLayer { get; private set; }
        public int CurLayer {
            get {
                var layer = PassedLayer + 1;
                if (layer > MaxLayer) {
                    layer = MaxLayer;
                }

                return layer;
            }
        }
        public int CurLayerIndex {
            get {
                var layerIndex = 0;
                if (_oneLayerDic.TryGetValue(this.CurLayer, out AirSpaceOneLayerModel layerModel)) {
                    layerIndex = layerModel.LayerConfig.LayerIndex;
                }
                return layerIndex;
            }
        }
        public int ActivityID { get; private set; }
        public int SeasonID { get; private set; }
        public bool IsNormalSeason { get; private set; } = true;
        public bool PullPrevSeasonRecord { get; private set; } = false;
        bool _initedDataFromServer = false; //如果false 进入节目时给服务器发送默认编队配置
        public bool InitedDataFromServer {
            get { return _initedDataFromServer; }
            set {
                if (_initedDataFromServer != value) {
                    _initedDataFromServer = value;
                    if (_initedDataFromServer) {
                        AirspaceDataManager.Instance.CheckNewSeasonRedPoint();
                    }
                }
            }
        }
        public bool IsOpen {
            get {
                bool isOpen = false;
                var activityModel = ActivityDataManager.Instance.GetActivity(this.ActivityID);
                if (activityModel != null) {
                    isOpen = activityModel.IsOpen;
                }
                return isOpen;
            }
        }

        public AirSpaceOneSeasonModel() { }

        public AirSpaceOneSeasonModel(int activityID, int seasonID, RoleActivityAirspace spaceOneSeason, Dictionary<int, Airspace_Layer> seasonLayerConfig, bool isNormalSeason) {
            SeasonID = seasonID;
            ActivityID = activityID;
            PassedLayer = 0;
            foreach (var layerConfig in seasonLayerConfig.Values) {
                if (MaxLayer < layerConfig.Layer) {
                    MaxLayer = layerConfig.Layer;
                }
            }

            this.IsNormalSeason = isNormalSeason;
            if (spaceOneSeason != null && spaceOneSeason.Squad != null && spaceOneSeason.Squad.Count > 0) {
                InitedDataFromServer = true;
                PullPrevSeasonRecord = true;
            }
            else {
                InitedDataFromServer = false;
                PullPrevSeasonRecord = false;
            }
            _oneLayerDic.Clear();
            _squadDic.Clear();
            for (int i = 1; i <= AirspaceDataManager.MAXLEVELCOUNT; ++i) {
                AirSpaceSquadModel squadModel = new AirSpaceSquadModel(seasonID, i);
                _squadDic.Add(i, squadModel);
            }
            SetData(spaceOneSeason, seasonLayerConfig);
        }

        public void SetData(RoleActivityAirspace inOneSeasonData, Dictionary<int, Airspace_Layer> seasonLayerConfig) {
            try {
                bool passedLastLayer = true;

                if (inOneSeasonData.Layers != null) {
                    PassedLayer = inOneSeasonData.LayerMaxFinish;
                    if (inOneSeasonData.Squad != null) {
                        foreach (var squad in inOneSeasonData.Squad) {
                            if (_squadDic.TryGetValue(squad.Key, out AirSpaceSquadModel squadmodel)) {
                                squadmodel.SetData(squad.Value);
                            }
                        }
                    }
                }

                foreach (var kv in seasonLayerConfig) {//层信息
                    var layer = kv.Key;
                    var layerConfig = kv.Value;
                    AirSpaceOneLayerModel oneLayerModel = null;
                    EAirspaceOneLayerStatus layerStatus = EAirspaceOneLayerStatus.Lock;
                    if (inOneSeasonData != null && inOneSeasonData.Layers != null && inOneSeasonData.Layers.Count > 0) {
                        if (inOneSeasonData.Layers.TryGetValue(layer, out RoleBattleAirSpaceOneLayer inLayerData)) {
                            layerStatus = inLayerData.Passed > 0 ? EAirspaceOneLayerStatus.Passed : EAirspaceOneLayerStatus.Lock;
                            if (layerStatus == EAirspaceOneLayerStatus.Lock) {
                                layerStatus = passedLastLayer ? EAirspaceOneLayerStatus.Unlock : EAirspaceOneLayerStatus.Lock;
                            }
                            passedLastLayer = layerStatus == EAirspaceOneLayerStatus.Passed ? true : false;

                            if (this._oneLayerDic.TryGetValue(layer, out oneLayerModel)) {
                                oneLayerModel.SetData(inLayerData, layerStatus);
                            }
                            else {
                                oneLayerModel = new AirSpaceOneLayerModel(layerConfig.ID, layerConfig.Layer, layerConfig);
                                oneLayerModel.SetData(inLayerData, layerStatus);
                                this._oneLayerDic.Add(layer, oneLayerModel);
                            }
                            continue;
                        }
                    }

                    //没有服务器数据时候
                    layerStatus = passedLastLayer ? EAirspaceOneLayerStatus.Unlock : EAirspaceOneLayerStatus.Lock;
                    passedLastLayer = layerStatus == EAirspaceOneLayerStatus.Passed ? true : false;

                    if (this._oneLayerDic.TryGetValue(layer, out oneLayerModel)) {
                        oneLayerModel.SetData(0, 0, layerStatus, null);
                    }
                    else {
                        oneLayerModel = new AirSpaceOneLayerModel(layerConfig.ID, layerConfig.Layer, layerConfig);
                        oneLayerModel.SetData(0, 0, layerStatus, null);
                        this._oneLayerDic.Add(layer, oneLayerModel);
                    }
                }
            }
            catch (Exception ex) {
                DBug.LogError("【AirSpaceOneSeasonModel】" + ex.Message);
            }
        }

        public void UpdatePassedLayer(int layer, int star, int timeCostSeconds) {
            var layerModel = GetOneLayerModel(layer);
            layerModel?.UpdateStar(star);
            layerModel?.UpdateCostSeconds(timeCostSeconds);

            if (layer > this.PassedLayer) {
                this.PassedLayer = layer;
                layerModel?.UpdateLayerStatus(EAirspaceOneLayerStatus.Passed);

                layerModel = GetOneLayerModel(layer + 1);
                layerModel?.UpdateLayerStatus(EAirspaceOneLayerStatus.Unlock);
            }
        }

        public void UpdateSquadData(MapField<int, RoleBattleAirSpaceSquad> squads) {
            foreach (var squad in squads) {
                if (_squadDic.TryGetValue(squad.Key, out AirSpaceSquadModel squadmodel)) {
                    squadmodel.SetData(squad.Value);
                }
            }
            if (squads != null) {
                this.InitedDataFromServer = true;
            }
        }

        public void UpdateTaskInfo(int layer, Dictionary<int, TaskProcessStatus> taskStatus) {
            var layerModel = GetOneLayerModel(layer);
            layerModel?.UpdateTaskInfo(taskStatus);
        }

        public IReadOnlyDictionary<int, AirSpaceSquadModel> GetSquads() {
            return this._squadDic;
        }

        /// <summary>
        /// 获取key为dragonId的字典
        /// </summary>
        /// <returns>key: dragonID value: index </returns>
        public IReadOnlyDictionary<int, int> GetSquadsForCultivateEdit(int count = AirspaceDataManager.MAXLEVELCOUNT) {
            var dic = new Dictionary<int, int>();
            foreach (var kv in _squadDic) {
                if (!dic.ContainsKey(kv.Value.DragonId)) {
                    if (kv.Key <= count)
                        dic.Add(kv.Value.DragonId, kv.Key);
                }
            }
            return dic;
        }

        public IReadOnlyDictionary<int, AirSpaceOneLayerModel> GetLayerDic() {
            return this._oneLayerDic;
        }

        public AirSpaceOneLayerModel GetOneLayerModel(int layer) {
            AirSpaceOneLayerModel model;
            _oneLayerDic.TryGetValue(layer, out model);
            return model;
        }

        public AirSpaceOneLayerModel GetOneLayerModelByChapterID(int id) {
            AirSpaceOneLayerModel model = null;
            foreach (var item in _oneLayerDic.Values) {
                for (int i = 0; i < item.LayerConfig.ChapterID.Count; ++i) {
                    var chapterId = item.LayerConfig.ChapterID[i];
                    if (chapterId == id) {
                        model = item;
                        break;
                    }
                }
            }
            return model;
        }

        public IReadOnlyList<AirSpaceOneLayerModel> GetOneLayerModelLists() {
            List<AirSpaceOneLayerModel> list = this._oneLayerDic.Values.ToList();
            list.Sort(SortLayerList);
            return list;
        }

        private int SortLayerList(AirSpaceOneLayerModel a, AirSpaceOneLayerModel b) {
            return a.Layer < b.Layer ? -1 : 1;
        }

        /// <summary>
        /// 获取本赛季最高星数
        /// </summary>
        /// <returns></returns>
        public int GetSeasonStars() {
            int stars = 0;
            foreach (var layer in _oneLayerDic.Values) {
                stars += layer.Star;
            }
            return stars;
        }

        public void PullPrevoiusSeasonRecord() {
            this.PullPrevSeasonRecord = true;
        }
    }

    public enum EAirspaceRelicTagType {
        All,
        Single,
    }

    /// <summary>
    /// 祝福标签
    /// </summary>
    public class AirspaceRelicTagModel {
        public string TagName { get; private set; }
        public string Icon { get; private set; }
        public int ComboCount { get; private set; } = 0;
        public int ComboRate { get; private set; }
        public EAirspaceRelicTagType TagType { get; private set; } = EAirspaceRelicTagType.Single;

        public AirspaceRelicTagModel(string name, string icon, int comboRate, EAirspaceRelicTagType tagType = EAirspaceRelicTagType.Single) {
            this.TagName = name;
            this.Icon = icon;
            this.ComboRate = comboRate;
            this.TagType = tagType;
        }

        public void SetComboCount(int count) {
            this.ComboCount = count;
        }
    }

    public struct SquadRelicData {
        public int DragonId;
        public int SlotId;
        public int SpecRelicId;
        public RelicType RelicType;

        public void ClearData() {
            this.DragonId = 0;
            this.SlotId = 0;
            this.SpecRelicId = 0;
            this.RelicType = RelicType.KRelicTypeAirspaceRelic;
        }
    }

    /// <summary>
    /// 槽位祝福
    /// </summary>
    public struct RelicPosModel {
        public int ID; //Airspace_relicPosList里的ID
        public int Position;
        public EAirspaceRelicType PosType;
        public string LockTip;
        public SquadRelicData RelicData;

        /// <summary>
        /// 给View校验的RelicID
        /// </summary>
        public int AirspaceRelicID {
            get {
                var airspaceRelicID = RelicData.SpecRelicId;
                if (RelicData.RelicType == RelicType.KRelicTypeDragonRelic) {
                    if (this.DragonRelic != null) {
                        airspaceRelicID = this.DragonRelic.CurrRelicId;
                    }
                }
                else if (RelicData.RelicType == RelicType.KRelicTypeComboRelic) {
                    if (this.DragonRelic != null) {
                        airspaceRelicID = -this.DragonRelic.CurrRelicId; //变成负数给界面区分
                    }
                }
                return airspaceRelicID;
            }
        }

        /// <summary>
        /// relic表里的ID
        /// </summary>
        public int RealRelicID {
            get {
                var relicID = RelicData.SpecRelicId;
                if (RelicData.RelicType == RelicType.KRelicTypeDragonRelic) {
                    if (this.DragonRelic != null) {
                        relicID = this.DragonRelic.CurrRelicId;
                    }
                }
                else if (RelicData.RelicType == RelicType.KRelicTypeComboRelic) {
                    if (this.DragonRelic != null) {
                        relicID = this.DragonRelic.CurrRelicId; //实际显示时不用改成负数
                    }
                }
                else {
                    var airspaceRelicConfig = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(relicID);
                    if (airspaceRelicConfig != null) {
                        relicID = airspaceRelicConfig.RelicId;
                    }
                }
                return relicID;
            }
        }

        public ElementDragonRelic DragonRelic {
            get {
                ElementDragonRelic dragonRelic = null;
                if (RelicData.RelicType == RelicType.KRelicTypeDragonRelic) {
                    if (RelicData.DragonId != 0) {
                        dragonRelic = ElementDragonDataManager.Instance.GetElementDragonRelic(RelicData.DragonId, RelicData.SlotId);
                        if (dragonRelic == null) {
                            DBug.LogError("【RelicPosModel】 getDragonRelic dragon is NULL ID: " + RelicData.DragonId + " Slot : " + RelicData.SlotId);
                        }
                    }
                }
                else if (RelicData.RelicType == RelicType.KRelicTypeComboRelic) {
                    if (RelicData.DragonId != 0) {
                        var dragon = ElementDragonDataManager.Instance.GetDragon(RelicData.DragonId);
                        if (dragon != null) {
                            var linkRelic = dragon.GetRelicLinkSlot(RelicData.SlotId);
                            if (linkRelic != null) {
                                dragonRelic = ElementDragonDataManager.Instance.GetElementDragonRelic(linkRelic.LinkDragonId, linkRelic.LinkRelicSlotId);
                                if (dragonRelic == null) {
                                    DBug.LogError("【RelicPosModel】 getDragonRelic dragonRelic 【DragonLinkType】 is NULL ID: " + linkRelic.LinkDragonId + " Slot : " + linkRelic.LinkRelicSlotId);
                                }
                            }
                            else {
                                DBug.LogError("【RelicPosModel】 getDragonRelic dragonLink 【DragonLinkType】 is NULL ID: " + RelicData.DragonId + " Slot : " + RelicData.SlotId);
                            }
                        }
                        else {
                            DBug.LogError("【RelicPosModel】 getDragonRelic dragon is NULL ID: " + RelicData.DragonId + " Slot : " + RelicData.SlotId);
                        }
                    }
                }
                return dragonRelic;
            }
        }

        public RelicPool_RelicData RelicConfig {
            get {
                var config = TableManager.GetInstance().GetTableItem<RelicPool_RelicData>(this.RealRelicID);
                return config;
            }
        }

        public string FramePath {
            get {
                string framePath = string.Empty;
                if (RelicData.RelicType == RelicType.KRelicTypeDragonRelic) {
                    framePath = Utility.GameUtility.Relic.GetElementDragonRelicFrame(DragonRelic.IsSlotMaxLv());
                }
                else if (RelicData.RelicType == RelicType.KRelicTypeComboRelic) {
                    framePath = Utility.GameUtility.Relic.GetElementDragonRelicFrame(DragonRelic.IsSlotMaxLv());
                }
                else if (RelicData.RelicType == RelicType.KRelicTypeAirspaceRelic) {
                    //var airspaceRelicConfig = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(RelicData.SpecRelicId);
                    //if (airspaceRelicConfig != null) {
                    //    EQualityType quality = Utility.GameUtility.Item.GetRelicQuality(airspaceRelicConfig.RelicQuality, ERelicType.Normal);
                    //    framePath = Utility.GameUtility.Item.GetRelicQualityFrame(quality);
                    //}
                    framePath = Utility.GameUtility.Relic.GetRelicQualityFrame(RelicQuality);
                }
                return framePath;
            }
        }

        public EQualityType RelicQuality {
            get {
                EQualityType quality = EQualityType.QualityTypeNone;
                if (RelicData.RelicType == RelicType.KRelicTypeAirspaceRelic) {
                    var airspaceRelicConfig = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(RelicData.SpecRelicId);
                    if (airspaceRelicConfig != null) {
                        quality = Utility.GameUtility.Item.GetRelicQuality(airspaceRelicConfig.RelicQuality, ERelicType.Normal);
                    }
                }

                return quality;
            }
        }

        public bool Unlock {
            get {
                bool unlock = false;
                string lockTip = string.Empty;
                if (_commonConditions == null || ConditionDataManager.CheckCondition(_commonConditions, out lockTip)) {
                    unlock = true;
                }
                this.LockTip = lockTip;
                return unlock;
            }
        }

        List<CommonCondition> _commonConditions;

        public void SetData(Airspace_relicPosList config, SquadRelicData relicData) {
            this.ID = config.ID;
            this.Position = config.PosPosition;
            this.PosType = config.PosType;
            _commonConditions = ConditionDataManager.ParseCondition(config.UnlockCondition);
            SetRelic(relicData);
        }

        public void SetRelic(SquadRelicData relicData) {
            this.RelicData = relicData;
        }

        public void ClearRelicData() {
            RelicData.ClearData();
        }

        public bool CheckDuplicateRelic(int targetId) {
            if (targetId == this.AirspaceRelicID) {
                ClearRelicData();
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// 编辑的界面的祝福
    /// </summary>
    public struct EditRelicModel {
        public int AirspaceRelicID; //给View校验的RelicID
        public int RealRelicID; //relic表里的ID
        public int DragonID;
        public EAirspaceRelicType PosType;
        public RelicType RelicType;
        SquadRelicData _relicData;
        public SquadRelicData RelicData {
            private set {
                _relicData = value;
                AirspaceRelicID = _relicData.SpecRelicId;
                if (_relicData.RelicType == RelicType.KRelicTypeDragonRelic) {
                    if (this.DragonRelic != null) {
                        AirspaceRelicID = this.DragonRelic.CurrRelicId;
                        RealRelicID = this.DragonRelic.CurrRelicId;
                    }
                }
                else if (_relicData.RelicType == RelicType.KRelicTypeComboRelic) {
                    if (this.DragonRelic != null) {
                        AirspaceRelicID = -this.DragonRelic.CurrRelicId;//变成负数给界面区分
                        RealRelicID = this.DragonRelic.CurrRelicId;//实际显示时不用改成负数
                    }
                }
                else if (_relicData.RelicType == RelicType.KRelicTypeAirspaceRelic) {
                    var airspaceRelicConfig = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(_relicData.SpecRelicId);
                    if (airspaceRelicConfig != null) {
                        RealRelicID = airspaceRelicConfig.RelicId;
                    }
                }
            }
            get { return _relicData; }
        }

        public ElementDragonRelic DragonRelic {
            get {
                ElementDragonRelic dragonRelic = null;
                if (RelicData.RelicType == RelicType.KRelicTypeDragonRelic) {
                    if (RelicData.DragonId != 0) {
                        dragonRelic = ElementDragonDataManager.Instance.GetElementDragonRelic(RelicData.DragonId, RelicData.SlotId);
                        if (dragonRelic == null) {
                            DBug.LogError("【EditRelicModel】 getDragonRelic dragon is NULL ID: " + RelicData.DragonId + " Slot : " + RelicData.SlotId);
                        }
                    }
                }
                else if (RelicData.RelicType == RelicType.KRelicTypeComboRelic) {
                    if (RelicData.DragonId != 0) {
                        var dragon = ElementDragonDataManager.Instance.GetDragon(RelicData.DragonId);
                        if (dragon != null) {
                            var linkRelic = dragon.GetRelicLinkSlot(RelicData.SlotId);
                            if (linkRelic != null) {
                                dragonRelic = ElementDragonDataManager.Instance.GetElementDragonRelic(linkRelic.LinkDragonId, linkRelic.LinkRelicSlotId);
                                if (dragonRelic == null) {
                                    DBug.LogError("【EditRelicModel】 getDragonRelic dragonRelic 【DragonLinkType】 is NULL ID: " + linkRelic.LinkDragonId + " Slot : " + linkRelic.LinkRelicSlotId);
                                }
                            }
                            else {
                                DBug.LogError("【EditRelicModel】 getDragonRelic dragonLink 【DragonLinkType】 is NULL ID: " + RelicData.DragonId + " Slot : " + RelicData.SlotId);
                            }
                        }
                        else {
                            DBug.LogError("【EditRelicModel】 getDragonRelic dragon is NULL ID: " + RelicData.DragonId + " Slot : " + RelicData.SlotId);
                        }
                    }
                }
                return dragonRelic;
            }
        }

        public RelicPool_RelicData RelicConfig {
            get {
                var config = TableManager.GetInstance().GetTableItem<RelicPool_RelicData>(this.RealRelicID);
                return config;
            }
        }

        public string FramePath {
            get {
                string framePath = string.Empty;
                if (RelicData.RelicType == RelicType.KRelicTypeAirspaceRelic) {
                    //var airspaceRelicConfig = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(RelicData.SpecRelicId);
                    //if (airspaceRelicConfig != null) {
                    //    EQualityType quality = Utility.GameUtility.Item.GetRelicQuality(airspaceRelicConfig.RelicQuality, ERelicType.Normal);
                    //    framePath = Utility.GameUtility.Item.GetRelicQualityFrame(quality);
                    //}
                    framePath = Utility.GameUtility.Relic.GetRelicQualityFrame(RelicQuality);
                }
                return framePath;
            }
        }

        public EQualityType RelicQuality {
            get {
                EQualityType quality = EQualityType.QualityTypeNone;
                if (RelicData.RelicType == RelicType.KRelicTypeAirspaceRelic) {
                    var airspaceRelicConfig = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(RelicData.SpecRelicId);
                    if (airspaceRelicConfig != null) {
                        quality = Utility.GameUtility.Item.GetRelicQuality(airspaceRelicConfig.RelicQuality, ERelicType.Normal);
                    }
                }

                return quality;
            }
        }

        public EditRelicModel(int dragonID, SquadRelicData relicData, EAirspaceRelicType posType, RelicType relicType) {
            AirspaceRelicID = 0;
            RealRelicID = 0;
            DragonID = dragonID;
            _relicData = relicData;
            PosType = posType;
            RelicType = relicType;
            RelicData = relicData;
        }

        public void SetDragonAndPos(int dragonID, EAirspaceRelicType posType) {
            DragonID = dragonID;
            PosType = posType;
        }
    }

    /// <summary>
    /// 结算界面数据
    /// </summary>
    public struct AirspaceGameOverModel {
        public int CostTime;
        public int Stars;
        public string LevelName;
        public EAirspaceOneLayerStatus Status;
        public ElementDragonModel DragonModel;

        public AirspaceGameOverModel(int coseTime, int stars, string levelName, EAirspaceOneLayerStatus status, int dragonId) {
            this.CostTime = coseTime;
            this.Stars = stars;
            this.LevelName = levelName;
            this.Status = status;
            this.DragonModel = ElementDragonDataManager.Instance.GetDragon(dragonId);
        }
    }

    /// <summary>
    /// 编队信息
    /// </summary>
    public class AirSpaceSquadModel {
        public int TeamID { get; private set; }
        public int SeasonID { get; private set; }
        public int DragonId { get; private set; }

        List<RelicPosModel> _startRelicList = new List<RelicPosModel>();
        List<RelicPosModel> _supplyRelicList = new List<RelicPosModel>();

        public AirSpaceSquadModel() {
            ClearData();
        }

        public AirSpaceSquadModel(int seasonId, int teamID) : this() {
            this.TeamID = teamID;
            this.SeasonID = seasonId;
            SetDefultRelic(seasonId, teamID);
        }

        public void ClearData() {
            DragonId = 0;
            _startRelicList.Clear();
            _supplyRelicList.Clear();
        }

        public void SetData(RoleBattleAirSpaceSquad inSquadInfo) {
            this.DragonId = inSquadInfo.DragonId;
            try {
                for (int i = 0; i < inSquadInfo.RelicStart.Count; ++i) {
                    if (i < _startRelicList.Count) {
                        var data = inSquadInfo.RelicStart[i];
                        SquadRelicData squadRelicData = new SquadRelicData() {
                            DragonId = data.DragonId,
                            SlotId = data.SlotId,
                            SpecRelicId = data.RelicId,
                            RelicType = (RelicType)data.RelicType,
                        };
                        var posRelic = _startRelicList[i];
                        posRelic.SetRelic(squadRelicData);
                        _startRelicList[i] = posRelic;
                    }
                }
                for (int i = 0; i < inSquadInfo.RelicSubstitute.Count; ++i) {
                    if (i < _supplyRelicList.Count) {
                        var data = inSquadInfo.RelicSubstitute[i];
                        SquadRelicData squadRelicData = new SquadRelicData() {
                            DragonId = data.DragonId,
                            SlotId = data.SlotId,
                            SpecRelicId = data.RelicId,
                            RelicType = (RelicType)data.RelicType,
                        };
                        var posRelic = _supplyRelicList[i];
                        posRelic.SetRelic(squadRelicData);
                        _supplyRelicList[i] = posRelic;
                    }
                }
            }
            catch (Exception ex) {
                DBug.LogError("【AirSpaceDataModel】 AirSpaceSquadModel InitData err " + ex.Message);
            }
        }

        public void SetDragonId(int dragonId) {
            DragonId = dragonId;
        }

        /// <summary>
        /// 0: 常驻赛季
        /// 非0：当前赛季
        /// </summary>
        private void SetDefultRelic(int seasonID, int teamID) {
            var relicPosConfig = TableManager.GetInstance().GetTable<Airspace_relicPosList>();
            if (relicPosConfig != null) {
                _startRelicList.Clear();
                _supplyRelicList.Clear();
                foreach (var config in relicPosConfig) {
                    if (seasonID == config.Season && teamID == config.TeamID) {
                        RelicPosModel relicPosModel = new RelicPosModel();
                        SquadRelicData squadRelicData = new SquadRelicData() {
                            DragonId = 0,
                            SlotId = 0,
                            SpecRelicId = config.OriginRelic,
                            RelicType = RelicType.KRelicTypeAirspaceRelic,
                        };
                        relicPosModel.SetData(config, squadRelicData);
                        if (config.PosType == EAirspaceRelicType.AirspaceRelicTypeStarting)
                            _startRelicList.Add(relicPosModel);
                        else if (config.PosType == EAirspaceRelicType.AirspaceRelicTypeSubstitute)
                            _supplyRelicList.Add(relicPosModel);
                    }
                }
            }
        }

        public IReadOnlyList<RelicPosModel> GetStaringRelicList() {
            return _startRelicList;
        }

        public IReadOnlyList<RelicPosModel> GetSupplyRelicList() {
            return _supplyRelicList;
        }

        public void ReplaceStaringRelic(int index, RelicPosModel model) {
            if (index < _startRelicList.Count) {
                _startRelicList[index] = model;
            }
        }

        public void ReplaceSupplyRelic(int index, RelicPosModel model) {
            if (index < _supplyRelicList.Count) {
                _supplyRelicList[index] = model;
            }
        }
    }

    public class AirSpaceDataModel {
        Dictionary<int, AirSpaceOneSeasonModel> _seasonDic = new Dictionary<int, AirSpaceOneSeasonModel>(); //赛季信息

        public AirSpaceDataModel() {
            _seasonDic.Clear();
        }

        public void CreateSeasonData(int activityID, int seasonID, bool isNormalSeason, RoleActivityAirspace inOneSeasonData) {
            try {
                var seasonConfig = TableManager.GetInstance().GetTableItem<Airspace_Season>(seasonID);
                if (seasonConfig != null) {
                    var layerTables = TableManager.GetInstance().GetTable<Airspace_Layer>();
                    Dictionary<int, Airspace_Layer> layerConfigDic = new Dictionary<int, Airspace_Layer>();
                    foreach (var layer in layerTables) {
                        if (layer.SeasonID == seasonID) {
                            layerConfigDic.Add(layer.Layer, layer);
                        }
                    }
                    CreateSeasonModel(activityID, isNormalSeason, seasonConfig, layerConfigDic, inOneSeasonData);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【AirSpaceDataModel】 CreateSeasonData err : " + ex.Message + "/" + ex.StackTrace);
            }
        }

        private void CreateSeasonModel(int activityID, bool isNormalSeason, Airspace_Season season, Dictionary<int, Airspace_Layer> layerConfigDic, RoleActivityAirspace inOneSeasonData) {
            AirSpaceOneSeasonModel oneSeasonModel = new AirSpaceOneSeasonModel(activityID, season.ID, inOneSeasonData, layerConfigDic, isNormalSeason);
            if(_seasonDic.ContainsKey(season.ID)) {
                _seasonDic[season.ID] = oneSeasonModel;
            }
            else {
                _seasonDic.Add(season.ID, oneSeasonModel);
            }
        }

        public AirSpaceOneSeasonModel GetOneSeasonModel(int seasonId) {
            AirSpaceOneSeasonModel model = null;
            this._seasonDic.TryGetValue(seasonId, out model);
            return model;
        }

        public AirSpaceOneSeasonModel GetNormalSeason() {
            AirSpaceOneSeasonModel model = null;
            foreach (var v in _seasonDic.Values) {
                if (v.IsNormalSeason) {
                    model = v;
                    break;
                }
            }
            return model;
        }

        /// <summary>
        /// 获取Open赛季（除常规赛季）
        /// 可用赛季 非冻结
        /// </summary>
        /// <returns></returns>
        public AirSpaceOneSeasonModel GetOpenSeason() {
            AirSpaceOneSeasonModel seasonModel = null;
            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            foreach (var season in _seasonDic.Values) {
                if (season.IsNormalSeason) continue;
                var activity = ActivityDataManager.Instance.GetActivity(season.ActivityID);
                if (activity != null && activity.IsOpen && activity.Status != EActivityStatus.Frozen) { //目前只能同时存在一个
                    seasonModel = season;
                    break;
                }
            }
            return seasonModel;
        }

        /// <summary>
        /// 获取可用赛季，包括冻结期
        /// </summary>
        /// <returns></returns>
        public AirSpaceOneSeasonModel GetAvailableSeason() {
            AirSpaceOneSeasonModel seasonModel = null;
            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            foreach (var season in _seasonDic.Values) {
                if (season.IsNormalSeason) continue;
                var activity = ActivityDataManager.Instance.GetActivity(season.ActivityID);
                if (activity != null && activity.IsOpen) {
                    seasonModel = season;
                    break;
                }
            }
            return seasonModel;
        }

        public AirSpaceOneLayerModel GetOneLayerModel(int seasonId, int layer) {
            AirSpaceOneLayerModel layerModel = null;
            var season = GetOneSeasonModel(seasonId);
            if (season != null) {
                layerModel = season.GetOneLayerModel(layer);
            }
            return layerModel;
        }

        public AirSpaceOneLayerModel GetOneLayerModelByChapterID(int seasonId, int id) {
            AirSpaceOneLayerModel layerModel = null;
            var season = GetOneSeasonModel(seasonId);
            if (season != null) {
                layerModel = season.GetOneLayerModelByChapterID(id);
            }
            return layerModel;
        }

        public void RemoveSeasonModel(int seasonID) {
            if(_seasonDic.ContainsKey(seasonID)) {
                _seasonDic.Remove(seasonID);
            }
        }

        public IReadOnlyDictionary<int, AirSpaceOneSeasonModel> GetSeasonDic() {
            return this._seasonDic;
        }

        public IReadOnlyDictionary<int, AirSpaceSquadModel> GetSeasonSquads(int seasonId) {
            IReadOnlyDictionary<int, AirSpaceSquadModel> dic = null;
            var season = GetOneSeasonModel(seasonId);
            if (season != null) {
                dic = season.GetSquads();
            }
            return dic;
        }

        public void UpdateSquadData(int seasonId, MapField<int, RoleBattleAirSpaceSquad> squads) {
            var seasonModel = GetOneSeasonModel(seasonId);
            if (seasonModel != null) {
                seasonModel.UpdateSquadData(squads);
            }
        }

        public void UpdateTaskInfo(int seasonId, int layer, Dictionary<int, TaskProcessStatus> taskStatus) {
            var seasonModel = GetOneSeasonModel(seasonId);
            if (seasonModel != null) {
                seasonModel.UpdateTaskInfo(layer, taskStatus);
            }
        }

        public void FinishOneLayer(int seasonId, int layer, int star, int timeCostSeconds) {
            var sesaonModel = GetOneSeasonModel(seasonId);
            sesaonModel.UpdatePassedLayer(layer, star, timeCostSeconds);
        }

        public void GetSelfRankInfo_TopLayerSeconds(out int time) {
            time = 0;
            var periodSeason = GetAvailableSeason();
            if (periodSeason != null) {
                if(periodSeason.PassedLayer >= periodSeason.MaxLayer) {
                    var layerModel = periodSeason.GetOneLayerModel(periodSeason.PassedLayer);
                    if(layerModel != null) {
                        time = layerModel.TimeCostSeconds;
                    }
                }
            }
        }

        public void GetSelfRankInfo_Total(out int passedLayer, out int totalTimes) {
            passedLayer = 0;
            totalTimes = 0;
            var periodSeason = GetAvailableSeason();
            if (periodSeason != null) {
                passedLayer = periodSeason.PassedLayer;
                foreach (var kv in periodSeason.GetLayerDic()) {
                    var layer = kv.Key;
                    var model = kv.Value;
                    if(layer <= periodSeason.PassedLayer) {
                        totalTimes += model.TimeCostSeconds;
                    }
                }
            }
        }
    }

    public struct AirspaceReward {
        public int Number;
        public List<IPropModel> Rewards;
        public TaskProcessStatus TaskProcessStatus;
    }

    public struct AirspaceGoal {
        public bool Passed;
        public string Desc;
    }
    #endregion

    public class AirspaceDataManager : DataManagerSingleton<AirspaceDataManager> {
        public AirSpaceDataModel AirSpaceDataModel { get; private set; } // 总星级数量 = 当前层数关卡数量 * 2

        public const ushort MAXLEVELCOUNT = 3; //一层最大关卡数
        public const int DEFULTDRAGONID = 10; //初始默认龙
        public const ushort MAXSELECTRELICCOUNT = 6; //最大3C1数量

        public override void Init() {
            base.Init();

            AirSpaceDataModel = new AirSpaceDataModel();

            AddNetListener(CSMsgID.KCsmsgAirspaceSaveSquad, OnAirspaceSaveSquad);
            AddNetListener(CSMsgID.KCsmsgAirspaceSaveSquadNotify, OnAirspaceSaveSquadNotify);
            AddNetListener(CSMsgID.KCsmsgAirspaceTaskAward, OnAirspaceTaskAward);
            AddNetListener(CSMsgID.KCsmsgAirspaceTaskAwardAll, OnAirspaceTaskAwardAll);
            AddNetListener(CSMsgID.KCsmsgAirspaceTaskNotify, OnAirspaceTaskNotify);
            AddNetListener(CSMsgID.KCsmsgAirspaceLastSeasonData, OnAirspaceLastSeasonData);

            TableManager.GetInstance().RegisterHotfix(nameof(Airspace_Layer), HotfixAirspaceLayerTable);
        }

        public override void Clear() {
            base.Clear();

            AirSpaceDataModel = null;

            TableManager.GetInstance().UnRegisterHotfix(nameof(Airspace_Layer), HotfixAirspaceLayerTable);
        }
        #region Functions
        private void HotfixAirspaceLayerTable() {
            if (AirSpaceDataModel != null) {
                foreach (var season in AirSpaceDataModel.GetSeasonDic().Values) {
                    foreach (var layer in season.GetLayerDic().Values) {
                        var config = TableManager.GetInstance().GetTableItem<Airspace_Layer>(layer.ID);
                        if (config != null)
                            layer.UpdateLayerConfig(config);
                    }
                }
            }
        }

        public void CheckNewSeasonRedPoint() {
            if ((AppManager.EnableSystemUnlock)) {
                var tableInfo = HotFix_Project.Utility.GameUtility.GetSystem_SysUnlock(ESysType.SysAirspace);
                if (tableInfo != null) {
                    var commonConditions = ConditionDataManager.ParseCondition(tableInfo.Condition);
                    if (!ConditionDataManager.CheckCondition(commonConditions)) {
                        return;
                    }
                }
            }
            if (AirSpaceDataModel == null) return;

            var seasons = AirSpaceDataModel.GetOpenSeason();
            var value = (seasons != null && seasons.InitedDataFromServer) || seasons == null ? 0 : 1;
            var normalSeason = AirSpaceDataModel.GetNormalSeason();
            if (normalSeason != null && normalSeason.PassedLayer < normalSeason.MaxLayer) {
                value = 0;
            }
            var seasonID = seasons != null ? seasons.SeasonID : 0;
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceNewSeason, value, -1, seasonID);
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceNewSeason, value);
        }

        /// <summary>
        /// 普通编队空装备红点提醒
        /// </summary>
        /// <param name="dragonID"></param>
        public void CheckEmptyEquipRedPoint_Normal(ElementDragonModel dragonModel) {
            var dragonList = ElementDragonDataManager.Instance.GetDragonList();
            foreach (var dragon in dragonList) {
                for (int i = (int)EEquipPart.EquipPartNone + 1; i <= (int)EEquipPart.MaxCount; ++i) {
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, 0, (long)i, (long)dragon.Id);
                }
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, 0);

            if (dragonModel != null) {
                var slotDic = dragonModel.SquadModel.GetEquipSlots();
                int showMainRed = 0;
                int showSubRed = 0;
                int showIndexRed = 0;
                if (dragonModel.SquadModel.SkillId <= 0 && ElementDragonDataManager.Instance.CheckSkills(checkDragonSquad: true)) {
                    showSubRed = 1;
                    showIndexRed = 1;
                    showMainRed = 1;
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showIndexRed, (long)EEquipPart.MaxCount, (long)dragonModel.Id);

                foreach (var slotKV in slotDic) {
                    showIndexRed = 0;
                    var slotIndex = slotKV.Key;
                    var slotModel = slotKV.Value;
                    if (slotModel.Equip == null && CheckEquips((EEquipPart)slotIndex)) {
                        showSubRed = 1;
                        showIndexRed = 1;
                        showMainRed = 1;
                    }
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showIndexRed, (long)slotIndex, (long)dragonModel.Id);
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showSubRed, -1, (long)dragonModel.Id);
                RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showMainRed);
            }
        }

        /// <summary>
        ///编队空装备红点提醒
        /// </summary>
        /// <param name="squadDic">dragonID, index</param>
        public void CheckEmptyEquipRedPoint_Squad(IReadOnlyDictionary<int, int> squadDic) {
            var dragonList = ElementDragonDataManager.Instance.GetDragonList();
            foreach (var dragon in dragonList) {
                for (int i = (int)EEquipPart.EquipPartNone + 1; i <= (int)EEquipPart.MaxCount; ++i) {
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, 0, (long)i, (long)dragon.Id);
                }
            }
            if (squadDic == null) return;

            int showMainRed = 0;
            foreach (var squadKV in squadDic) {
                var dragonId = squadKV.Key;
                var index = squadKV.Value;
                var dragonModel = ElementDragonDataManager.Instance.GetDragon(dragonId);
                if (dragonModel != null) {
                    var slotDic = dragonModel.SquadModel.GetEquipSlots();
                    int showSubRed = 0;
                    int showIndexRed = 0;
                    if (dragonModel.SquadModel.SkillId <= 0 && ElementDragonDataManager.Instance.CheckSkills(checkDragonSquad: true)) {
                        if (index <= squadDic.Count)
                            showMainRed = 1;
                        showSubRed = 1;
                        showIndexRed = 1;
                    }
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showIndexRed, (long)EEquipPart.MaxCount, (long)dragonModel.Id);

                    foreach (var slotKV in slotDic) {
                        showIndexRed = 0;
                        var slotIndex = slotKV.Key;
                        var slotModel = slotKV.Value;
                        if (slotModel.Equip == null && CheckEquips((EEquipPart)slotIndex)) {
                            if (index <= squadDic.Count)
                                showMainRed = 1;
                            showSubRed = 1;
                            showIndexRed = 1;
                        }
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showIndexRed, (long)slotIndex, (long)dragonModel.Id);
                    }
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showSubRed, -1, (long)dragonModel.Id);
                }
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyEquip, showMainRed);
        }

        private bool CheckEquips(EEquipPart part) {
            var equips = PropDataManager.Instance.GetPartEquipList(part);
            var dragonEquipDic = ElementDragonDataManager.GetInstance().GetDragonSquadEquipDic();
            bool haveEquip = false;
            foreach (var item in equips) {
                var equip = item.GetCom<EquipComponent>();
                if (equip != null && !dragonEquipDic.ContainsKey(equip.Id)) {
                    haveEquip = true;
                    break;
                }
            }

            return haveEquip;
        }

        public void CheckNewSquadRedPointStatus(int seasonId) {
            if (AirSpaceDataModel == null) return;

            var seasonModel = AirSpaceDataModel.GetOneSeasonModel(seasonId);
            if (seasonModel == null) return;
            if (!seasonModel.IsOpen) return;
            var squad = seasonModel.GetSquads();
            if (squad == null) return;
            foreach (var squadIndex in squad.Keys) {
                string key = "AirspaceCheckNewSquad_" + seasonId + "-" + squadIndex;
                var value = PlayerDataManager.Instance.GetSaveData(key, 0);
                RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceNewSquad, value == 1 ? 0 : 1, squadIndex, seasonId);
            }
        }

        public void SetNewSquadRedPointStatus(int seasonId, int squadIndex, int value) {
            string key = "AirspaceCheckNewSquad_" + seasonId + "-" + squadIndex;
            PlayerDataManager.Instance.SaveData(key, value.ToString());
            CheckNewSquadRedPointStatus(seasonId);
        }

        public void UpdateAirSpaceData(int activityID, int seasonID, bool isNormalSeason, RoleActivityAirspace roleBattleAirSpaceData) {
            if (AirSpaceDataModel == null) return;
            AirSpaceDataModel.CreateSeasonData(activityID, seasonID, isNormalSeason, roleBattleAirSpaceData);
            CheckRedPoint();
            CheckNewSeasonRedPoint();
        }

        /// <summary>
        /// 红点
        /// </summary>
        private void CheckRedPoint() {
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceSeasonTaskReward, 0, -1, -1);
            int showMainRedPoint = 0;
            var seasonDic = this.AirSpaceDataModel.GetSeasonDic();
            if (seasonDic == null) return;
            foreach (var seasonKV in seasonDic) {
                var season = seasonKV.Key;
                var seasonModel = seasonKV.Value;
                if (!seasonModel.IsOpen) continue;
                int showSeasonRedPoint = 0;
                var layerDic = seasonModel.GetLayerDic();
                if (layerDic == null) continue;

                foreach (var layerKV in layerDic) {
                    int showLayerRedPoint = 0;
                    var layerId = layerKV.Value.ID; // 用configID作为唯一的KEY
                    var layerModel = layerKV.Value;

                    var taskDic = layerModel.GetTaskStatusDic();
                    if (taskDic != null) {
                        foreach (var taskKV in taskDic) {
                            int showTaskRedPoint = 0;
                            var taskIndex = taskKV.Key;
                            var taskStatus = taskKV.Value;
                            if (taskStatus == TaskProcessStatus.Done) {
                                showMainRedPoint = 1;
                                showLayerRedPoint = 1;
                                showSeasonRedPoint = 1;
                                showTaskRedPoint = 1;
                            }
                            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceTaskReward, showTaskRedPoint, (long)taskIndex, (long)layerId);
                        }
                    }
                    RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceTaskReward, showLayerRedPoint, -1, (long)layerId);
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceSeasonTaskReward, showSeasonRedPoint, -1, (long)season);
            }
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceTaskReward, showMainRedPoint);
        }

        /// <summary>
        /// 发送初始编队
        /// </summary>
        public void SendDefultSquadData(AirSpaceOneSeasonModel seasonModel) {
            Dictionary<int, RoleBattleAirSpaceSquad> squadNewDic = new Dictionary<int, RoleBattleAirSpaceSquad>();
            var squadDic = seasonModel.GetSquads();
            foreach (var kv in squadDic) {
                var squadModel = kv.Value;
                var dragonId = squadModel.DragonId;
                var startRelic = squadModel.GetStaringRelicList();
                var supplyRelic = squadModel.GetSupplyRelicList();
                if (kv.Key == 1) {
                    if (dragonId == 0) {
                        if (ElementDragonDataManager.Instance.GetUseDragon() != null)
                            dragonId = ElementDragonDataManager.Instance.GetUseDragon().Id;
                        else if (ElementDragonDataManager.Instance.GetDragon(DEFULTDRAGONID) != null
                            && ElementDragonDataManager.Instance.GetDragon(DEFULTDRAGONID).IsUnlock)
                            dragonId = DEFULTDRAGONID;
                        squadModel.SetDragonId(dragonId);
                    }
                }
                RoleBattleAirSpaceSquad airSpaceSquad = new RoleBattleAirSpaceSquad();
                airSpaceSquad.DragonId = dragonId;
                for (int i = 0; i < startRelic.Count; ++i) {
                    var relic = startRelic[i];
                    RoleRelicData relicData = new RoleRelicData() {
                        DragonId = relic.RelicData.DragonId,
                        SlotId = relic.RelicData.SlotId,
                        RelicId = relic.RelicData.RelicType == RelicType.KRelicTypeAirspaceRelic ? relic.RelicData.SpecRelicId : 0,
                        RelicType = relic.RelicData.RelicType,
                    };
                    airSpaceSquad.RelicStart.Add(relicData);
                }
                for (int i = 0; i < supplyRelic.Count; ++i) {
                    var relic = supplyRelic[i];
                    RoleRelicData relicData = new RoleRelicData() {
                        DragonId = relic.RelicData.DragonId,
                        SlotId = relic.RelicData.SlotId,
                        RelicId = relic.RelicData.RelicType == RelicType.KRelicTypeAirspaceRelic ? relic.RelicData.SpecRelicId : 0,
                        RelicType = relic.RelicData.RelicType,
                    };
                    airSpaceSquad.RelicSubstitute.Add(relicData);
                }
                squadNewDic.Add(kv.Key, airSpaceSquad);
            }
            SendAirspaceSaveSquadReq(squadNewDic, seasonModel.ActivityID);
        }

        public int GetSeasonID(int activityID) {
            int seasonID = -1;
            var activity = ActivityDataManager.Instance.GetActivity(activityID);
            if (activity != null) {
                seasonID = activity.TemplateId;
            }

            return seasonID;
        }

        public void AirspaceFinish(CSPveFinishResp msg) {
            if (msg.MultiLayer.Finish && msg.Result == CSPveResultType.PveResultTypeWin) {
                int star = 0;
                int costSeconds = 0;
                foreach (var item in msg.MultiLayer.Chapters) {
                    var airspaceData = item.Airspace;
                    star += airspaceData.Star;
                    costSeconds += airspaceData.TimeCostSecond;
                }
                var activityId = msg.Common.ActivityId;
                var seasonId = AirspaceDataManager.Instance.GetSeasonID(activityId);
                var layerModel = AirspaceDataManager.Instance.AirSpaceDataModel.GetOneLayerModelByChapterID(seasonId, msg.ChapterId);
                var layer = layerModel != null ? layerModel.Layer : 0;
                AirspaceDataManager.Instance.AirSpaceDataModel.FinishOneLayer(seasonId, layer, star, costSeconds);
            }
            else {
                if (msg.Result == CSPveResultType.PveResultTypeSurrender) {
                    ProcessManager.GetInstance().BackToMenu();
                    return;
                }
            }
            HotFix_Project.UI.UIManager.GetInstance().OpenUI<UIAirspaceGameOverController>(new UIParam<CSPveFinishResp>(msg));
        }
        #endregion

        #region SendMsg
        /// <summary>
        /// 编队配置
        /// </summary>
        public void SendAirspaceSaveSquadReq(Dictionary<int, RoleBattleAirSpaceSquad> squad, int activityID) {
            SendPkgUtility.C2S_AirspaceSaveSquadReq(squad, activityID);
        }

        /// <summary>
        /// 终极玩法任务领取
        /// </summary>
        public void SendAirspaceTaskAwardReq(int activityId, int layer, int taskIndex) {
            SendPkgUtility.C2S_AirspaceTaskAwardReq(activityId, layer, taskIndex);
        }

        /// <summary>
        /// 终极玩法任务领取(一层)
        /// </summary>
        public void SendAirspaceTaskAwardAllReq(int activitId, int layer) {
            SendPkgUtility.C2S_AirspaceTaskAwardAllReq(activitId, layer);
        }

        public void SendAirspaceLastSeasonDataReq(int curActivityId) {
            SendPkgUtility.C2S_AirspaceLastSeasonDataReq(curActivityId);
        }
        #endregion

        #region Response
        /// <summary>
        /// 编队配置
        /// </summary>
        private void OnAirspaceSaveSquad(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.AirspaceSaveSquadS != null) {
                    var squad = pkg.AirspaceSaveSquadS.Squad;
                    var activityId = pkg.AirspaceSaveSquadS.ActivityId;
                    var seasonId = GetSeasonID(activityId);
                    AirSpaceDataModel?.UpdateSquadData(seasonId, squad);
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnAirspaceSaveSquad);
                }
            }
        }

        /// <summary>
        /// 编队配置Notify (修改连携槽位，如果有对应编队的修改需置空当前槽位)
        /// </summary>
        /// <param name="obj"></param>
        private void OnAirspaceSaveSquadNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.AirspaceSaveSquadNotify != null) {
                    var seasons = pkg.AirspaceSaveSquadNotify.Seasons;
                    foreach (var season in seasons) {
                        var squad = season.Squad;
                        var activityId = season.ActivityId;
                        var seasonId = GetSeasonID(activityId);
                        AirSpaceDataModel?.UpdateSquadData(seasonId, squad);
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnAirspaceSaveSquad);
                }
            }
        }

        /// <summary>
        /// 终极玩法任务领取
        /// </summary>
        private void OnAirspaceTaskAward(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.AirspaceTaskAwardS != null) {
                    var activityId = pkg.AirspaceTaskAwardS.ActivityId;
                    var seasonId = GetSeasonID(activityId);
                    var layer = pkg.AirspaceTaskAwardS.Layer;
                    var taskIndex = pkg.AirspaceTaskAwardS.TaskIndex;
                    var status = pkg.AirspaceTaskAwardS.Status;

                    Dictionary<int, TaskProcessStatus> taskDic = new Dictionary<int, TaskProcessStatus>(1);
                    taskDic.Add(taskIndex, status);
                    this.AirSpaceDataModel?.UpdateTaskInfo(seasonId, layer, taskDic);
                    CheckRedPoint();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnAirspaceTaskAward);
                }
            }
        }

        /// <summary>
        /// 终极玩法任务领取(一层)
        /// </summary>
        private void OnAirspaceTaskAwardAll(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.AirspaceTaskAwardAllS != null) {
                    var activityId = pkg.AirspaceTaskAwardAllS.ActivityId;
                    var seasonId = GetSeasonID(activityId);
                    var layer = pkg.AirspaceTaskAwardAllS.Layer;
                    var status = pkg.AirspaceTaskAwardAllS.TaskStatus;

                    Dictionary<int, TaskProcessStatus> taskDic = new Dictionary<int, TaskProcessStatus>(status.Count);
                    foreach (var kv in status) {
                        taskDic.Add(kv.Key, kv.Value);
                    }
                    this.AirSpaceDataModel?.UpdateTaskInfo(seasonId, layer, taskDic);
                    CheckRedPoint();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnAirspaceTaskAward);
                }
            }
        }

        /// <summary>
        /// 同步任务
        /// </summary>
        private void OnAirspaceTaskNotify(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.AirspaceTaskNotify != null) {
                    var activityId = pkg.AirspaceTaskNotify.ActivityId;
                    var seasonId = GetSeasonID(activityId);
                    var layer = pkg.AirspaceTaskNotify.LayerId;
                    var tasks = pkg.AirspaceTaskNotify.Tasks;
                    Dictionary<int, TaskProcessStatus> taskDic = new Dictionary<int, TaskProcessStatus>(tasks.Count);
                    foreach (var kv in tasks) {
                        if (!taskDic.ContainsKey(kv.Key)) {
                            taskDic.Add(kv.Key, kv.Value);
                        }
                    }

                    this.AirSpaceDataModel?.UpdateTaskInfo(seasonId, layer, taskDic);
                    CheckRedPoint();
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnAirspaceTaskAward);
                }
            }
        }

        /// <summary>
        /// 获取上赛季数据
        /// </summary>
        /// <param name="obj"></param>
        private void OnAirspaceLastSeasonData(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.AirspaceLastSeasonDataS != null) {
                    var data = pkg.AirspaceLastSeasonDataS.AirspaceData;
                    var lastActivityId = pkg.AirspaceLastSeasonDataS.LastActivityId;

                    var laseSeasonId = pkg.AirspaceLastSeasonDataS.LastActivityTmplId;
                    var maxLayer = data != null ? data.LayerMaxFinish : 0;
                    var stars = 0;
                    if (data != null) {
                        foreach (var kv in data.Layers) {
                            stars += kv.Value.Star;
                        }
                    }
                    UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnBattleAirspaceSeasonData, laseSeasonId, stars, maxLayer);
                }
            }
        }
        #endregion
    }
}
