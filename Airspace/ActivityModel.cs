using Datap;
using HotFix_Project.Table;
using Google.Protobuf.Collections;
using I2.Loc;
using System.Collections.Generic;
using Csp;
using HotFix_Project.UI;
using System.Text;
using UnityEngine;
using System.Linq;
using System;
using static HotFix_Project.Utility.GameUtility;

namespace HotFix_Project.Model {
    public enum EActivityStatus { //活动状态
        ToOpen = 0, //未进行
        Show = 1, //预览活动
        InProgress = 2, //进行中
        Frozen = 3, //冻结期
        Close = 4, //结束
        Reset = 5, //被重置
    }

    public enum EActivityEntryType {
        MainPage,
        ActivityUI,
        Custom,
        Welfare,
        MainPageTopLeft,
        MainPageFolder, //按钮集合
        ExtendMainPage,
    }

    public enum EActivityTemplate {
        None,
        SignInMonthly,
        DailyEnergy,//每日体力
        TeamConfrontation,
        TotalRecharge,
        BossFight,
        Share,
    }

    public class ActivityModelFactory {
        public static ActivityModel Create(int id, int templateId) {
            var table = TableManager.GetInstance().GetTableItem<Activity_ActivityList>(templateId);
            if (table == null) {
                DBug.LogError($"在ActivityList表中找不到id为{templateId}的数据");
                return null;
            }
            ActivityModel model = null;

            DBug.LogWarning($"ActivityModel.ActvityModelFactory.Create: 新建 [类型_{table.ActivityType}; 子类型_{table.ActivitySubType}]; [活动ID_{id}]; [表里配置固定ID_{table.ID}]; [入口ID_{table.EntryButtonId}] 活动,");

            switch (table.ActivityType) {
                case EActivityType.ActivityTypeArcade:
                    model = new ActivityArcadeModel(id, table);
                    break;
                case EActivityType.ActivityTypeTeamMatch:
                    model = new TeamConfrontationModel(id, table);
                    break;
                case EActivityType.ActivityTypeFightBoss:
                    model = new BossFightModel(id, table);
                    break;
                case EActivityType.ActivityTypeRechargeRewardNew:
                    model = new RoleRechargeRebateModel(id, table);
                    break;
                case EActivityType.ActivityTypeInvitation:
                    if (table.ActivitySubType.Equals(EActivitySubType.ActivitySubTypeReward)) {
                        model = new ActivityInvitaionPreheatModel(id, table);
                    }
                    else {
                        model = new InvatationActivityModel(id, table);
                    }
                    break;
                case EActivityType.ActivityTypeLevelUp:
                    model = new LevelupActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeShare:
                    model = new ShareActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeTotalRecharge:
                    model = new TotalRechargeTaskModel(id, table);
                    break;
                case EActivityType.ActivityTypeDropActive:
                    model = new SchoolOpenModel(id, table);
                    break;
                case EActivityType.ActivityTypeFund:
                    model = new FundPlanModel(id, table);
                    break;
                case EActivityType.ActivityTypeGeneralSign:
                    if (table.ActivitySubType == EActivitySubType.ActivitySubTypePop) {
                        model = new PopSignActivityModel(id, table);
                    }
                    else {
                        model = new GeneralSignActivityModel(id, table);
                    }
                    break;
                case EActivityType.ActivityTypeEvent:
                    if (table.ActivitySubType == EActivitySubType.ActivitySubTypeGuoqing) {
                        model = new NationalHolidayModel(id, table);
                    }
                    else if (table.ActivitySubType == EActivitySubType.ActivitySubTypeCastle) {
                        model = new OldCastleModel(id, table);
                    }
                    else if (table.ActivitySubType == EActivitySubType.ActivitySubTypeChristmas) {
                        model = new ChristmasActivityModel(id, table);
                    }
                    else if (table.ActivitySubType == EActivitySubType.ActivitySubTypeChunjie) {
                        model = new SpringFestivalModel(id, table);
                    }
                    else if (table.ActivitySubType == EActivitySubType.ActivitySubTypeWhiteDay) {
                        model = new SakuraWhiteDayModel(id, table);
                    }
                    else if (table.ActivitySubType == EActivitySubType.ActivitySubTypeMaid) {
                        model = new GangedMaidActivityModel(id, table);
                    }
                    else {
                        model = new NormalActivityModel(id, table);
                    }
                    break;
                case EActivityType.ActivityTypeMaze:
                    model = new MazeActivityMainModel(id, table);
                    break;
                case EActivityType.ActivityTypeBP:
                    model = new BattlePassModel(id, table);
                    break;
				case EActivityType.ActivityTypeRechargeGift:
                    model = new RechargeGiftActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeDailyRecharge:
                    model = new RechargeDailyActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypePropsTransform:
                    model = new PropsTransformActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeWeekendSign:
                    model = new WeekendSignActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeRogue:
                    model = new RogueActivityMainModel(id, table);
                    break;
                case EActivityType.ActivityTypeReturn:
                    model = new ReturnActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeLaDongSign:
                    model = new LaDongSignActivityModel(id, table); 
                    break;
                case EActivityType.ActivityTypeCollectDragon:
                    model = new CollectDragonModel(id, table);
                    break;
                case EActivityType.ActivityTypeCollect:
                    if (table.ActivitySubType == EActivitySubType.ActivitySubTypeSecretFile)
                    {
                        model = new CollectPieceModel(id, table);
                    }
                    else
                    {
                        model = new CollectFestivalModel(id, table);
                    }
                    break;
                case EActivityType.ActivityTypeRiddle:
                    model = new RiddleActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeLantern:
                    model = new LanternGreetingsActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeStageBattle:
                    model = new StageBattleModel(id, table);
                    break;
                case EActivityType.ActivityTypeAdDaily:
                    model = new AdActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeClanPve:
                    model = new ClanPveActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeSelfChoose:
                    model = new SelfChooseGiftActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeLaby:
                    model = new LabyActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeCanteen:
                    model = new CookActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypePvp:
                    model = new PvpActivityMainModel(id, table);
                    break;
                case EActivityType.ActivityTypePath:
                    model = new PathActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeComboGift:
                    model = new ActivityDailyPkgGiftModel(id, table);
                    break;
                case EActivityType.ActivityTypeLotteryTotal:
                    model = new TotalDrawCardModel(id, table);
                    break;
                case EActivityType.ActivityTypeTask:
                    model = new ActForeverTaskModel(id, table);
                    break;
                case EActivityType.ActivityTypeWorldBoss:
                    model = new WorldBossActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeRoadmap:
                    model = new RoadMapActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeMonthcard:
                    model = new ExclusiveMonthlyCardActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeChainGift:
                    model = new ChainGiftActivityModel(id, table);
                    break;
				case EActivityType.ActivityTypeMonopoly:
                    model = new MonopolyActivityModel(id, table);
                    break;
                case EActivityType.ActivityTypeConsume:
                    model = new ConsumeTaskActivityModel(id, table);
                    break;
				case EActivityType.ActivityTypeReport:
                    model = new ActivitySummaryModel(id, table);
                    break;
                case EActivityType.ActivityTypeWeekendGift:
                    model = new WeekendGiftActivityModel(id, table);
                    break;
                default:
                    model = new NormalActivityModel(id, table);
                    break;
            }
            return model;
        }
    }

    public interface IActivityModel {
        int Id { get; }
        EActivityType Type { get; }
        EActivitySubType SubType { get; }
        EActivityStatus Status { get; }
        ulong CloseTime { get; } //活动关闭的时间戳
        ulong FrozenTime { get; } //活动冻结的时间戳
        ulong ShowTime { get; } //活动显示的时间戳
        ulong StartTime { get; } //活动开启的时间戳
        int DetailId { get; }//详情id，具体活动具体解析
        IReadOnlyList<CommonCondition> OpenConditions { get; }//开启条件
        IReadOnlyList<CommonCondition> CloseConditions { get; }//关闭条件
        string Name { get; }
        int Sort { get; } //排序值
    }

    public struct ActivityChapterData {
        public int score;
        public int chapterId;
        public long openTime;
    }

    public struct ActivitySkillData
    {
        public int skillId;
        public int skillLv;
    }

    public interface IActivityModelRedPoint {
        int GetRedPointType(ERedPointId redPointType);
        int GetRedPointSubType(ERedPointId redPointId);
    }

    public class ActivityModel : IActivityModel {
        static ILogger _logger = LoggerManager.CreateLogger("Activiy", "Activity");

        public int Id { get; private set; }
        public EActivityType Type => _table == null ? EActivityType.ActivityTypeNone : _table.ActivityType;
        public EActivitySubType SubType => _table == null ? EActivitySubType.ActivitySubTypeNone : _table.ActivitySubType;
        public virtual EActivityStatus Status { private set; get; } //状态
        public int OpeningDay => _openingDay; //活动已开启多少天
        public ulong CloseTime { private set; get; } //活动关闭的时间戳
        public ulong PreResetTime { private set; get; } //更改重置时间戳之间的重置时间戳
        public ulong ResetTime { private set; get; } //活动重置的时间戳
        public ulong FrozenTime { private set; get; } //活动冻结的时间戳
        public ulong ShowTime { private set; get; } //活动显示的时间戳
        public ulong StartTime { private set; get; } //活动开启的时间戳
        public ulong RoleStartTime { private set; get; } //角色开始此活动时间戳
        public ulong RoleClearTime { private set; get; } //角色离开此活动离开时间戳
        public RoleCondGroup RoleStartCondition { private set; get; } //角色开启此活动满足的条件值
        public List<Activity_ShopManager> ShopTapList { get; private set; }//商店数据    
        public string FixedShopTabName => _table.FixShopTabName;
        public int DetailId => _table == null ? 0 : _table.DetailSettings;//详情id，具体活动具体解析
        public int GuideId => _table == null ? 0 : _table.GuideId;//图文引导Id
        public bool DisplayHide => _table != null && _table.DisplayHide == 1 ? true : false; //显示期_不显示活动
        public HotFix_Project.Table.EConditionGroupType OpenConditionType => _table == null ? EConditionGroupType.ConditionGroupTypeOr : _table.OpenConditionType;
        public IReadOnlyList<CommonCondition> OpenConditions => _openConditions;
        List<CommonCondition> _openConditions; //开启条件
        public IReadOnlyList<CommonCondition> CloseConditions => _closeConditions;
        List<CommonCondition> _closeConditions; //关闭条件

        // 判断活动是否开启
        public virtual bool EntryButtonOpen => true;
        public virtual bool IsOpen => (IsStatusOpend && IsPassOpenConditions && IsNotPassCloseConditons);
        public virtual bool IsStatusOpend => (Status == EActivityStatus.InProgress || Status == EActivityStatus.Show || Status == EActivityStatus.Frozen);
        // 对于统计数据类型的条件, 统计结果在不同时间段会不一致 (因为统计数据在不断变更),
        // 所以, 这里要首先对断服务端下发的活动开启时间的判断. 如果后台已经开启, 就不用再判断活动条件是否开启
        public virtual bool IsPassOpenConditions => (RoleStartTime > 0) || (RoleStartTime <= 0 && ConditionDataManager.CheckConditonsWithType(_openConditions, OpenConditionType, out string tip));
        public virtual bool IsNotPassCloseConditons => ((_closeConditions == null || _closeConditions.Count == 0) || !ConditionDataManager.CheckCondition(_closeConditions));
        public virtual string Name => _table == null ? string.Empty : _table.Name;
        public virtual string NameContent => Name == null ? string.Empty : LocalizationManager.GetTranslation(Name);
        public int Sort => _entryTable == null ? 0 : _entryTable.Sort; //排序值
        public int TemplateId => _table == null ? 0 : _table.ID;
        public string PrefabPath => _templateTable == null ? string.Empty : _templateTable.PrefabPath;
        public int PrefabReplicaId => _templateTable == null ? 0 : _templateTable.PrefabReplicaId;
        public IReadOnlyList<int> SubActivities => _templateTable == null ? new List<int>() : _templateTable.SubActivity;
        public bool IsFirstEnterPopup => _table == null ? false : _table.IsFirstEnterPopup == 1;
        public bool IsPassSysTypeLockConditions => _entryButtonTable == null ? true : Utility.GameUtility.CheckSystemUnlock(_entryButtonTable.SysType);
        public int ParentActivityId { get; private set; }
        public virtual int ChapterId { get; private set; }
        protected Dictionary<int, ActivityChapterData> _chapters;
        protected Dictionary<int, ActivitySkillData> _skills;

        public string IntroductionContent => _table == null ? string.Empty : LocalizationManager.GetTranslation(_table.IntroductionContent);
        public string IntroductionTitle => LocalizationManager.GetTranslation("ActivityDetailsTitle");

        public EActivityChapterUpdateType ChapterType => _chapterTable == null ? EActivityChapterUpdateType.ActivityChapterUpdateTypeNone : _chapterTable.UpdateType;

        //public List<CommonCondition> FrozenConditions => _table == null ? null : ConditionDataManager.ParseCondition(_table.FrozeCondition); //冻结条件

        public string Bg => _templateTable == null ? string.Empty : _templateTable.BackgroundPic;
        public string CharacterBg => _templateTable == null ? string.Empty : _templateTable.MainpagePic;
        public bool TimeByPlatform => _timeByPlatform;
        public List<int> DisplayItem { get; private set; }

        protected Activity_ActivityList _table;
        public Activity_ActivityList Table { get { return _table; } }
        protected Activity_Template _templateTable;
        public Activity_Template TemplateTable => _templateTable;
        protected Activity_Chapters _chapterTable;

        #region 入口数据
        Activity_EntryConfig _entryTable;
        Activity_EntryButton _entryButtonTable;
        public int EntrySort => _entryTable?.Sort ?? 0;
        public string EntryPath => _entryTable == null ? string.Empty : _entryTable.Path;
        public string EntryName => _entryTable == null ? string.Empty : _entryTable.Name;
        public int EntryButtonId => _entryTable == null ? 0 : _entryTable.EntryButtonID;
        public int EntryFolderButtonID => _entryTable == null ? 0 : _entryTable.EntryFolderButtonID;
        public int[][] EntryCloseCondition => _entryButtonTable == null ? null : _entryButtonTable.CloseCondition;
        public virtual List<HotFix_Project.Model.ERedPointId> RedPointIds => _entryButtonTable == null ? null : _entryButtonTable.RedPointId;
        #endregion
        public EActivityEntryType EntryType => _entryTable == null ? EActivityEntryType.Custom : _entryTable.Type;
        public EActivityEntryType ExtendEntryType => _entryTable == null ? EActivityEntryType.Custom : _entryTable.ExtendType;
        public int EntryId => _entryTable == null ? 0 : _entryTable.ID;

        protected int _openingDay;
        bool _timeByPlatform;
        MapField<int, global::Datap.RoleStatPeriod> _statData;
        MapField<int, int> _attrs;
        MapField<int, global::Datap.RoleActivityTask> _taskData;
        private Dictionary<int, PropModel> _items;
        private MapField<int, long> _nodeStat;
        private MapField<int, int> _nodeTaskStatus;
        private MapField<int, long> _tickMap;


        protected List<ActivityComponent> _componentList = new List<ActivityComponent>();


        public ActivityModel(int id, Activity_ActivityList table) {
            Id = id;
            _table = table;
            LoadActivityTypeTable();
            LoadActivityListTable();
            LoadChapterTable();
            LoadShopManagerTable();
        }

        public void LoadActivityTypeTable() {
            var table = TableManager.GetInstance().GetTable<Activity_ActivityType>();
            if (table != null) {
                foreach (var info in table) {
                    if (info.ActivityType == Type && info.ActivitySubType == SubType) {
                        _timeByPlatform = info.TimeByPlatform == 1 ? true : false;
                        _templateTable = TableManager.GetInstance().GetTableItem<Activity_Template>(_table.TemplateId);
                        if (_templateTable != null) {
                            _entryTable = TableManager.GetInstance().GetTableItem<Activity_EntryConfig>(_templateTable.EntryId);
                            if(_entryTable != null) {
                                _entryButtonTable = TableManager.GetInstance().GetTableItem<Activity_EntryButton>(_entryTable.EntryButtonID);
                            }
                            if(DisplayItem == null) {
                                DisplayItem = new List<int>();
                            }
                            DisplayItem.Clear();
                            for (int i = 0; i < _templateTable.DisplayItem.Count; ++i) {
                                var itemID = _templateTable.DisplayItem[i];
                                if(itemID != 0) {
                                    DisplayItem.Add(itemID);
                                }
                            }
                        }
                        else {
                            _logger.LogWarning($"活动模板:{_table.TemplateId}在模板表中找不到。 活动id{Id},类型{Type},子类型{SubType}");
                        }
                        break;
                    }
                }
            }
        }
        public virtual void OnFristEnterMainHandle() { } //首次进入主页面处理
        protected virtual void OnActivityTableRefresh() { }
        protected virtual void OnExChangeResp() { } //购买对黄
        protected virtual void OnActivityItemRefresh() { } //活动道具数据刷新
        protected virtual void OnActivityTaskRefresh() { } //活动任务数据刷新
        protected virtual void OnActivityAwardTaskRefresh() { } //活动领奖数据刷新（对应taskData数据更新，例如领奖）
        protected virtual void OnActivityAttrRefresh() { } //活动属性相关刷新（对应attrData数据更新，例如充值项数据）
        protected virtual void OnCommomStatRefresh() { } //通用stat模块刷新
        protected virtual void OnActivitySkillUpdate() { } //活动技能升级
        protected virtual void OnActivityNodeStatRefresh() { } //活动全服数据更新
        protected virtual void OnActivityNodeTaskRefresh() { } //活动全服任务更新
        protected virtual void OnActivitySecondRefresh() { } //活动每秒更新函数
        protected virtual void OnActivityLaterRefresh() { } //活动构造后，3秒后触发
        protected virtual void OnParentActivityRefresh() { } //父级活动更新
        protected virtual void OnRoleItemNotify() { } //监听到通用道具变更

        public void LoadActivityListTable() {
            if (_table != null) {
                _openConditions = ConditionDataManager.ParseCondition(_table.OpenCondition);
                _closeConditions = ConditionDataManager.ParseCondition(_table.CloseCondition);
                OnActivityTableRefresh();
            }
        }

        void LoadChapterTable() {
            var table = TableManager.GetInstance().GetTable<Activity_Chapters>();
            foreach (var data in table) {
                if (data.ActivityID == TemplateId) {
                    _chapterTable = data;
                    break;
                }
            }
        }


        void LoadShopManagerTable() {
            ShopTapList = new List<Activity_ShopManager>();
            var table = TableManager.GetInstance().GetTable<Activity_ShopManager>();
            foreach (var data in table) {
                if (data.ID == TemplateId) {
                    ShopTapList.Add(data);
                }
            }

        }

        public void SetActivityData(RoleActivityOne activityOne) {
            if (activityOne != null) {
                _statData = null;
                _attrs = null;
                _taskData = null;
                _items = null;
                if (activityOne.Common != null) {
                    SetActivityConfig(activityOne.Common.Config);
                    SetStatsData(activityOne.Common.StatData);
                    SetTaskData(activityOne.Common.TaskData);
                    SetAttrData(activityOne.Common.Attrs);
                    SetItems(activityOne.Common.Items);
                    SetNodeTaskStatus(activityOne.Common.NodeTaskStatus);
                    SetTickMap(activityOne.Common.TickEventMap);
                    SetDiscountData();
                    _openingDay = activityOne.Common.Day;
                }

                _chapters = null;
                if (activityOne.Battle != null) {
                    SetChapterData(activityOne.Battle.Chapters);
                }

                if (activityOne.Skill != null)
                {
                    SetSkillData(activityOne.Skill.SkillData);
                }

                OnSetData(activityOne);
            }
        }

        public virtual int GetSettlePoolID(ERankType rankType) {
            var rankCom = GetCom<ActivityRankComponent>();
            return rankCom.GetRankInfo(rankType) != null ? rankCom.GetRankInfo(rankType).SettlePoolID : 0;
        }

        protected virtual void OnSetData(RoleActivityOne data) { }

        public void SetActivityConfig(ActivityConfig config) {
            if (config != null && _timeByPlatform) { 
                ShowTime = (ulong)config.ShowAt;
                StartTime = (ulong)config.StartAt;
                FrozenTime = (ulong)config.FreezeAt;
                CloseTime = (ulong)config.ClearAt;
            }

            //活动开启关闭时间配置到角色身上时（即创角后开启的活动），不受运营活动时间控制，移出来
            RoleStartTime = (ulong)config.RoleStartAt;
            RoleClearTime = (ulong)config.RoleClearAt;
            PreResetTime = ResetTime;
            ResetTime = (ulong)config.RoleShouldResetAt;
            RoleStartCondition = config.RoleStartCondition;
            UpdateStatus();
        }

        public void SetChapterData(MapField<int, global::Datap.ActivityChapters> chapters) {
            int count = 0;
            if (chapters != null) count = chapters.Count;
            _chapters = new Dictionary<int, ActivityChapterData>(count);
            if (chapters != null) {
                if (GetCom<ActivityScoreComponent>() != null) {
                    GetCom<ActivityScoreComponent>().SetScore(0, true);
                }

                foreach (var chapter in chapters) {
                    ActivityChapterData data = new ActivityChapterData() {
                        chapterId = chapter.Value.ChapterId,
                        score = chapter.Value.ScoreMax,
                        openTime = chapter.Value.OpenTime
                    };
                    _chapters.Add(chapter.Key, data);
                    if (GetCom<ActivityScoreComponent>() != null) {
                        if (ChapterType == EActivityChapterUpdateType.ActivityChapterUpdateTypeFixed || Utility.GameUtility.Time.IsToday((ulong)chapter.Value.OpenTime)) {
                            GetCom<ActivityScoreComponent>().SetScore(chapter.Value.ScoreMax, true);
                        }
                    }
                }
            }
        }

        public void SetSkillData(MapField<int, ActSkill> skills)
        {
            if (skills == null)
            {
                return;
            }

            if (_skills == null)
            {
                _skills = new Dictionary<int, ActivitySkillData>(skills.Count);
            }
            
            foreach (var skill in skills.Values)
            {
                _skills[skill.SkillId] = new ActivitySkillData
                {
                    skillId = skill.SkillId,
                    skillLv = skill.Level,
                };
            }

            OnActivitySkillUpdate();
        }

        public void UpdateSkillData(int skillId, int skillLv)
        {
            if (_skills == null)
            {
                _skills = new Dictionary<int, ActivitySkillData>();
            }

            _skills[skillId] = new ActivitySkillData
            {
                skillId = skillId,
                skillLv = skillLv,
            };

            OnActivitySkillUpdate();
        }

        public IReadOnlyDictionary<int, ActivitySkillData> GetSkillData()
        {
            return _skills;
        }
        
        public void UpdateNodeStat(MapField<int, long> csNodeStat)
        {
            _nodeStat = csNodeStat;
            OnActivityNodeStatRefresh();
        }
        
        public bool GetNodeStatValue(int conditionId, out long nodeStat)
        {
            if (_nodeStat == null)
            {
                nodeStat = default;
                return false;
            }
            
            return _nodeStat.TryGetValue(conditionId, out nodeStat);
        }
        
        public void SetNodeTaskStatus(MapField<int, int> data)
        {
            _nodeTaskStatus = data;
        }

        public void SetTickMap(MapField<int, long> data) {
            if (data == null)
                return;

            if (_tickMap == null) {
                _tickMap = data;
            }
            else {
                foreach (var item in data) {
                    if (_tickMap.ContainsKey(item.Key)) {
                        _tickMap[item.Key] = item.Value;
                    }
                    else {
                        _tickMap.Add(item.Key,item.Value);
                    }
                }       
            }
        }        

        public bool GetNodeTaskStatus(int taskId, out int taskStatus)
        {
            if (_nodeTaskStatus == null)
            {
                taskStatus = default;
                return false;
            }
            
            return _nodeTaskStatus.TryGetValue(taskId, out taskStatus);
        }
        
        public void UpdateNodeTaskStatus(int taskId)
        {
            if (_nodeTaskStatus == null)
            {
                _nodeTaskStatus = new MapField<int, int>();
            }
            
            _nodeTaskStatus[taskId] = (int)TaskProcessStatus.GotAward;
            OnActivityNodeTaskRefresh();
        }

        private bool _laterLimit;
        private int _laterTimer;
        
        public void ActivitySecondUpdate()
        {
            OnActivitySecondRefresh();

            if (!_laterLimit && _laterTimer++ >= 3)
            {
                _laterLimit = true;
                OnActivityLaterRefresh();
            }
        }

        public virtual void UpdateSeverDailyResetTime() {
            if (GetCom<ActivityScoreComponent>() != null) {
                if (_chapters != null) {
                    foreach (var chapter in _chapters.Values) {
                        if (Utility.GameUtility.Time.IsToday((ulong)chapter.openTime)) {
                            GetCom<ActivityScoreComponent>().SetScore(chapter.score, true);
                            break;
                        }
                    }
                }
            }
        }

        public IReadOnlyDictionary<int, ActivityChapterData> GetChapters() {
            return _chapters;
        }

        public void SetChapterData(RepeatedField<int> chapters, RepeatedField<int> regions) {
            _chapters = new Dictionary<int, ActivityChapterData>(1);
            if (chapters != null && chapters.Count > 0) {
                ActivityChapterData data = new ActivityChapterData() {
                    chapterId = chapters[0],
                    // score = chapter.Value.ScoreMax,
                    // openTime = chapter.Value.OpenTime
                };
                _chapters.Add(0, data);
            }
        }

        public void SetItems(RepeatedField<global::Datap.Item> list) {
            _items = new Dictionary<int, PropModel>(list.Count);
            foreach (var item in list) {
                _items.Add(item.Id, new PropModel(item.Id, item.Num));
            }

            OnActivityItemRefresh();
        }

        public IPropModel GetItemModel(int id)
        {
            if (_items != null && _items.TryGetValue(id, out var model))
                return model;

            return null;
        }

        public long GetItemNum(int id) {
            if (_items != null && _items.TryGetValue(id, out var model))
                return model.Num;

            return 0;
        }

        public IReadOnlyDictionary<int,PropModel> GetItems() {
            return _items;
        }

        public string GetSubPrefabPath(int index) {
            if (_templateTable != null && _templateTable.SubPrefabPaths != null && _templateTable.SubPrefabPaths.Count > index) {
                string replacePath =  _templateTable.SubPrefabPaths[index].Replace("\n","");
                string retPath = string.Empty;
                foreach (var item in replacePath) {
                    if(item != ' ') {
                        retPath += item;
                    }
                }
                return retPath;
            }
            return string.Empty;
        }

        public ReplicaConfig GetParentPrefabReplicaConfig() {
            return new ReplicaConfig(_templateTable.PrefabReplicaId);
        }

        public ReplicaConfig GetSubPrefabReplicaConfig(int index) {
            if (_templateTable != null && _templateTable.SubPrefabReplicaIds != null && _templateTable.SubPrefabReplicaIds.Count > index) {
                return new ReplicaConfig(_templateTable.SubPrefabReplicaIds[index]);
            }

            return default;
        }

        public int GetChapterVictoryTimes(int chapterId) { //获取活动相关的章节胜利次数
            return (int)GetStatValue(EStatPeriodType.StatPeriodForever, StatModel.KStatBattleVictoryTimes, chapterId, out bool isExistStatData);
        }

        public void UpdateItems(RepeatedField<global::Datap.Item> list)
        {
            if (_items == null)
            {
                SetItems(list);
            }
            else
            {
                foreach (var item in list)
                {
                    if (_items.TryGetValue(item.Id, out var model))
                    {
                        model.UpdateNum(item.Num);
                    }
                    else
                    {
                        _items.Add(item.Id, new PropModel(item.Id, item.Num));
                    }
                }

                OnActivityItemRefresh();
            }
        }

        public void UpdateExChangeResp() {
            OnExChangeResp();
        }
        
        public void UpdateRoleItemNotify() {
            OnRoleItemNotify();
        }

        public void UpdateTaskStatus() {
            OnActivityTaskRefresh();
        }

        public void UpdateCommomStat() {
            OnCommomStatRefresh();
        }

        public void AddComponent(ActivityComponent component) {
            if (_componentList != null)
                _componentList.Add(component);
        }

        public virtual void SetRoleBriefInfo(EUIEventID eventID) {
            var rankCom = GetCom<ActivityRankComponent>();
            if (rankCom != null) {
                rankCom.SetBriefInfo();
            }
        }

        // 折扣数据
        public virtual void SetDiscountData() {
            var discountComp = GetCom<ActivityDiscountComponent>();
            if(discountComp == null) {
                return;
            }

            bool isRefresh = false;
            if(discountComp.DiscountItems != null && discountComp.DiscountItems.Count > 0) {
                foreach (var item in discountComp.DiscountItems) {
                    var shopGoodsItem = TableManager.GetInstance().GetTableItem<Shop_Goods>(item.GoodsID);
                    if(shopGoodsItem != null && shopGoodsItem.GoodsBuyType.Equals(EGoodsBuyType.GoodsBuyTypeMonthCard)) {
                        var remainCount = discountComp.GetDiscountRemainCount(item.DiscountID);
                        if(ActivityControllerHelper.IsInvalidActivity(this, false)) {
                            RechargeManager.GetInstance().SetMonthDiscountData(item.GoodsID, 0, 0, Id);
                        }
                        else {
                            RechargeManager.GetInstance().SetMonthDiscountData(item.GoodsID, item.DiscountID, remainCount, Id);
                        }

                        isRefresh = true;
                    }
                }
            }

            if (isRefresh) {
                UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnSetDiscountData, new UIParam<int>(Id));
            }
        }

        public void SetStatsData(MapField<int, global::Datap.RoleStatPeriod> data) {
            if (data == null) return;
            if (_statData == null) {
                _statData = data;
            }
            else {
                foreach (var stat in data) {
                    if (_statData.TryGetValue(stat.Key, out RoleStatPeriod localStatPeriod)) {
                        foreach (var roleStatOne in stat.Value.StatData) {
                            if (localStatPeriod.StatData.TryGetValue(roleStatOne.Key, out var localStatOne)) {
                                foreach (var item in roleStatOne.Value.Stat) {
                                    if (localStatOne.Stat.ContainsKey(item.Key)) {
                                        localStatOne.Stat[item.Key] = item.Value;
                                    }
                                    else {
                                        localStatOne.Stat.Add(item.Key, item.Value);
                                    }
                                }
                            }
                            else {
                                localStatPeriod.StatData.Add(roleStatOne.Key, roleStatOne.Value);
                            }
                        }
                    }
                    else {
                        _statData.Add(stat.Key, stat.Value);
                    }
                }
            }

            OnStatUpdate();
        }

        protected virtual void OnStatUpdate() { }

        public void SetTaskData(MapField<int, global::Datap.RoleActivityTask> tasks) {
            if (tasks == null) return;
            if (_taskData == null) {
                _taskData = tasks;
            }
            else {
                foreach (var task in tasks) {
                    if (_taskData.ContainsKey(task.Key)) {
                        var roleTasks = _taskData[task.Key].Tasks;
                        if (task.Value.Tasks == null) continue;
                        foreach (var item in task.Value.Tasks) {
                            if (roleTasks.ContainsKey(item.Key)) {
                                roleTasks[item.Key] = item.Value;
                            }
                            else {
                                roleTasks.Add(item.Key, item.Value);
                            }
                        }
                    }
                    else {
                        _taskData.Add(task.Key, task.Value);
                    }
                }
            }
            OnActivityAwardTaskRefresh();
        }

        public void SetAttrData(MapField<int, int> attrs) {
            if (attrs == null) return;
            if (_attrs == null) {
                _attrs = attrs;
            }
            else {
                foreach (var attr in attrs) {
                    if (_attrs.ContainsKey(attr.Key)) {
                        _attrs[attr.Key] = attr.Value;
                    }
                    else {
                        _attrs.Add(attr.Key, attr.Value);
                    }
                }
            }
            OnActivityAttrRefresh();
        }

        public void UpdateCloseTime(ulong unixTime = 0) {
            if (unixTime != 0) {
                CloseTime = unixTime;
                return;
            }
            long time;
            if (_closeConditions != null) {
                foreach (var item in _closeConditions) {
                    if (item.ConditionId == Utility.GameUtility.ConstValue.GetGlobalIntValue(EGlobalConfig.Global_RegisterDayCountId)) {
                        time = item.Param1 - 1;
                        CloseTime = PlayerDataManager.GetInstance().GetResetDailyTime() + (ulong)((time - PlayerDataManager.GetInstance().FindStatValue(EStatPeriodType.StatPeriodForever, StatModel.KStatCond, Utility.GameUtility.ConstValue.GetGlobalIntValue(EGlobalConfig.Global_RegisterDayCountId))) * Utility.GameUtility.Time.DAY_SECONDS);
                        return;
                    }

                    var cond = TableManager.GetInstance().GetTableItem<Condition_Condition>(item.ConditionId);
                    if (cond != null) {
                        if (cond.StatType == EConditionParamterType.LootPoolOpenDays) {
                            time = item.Param1 - 1;
                            CloseTime = PlayerDataManager.GetInstance().GetResetDailyTime() + (ulong)(time - PlayerDataManager.Instance.FindStatValue(EStatPeriodType.StatPeriodForever, StatModel.KStatCond, item.ConditionId)) * (ulong)Utility.GameUtility.Time.DAY_SECONDS;
                            return;
                        } else if (cond.StatType == EConditionParamterType.ActivityStartDays) {
                            time = item.Param1 - 1;
                            CloseTime = PlayerDataManager.GetInstance().GetResetDailyTime() + (ulong)(time - ConditionDataManager.GetCounterValue(item.ConditionId)) * (ulong)Utility.GameUtility.Time.DAY_SECONDS;
                            return;
                        }
                    }
                }
            }
        }

        public ulong GetActivityRemainTime(bool isApplyFreeze = false) { //距离活动结束/重置时间
            var serverTime = TimeManager.GetInstance().GetServerTimeSeconds();
            
            // 回流活动是重置时间
            if(ResetTime > 0 && ResetTime > serverTime) {
                return ResetTime - serverTime;
            }

            if (isApplyFreeze && FrozenTime > 0 && FrozenTime > serverTime) {
                return FrozenTime - serverTime;
            }

            if (CloseTime > serverTime) {
                return CloseTime - serverTime;
            }
            return 0;
        }

        //距离活动结束/重置时间的文本描述
        private StringBuilder _stringBuilder;
        public string GetActivityRemainTimeStr(string descTitleKey = "TimeLeft", bool isApplyFreeze = false) { 
            if (_stringBuilder == null) {
                _stringBuilder = new StringBuilder();
            }

            _stringBuilder.Clear();
            _stringBuilder.Append(LocalizationManager.GetTranslation(descTitleKey));
            var time = Utils.ProjectUtils.GetDhmsFromSeconds((float)GetActivityRemainTime(isApplyFreeze));
            if (time.d > 0) {
                _stringBuilder.Append(time.d).Append(LocalizationManager.GetTranslation("Day")).Append(time.h).Append(LocalizationManager.GetTranslation("Hour")).Append(time.m).Append(LocalizationManager.GetTranslation("Minute"));
            }
            else if (time.h > 0) {
                _stringBuilder.Append(time.h).Append(LocalizationManager.GetTranslation("Hour")).Append(time.m).Append(LocalizationManager.GetTranslation("Minute"));
            }
            else {
                _stringBuilder.Append(time.m).Append(LocalizationManager.GetTranslation("Minute"));
            }

            return _stringBuilder.ToString();
        }

        public ulong GetActivityFrozenTime() {//距离活动冻结时间
            var serverTime = TimeManager.GetInstance().GetServerTimeSeconds();
            if (FrozenTime > serverTime) {
                return FrozenTime - serverTime;
            }
            return 0;
        }

        public long GetActivityTickValue(int key) {
            if (_tickMap != null && _tickMap.TryGetValue(key, out long value)) {
                return value;
            }
            return 0;
        }

        public int GetActivityAttrValue(int key) {
            if (_attrs != null && _attrs.TryGetValue(key, out int value)) {
                return value;
            }
            return 0;
        }

        public TaskProcessStatus GetActivityTaskState(int moudleKey, int taskKey) {
            if (_taskData != null && _taskData.TryGetValue(moudleKey, out var map)) {
                if (map != null && map.Tasks != null && map.Tasks.TryGetValue(taskKey, out var state))
                    return state;
            }
            return TaskProcessStatus.InProgress;
        }

        public long CheckStatValue(EStatPeriodType statPeriod, StatModel statModel, int statId, out bool isExistStatData) {
            isExistStatData = false;

            if (_statData != null && _statData.TryGetValue((int)statPeriod, out var stat)) {
                if (stat != null && stat.StatData.TryGetValue((int)statModel, out var map)) {
                    if (map != null && map.Stat != null && map.Stat.TryGetValue(statId, out var value)) {
                        isExistStatData = true;
                        return value;
                    }
                }
            }

            return 0;
        }

        public long GetStatValue(EStatPeriodType statPeriod, StatModel statModel, int statId) {
            if (_statData != null && _statData.TryGetValue((int)statPeriod, out var stat)) {
                if (stat != null && stat.StatData.TryGetValue((int)statModel, out var map)) {
                    if (map != null && map.Stat != null && map.Stat.TryGetValue(statId, out var value)) {
                        return value;
                    }
                }
            }

            return 0;
        }
        
        public long GetStatValue(EStatPeriodType statPeriod, StatModel statModel, long statId, out bool isExistStatData) {
            if (_statData != null && _statData.TryGetValue((int)statPeriod, out var stat)) {
                if (stat != null && stat.StatData.TryGetValue((int)statModel, out var map)) {
                    if (map != null && map.Stat != null && map.Stat.TryGetValue(statId, out var value)) {
                        isExistStatData = true;
                        return value;
                    }
                }
            }

            isExistStatData = false;
            return 0;
        }

        public bool IsFindStatValue(EStatPeriodType statPeriod, StatModel statModel, int statId) {
            if (_statData != null && _statData.TryGetValue((int)statPeriod, out var stat)) {
                if (stat != null && stat.StatData.TryGetValue((int)statModel, out var map)) {
                    if (map != null && map.Stat != null && map.Stat.TryGetValue(statId, out var value))
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 更新活动状态
        /// </summary>
        /// <returns>发生变更</returns>
        public bool UpdateStatus() {
            var currStatus = Status;
            if (!_timeByPlatform) {
                if (_closeConditions != null && _closeConditions.Count > 0 && Status != EActivityStatus.Close) {
                    if (ConditionDataManager.CheckCondition(_closeConditions)) {
                        Status = EActivityStatus.Close;
                    }
                }

                if (Status == EActivityStatus.ToOpen) {
                    if (IsPassOpenConditions) {
                        Status = EActivityStatus.InProgress;
                    }
                }
                else if(Status == EActivityStatus.InProgress) {
                    if(PreResetTime > 0 && ResetTime <= 0 && RoleStartTime <= 0) {
                        Status = EActivityStatus.Reset;
                    }
                }
            }
            else {
                var serverTime = TimeManager.Instance.GetServerTimeSeconds();
                if (serverTime >= CloseTime || (_closeConditions != null && _closeConditions.Count > 0 && ConditionDataManager.CheckCondition(_closeConditions))) {
                    Status = EActivityStatus.Close;
                }
                else if (serverTime < ShowTime) {
                    Status = EActivityStatus.ToOpen;
                }
                else if (serverTime >= ShowTime && serverTime < StartTime) {
                    Status = EActivityStatus.Show;
                }
                else if (serverTime >= StartTime && serverTime < FrozenTime && IsPassOpenConditions) {
                    Status = EActivityStatus.InProgress;
                }
                else if (serverTime >= FrozenTime && serverTime < CloseTime) {
                    Status = EActivityStatus.Frozen;
                }
            }

            if (Status != currStatus) {
                RefreshRedPointByUpdateState();
            }

            return Status != currStatus;
        }

        public virtual void RefreshRedPointByUpdateState() {
            var taskCom = GetCom<ActivityTaskComponent>();
            taskCom?.CheckAllTaskRedPoint();
        }

        public virtual void SetActivityRedPointValue(ERedPointId redPointId, int value = 1, long subType = -1, long type = -1) {
            if (Status.Equals(EActivityStatus.InProgress)) {
                RedPointDataManager.GetInstance().SetValue(redPointId, value, subType, type);
            }
            else {
                RedPointDataManager.GetInstance().SetValue(redPointId, 0, subType, type);
            }
        }

        /// <summary>
        /// 获取component
        /// </summary>
        /// <returns></returns>
        public T GetCom<T>() where T : ActivityComponent {
            foreach (var com in _componentList) {
                if (com is T targetCom)
                    return targetCom;
            }
            return null;
        }

        public List<T> GetComps<T>() where T : ActivityComponent {
            List<T> comps = null;
            foreach (var com in _componentList) {
                if (com is T targetCom) {
                    if (comps == null) { 
                        comps = new List<T>();
                    }
                    comps.Add(targetCom);
                }       
            }
            return comps;
        }

        public long GetHighScore(){
            var com = GetCom<ActivityScoreComponent>();
            return com == null ? 0 : com.HighScore;
        }

        public IReadOnlyList<int> GetDailyTask(){
            var com = GetCom<ActivityTaskComponent>();
            return com == null ? new List<int>() : com.DailyTaskList;
        }       

        public IReadOnlyList<int> GetWeeklyTask(){
            var com = GetCom<ActivityTaskComponent>();
            return com == null ? new List<int>() : com.WeeklyTaskList;
        }

        public IReadOnlyList<int> GetForeverTask(){
            var com = GetCom<ActivityTaskComponent>();
            return com == null ? new List<int>() : com.ForeverTaskList;
        }

        public IReadOnlyList<int> GetForeverTask2() {
            var comp = GetCom<ActivityTaskComponent>();
            return comp == null ? new List<int>() : comp.ForeverTaskList2;
        }

        public List<ITaskModel> GetTaskModels(ETaskModule taskType, int rangeValue = 0) {
            var com = GetCom<ActivityTaskComponent>();
            List<ITaskModel> taskModels = new List<ITaskModel>();
            if (com == null) {
                return taskModels;
            }

            if (taskType == ETaskModule.DailyTask) {
                if (com.DailyTaskList != null) {
                    foreach (var item in com.DailyTaskList) {
                        taskModels.Add(TaskDataManager.GetInstance().GetTask(item));
                    }
                }
            }
            else if (taskType == ETaskModule.WeeklyTask) {
                if (com.WeeklyTaskList != null) {
                    foreach (var item in com.WeeklyTaskList) {
                        taskModels.Add(TaskDataManager.GetInstance().GetTask(item));
                    }
                }
            }
            else if (taskType == ETaskModule.MainlineTask) {
                List<int> foreverTaskList = new List<int>();
                if (rangeValue == 1) {
                    foreverTaskList = com.ForeverTaskList as List<int>;
                }
                else if (rangeValue == 2) {
                    foreverTaskList = com.ForeverTaskList2 as List<int>;
                }
                else {
                    if (com.ForeverTaskList != null) {
                        foreverTaskList.AddRange(com.ForeverTaskList);
                    }

                    if (com.ForeverTaskList2 != null) {
                        foreverTaskList.AddRange(com.ForeverTaskList2);
                    }
                }

                if (foreverTaskList != null) {
                    foreach (var item in foreverTaskList) {
                        taskModels.Add(TaskDataManager.GetInstance().GetTask(item));
                    }
                }
            }

            return taskModels;
        }

        public string GetTemplateItemData(int index) {
            if (_templateTable != null && _templateTable.Item.Count > index)
                return _templateTable.Item[index].Replace("\n", "");
            else
                return string.Empty;
        }

        public bool IsChecked() {
            return PlayerDataManager.GetInstance().GetSaveData($"activity{Id}CheckedRedPoint", 0) == 1;
        }

        public void SetChecked() {
            PlayerDataManager.GetInstance().SaveData($"activity{Id}CheckedRedPoint", 1);
        }

        /// <summary>
        /// 商店页签是否开放
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool IsShopOpen(Activity_ShopManager data) {
            if (data.ID == TemplateId) {
                if (ConditionDataManager.CheckCondition(data.OpenCondition) && StartTime + (ulong)data.OpenTime * 3600 <= TimeManager.GetInstance().GetServerTimeSeconds()) {
                    return true;
                }
            }

            return false;
        }

        public virtual void CheckTaskRedPoint(ITaskModel task) {
            GetCom<ActivityTaskComponent>()?.CheckTaskRedPoint(task);
        }

        public virtual bool IsShopCompCanLottery() {
            return false;
        }

        /// <summary>
        /// 获取活动下发的奖励道具: 限时掉落模块 (后续如果再有其它模块再添加)
        /// </summary>
        /// <returns></returns>
        public virtual List<(int, EStatPeriodType, int, int)> GetActivityAwardsByLevelId(int levelId, bool isLimitForever = false) {
            var dropComp = GetCom<ActivityDropComponent>();
            if (dropComp == null) {
                return null;
            }

            return dropComp.GetAwardsConfigByLevelId(levelId, isLimitForever);
        }


        public virtual void OnRemoveSelf() {
            this.Status = EActivityStatus.Close;
        }
        
        public void SetSubActivityParent()
        {
            if (SubActivities?.Count <= 0)
            {
                return;
            }
            
            foreach (var subValue in SubActivities)
            {
                ActivityDataManager.GetInstance().GetActivityByTemplateId(subValue)?.SetParentActivityId(TemplateId);
            }
        }

        public void SetParentActivityId(int templateId)
        {
            ParentActivityId = templateId;
            OnParentActivityRefresh();
        }
        
        public ActivityModel GetParentModel()
        {
            var activtyModel = ActivityDataManager.GetInstance().GetActivityByTemplateId(ParentActivityId);
            return activtyModel;
        }
        
        public T GetParentModel<T>()
        {
            var activtyModel = ActivityDataManager.GetInstance().GetActivityByTemplateId(ParentActivityId);
            if (!(activtyModel is T parentModel))
            {
                return default;
            }

            return parentModel;
        }

        public T GetChildModel<T>()
        {
            foreach (var item in SubActivities)
            {
                var activtyModel = ActivityDataManager.GetInstance().GetActivityByTemplateId(item);
                if (activtyModel is T childModel)
                {
                    return childModel;
                }
            }

            return default;
        }

        /// <summary>
        /// 获取服务端记录的满足此活动开启的条件值
        /// </summary>
        /// <条件ID, 条件值>
        /// <returns></returns>
        public virtual Dictionary<int, int> GetRoleStartConditionValues() {
            Dictionary<int, int> retDicts = new Dictionary<int, int>();
            if (RoleStartCondition == null || RoleStartCondition.List == null || RoleStartCondition.List.Count <= 0) {
                return retDicts;
            }

            if(RoleStartCondition.List[0].List == null || RoleStartCondition.List[0].List.Count <= 0) {
                return retDicts;
            }

            foreach (var items in RoleStartCondition.List) {
                if(items.List != null && items.List.Count >= 2) {
                    if (retDicts.Keys.Contains(items.List[0])) {
                        retDicts[items.List[0]] = items.List[1];
                    }
                    else {
                        retDicts.Add(items.List[0], items.List[1]);
                    }
                }
            }

            return retDicts;
        }

        /// <summary>
        /// 不同活动Model 区别做出监听反应, 所以父类这里实现虚拟方法, 子类负责具体实现
        /// </summary>

        // 角色全stat数据变更: CSMsgID.KCsmsgRoleDataSyncNotify 
        public virtual void OnRoleAllStatChange() {
            SetDiscountData();
        }

        // 角色全stat数据增量更改: CSMsgID.KCsmsgStatSingleDataNotify 
        public virtual void OnHandleRoleSingleStatChange() {
            SetDiscountData();
        }

        // 监听到重置时间: CSMsgID.KCsmsgStatSyncNotify
        public virtual void OnResetTimeChange() {
            SetDiscountData();
        }

        public virtual void OnShareAwardResp() {

        }

        public virtual string UniqueSaveKey(params string[] keyPrefixs) {
            string keyPrefixsStr = string.Empty;
            if(keyPrefixs != null && keyPrefixs.Length > 0) {
                foreach (var item in keyPrefixs) {
                    keyPrefixsStr += item;
                    keyPrefixsStr += "_";
                }
            }

            string saveSuffix = $"{Id}_{PlayerDataManager.GetInstance().UID}";

            if (string.IsNullOrEmpty(keyPrefixsStr)) {
                return saveSuffix;
            }
            else {
                return $"{keyPrefixsStr}{saveSuffix}";
            }
        }

        //使用活动道具回调
        public virtual void OnActivityPropUse(int propId, int propNum) { 
        }
    }

    // 新手任务活动 - 任务数据Model
    public class NoviciateTaskModel {
        public long ProgressValue { get { return PlayerDataManager.GetInstance().FindStatValue(EStatPeriodType.StatPeriodForever, Datap.StatModel.KStatCond, Utility.GameUtility.ConstValue.GetGlobalIntValue(EGlobalConfig.Global_NoviciatetTaskCountId)); } }
        public int ProgressTotalValue { set; get; }
        Dictionary<int, List<ITaskModel>> _noviciateTaskDic = new Dictionary<int, List<ITaskModel>>();
        public ITaskModel FinalTask { set; get; }

        ActivityModel _activity;
        public string BannerImage => _activity != null ? _activity.Bg : string.Empty;
        public NoviciateTaskModel(ActivityModel activityModel) {
            _activity = activityModel;
            LoadTask();
        }

        public void LoadTask() {
            _noviciateTaskDic.Clear();
            var tablelist = TableManager.GetInstance().GetTable<EightDaySign_TaskList>();
            if (tablelist != null) {
                for (int i = 0; i < tablelist.Count; i++) {
                    if (!_noviciateTaskDic.TryGetValue(tablelist[i].Day, out List<ITaskModel> taskList)) {
                        taskList = new List<ITaskModel>();
                        _noviciateTaskDic.Add(tablelist[i].Day, taskList);
                    }
                    if (tablelist[i].Tasks != null && taskList != null) {
                        foreach (var taskId in tablelist[i].Tasks) {
                            taskList.Add(TaskDataManager.GetInstance().GetTask(taskId));
                        }
                    }

                }
            }
            else {
                DBug.LogError("Loading Table EightDaySign_TaskList is null!");
            }
            //总奖励点
            if (_noviciateTaskDic.TryGetValue(0, out var list)) {
                foreach (var item in list) {
                    if (item.GoalValue > ProgressTotalValue) {
                        FinalTask = item;
                        ProgressTotalValue = (int)item.GoalValue;
                    }
                }
            }
        }

        public Dictionary<int, List<ITaskModel>> GetNoviciateTaskDic() {
            return _noviciateTaskDic;
        }

        public List<ITaskModel> GetTotalTaskList() {
            if (_noviciateTaskDic.TryGetValue(0, out var list))
                return list;
            return null;
        }

        public int GetActivityTotalDay() {
            return _noviciateTaskDic.Count - 1;
        }

        public EActivityStatus GetActivityState() {
            return _activity.Status;
        }

        public ulong GetRemainTime() {
            return _activity.GetActivityRemainTime();
        }

        public int GetActivityId() {
            return _activity.Id;
        }

        public List<ITaskModel> GetTaskList(int day) {
            if (_noviciateTaskDic.TryGetValue(day, out var list))
                return list;
            return null;
        }

        public List<ITaskModel> GetSortTaskList(int day) {
            if (_noviciateTaskDic.TryGetValue(day, out var list)) {
                list.Sort(TaskDataManager.Instance.CompareTask_SortValue);
                return list;
            }
            return null;
        }

    }

    //分享活动数据
    public class ShareActivityModel : ActivityModel {
        public List<ITaskModel> Tasks => TaskDataManager.Instance.GetTaskModuleList(ETaskModule.ShareTask);

        public ShareActivityModel(int id, Activity_ActivityList table) : base(id, table) {
            foreach (var task in Tasks)
            {
                task.SetActivityId(Id);
            }
        }

        public override void UpdateSeverDailyResetTime() {
            base.UpdateSeverDailyResetTime();
            OnActivityTableRefresh();
        }

        public override bool IsOpen {
            get {
                bool baseOpen = base.IsOpen;

                var tasks = TaskDataManager.Instance.GetTaskModuleList(ETaskModule.ShareTask);
                if (tasks == null) return baseOpen;

                bool isAllTaskRewardGot = true;

                foreach (var task in tasks) {
                    if (task.Status != ETaskStatus.GotAward) {
                        isAllTaskRewardGot = false;
                        break;
                    }
                }

                return baseOpen && !isAllTaskRewardGot;
            }
        }

        [Serializable]
        public class ShareActivitySave {
            public long TodayStamp;
            public bool TodayIsCheckShareTab;

            public ShareActivitySave(long t1, bool t2) {
                TodayStamp = t1;
                TodayIsCheckShareTab = t2;
            }
        }


        protected override void OnActivityTableRefresh() {
            base.OnActivityTableRefresh();
            // 每日分享任务 红点
            if (IsOpen) {
                var tasks = Tasks;
                foreach (var task in tasks) {
                    if (task.Status == ETaskStatus.Done) {
                        RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareTask, 1);
                        break;
                    }
                }

                // 每日分享每日查看 红点: 根据对应的 uid 存储来读取 每日分享 查看记录
                long todayStamp = (long)PlayerDataManager.GetInstance().GetResetDailyTime();
                if (todayStamp == (long)0) {
                    return;     // 服务器时间还没更新, 以下判断有误
                }

                ShareActivitySave shareActivitySave = GetShareActivitySave();
                if (shareActivitySave == null) {
                    RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareDaily, 1);
                    SetShareActivitySave(todayStamp, false);
                }
                else {
                    if (shareActivitySave.TodayStamp == todayStamp) {
                        if (shareActivitySave.TodayIsCheckShareTab) {
                            RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareDaily, 0);
                        }
                        else {
                            RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareDaily, 1);
                        }
                    }
                    else {
                        RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareDaily, 1);
                        SetShareActivitySave(todayStamp, false);
                    }
                }
            }
            else {
                RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareTask, 0);
                RedPointDataManager.Instance.SetValue(ERedPointId.ActivityShareDaily, 0);
            }
        }
    
        public ShareActivitySave GetShareActivitySave() {
            long uid = PlayerDataManager.Instance.UID;
            return Utility.GameUtility.LoadClassObject<ShareActivitySave>(uid.ToString());
        }
        
        public void SetShareActivitySave(long todayStamp, bool isTodayChecked) {
            ShareActivitySave newSave = new ShareActivitySave(todayStamp, isTodayChecked);
            long uid = PlayerDataManager.Instance.UID;
            Utility.GameUtility.SaveClassObject<ShareActivitySave>(uid.ToString(), newSave);
        }
        
        public void SetShareActivitySave(bool isTodayChecked) {
            long uid = PlayerDataManager.Instance.UID;
            long todayStamp = (long)PlayerDataManager.GetInstance().GetResetDailyTime();
            ShareActivitySave newSave = new ShareActivitySave(todayStamp, isTodayChecked);
            Utility.GameUtility.SaveClassObject<ShareActivitySave>(uid.ToString(), newSave);
        }

        // #END
    }
}
