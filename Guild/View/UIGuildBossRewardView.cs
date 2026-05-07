using Assets.ILRunTime_Project.Widgets;
using Csp;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossRewardView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void OnRewardItemClick(TaskData taskData);
        }

        public struct TaskData {
            public string Title;
            public int Layer;
            public int BossID;
            public int BossIndex;
            public int DmgIndex;
            public IReadOnlyList<IPropModel> PropModels;
            public CSClanBossTaskType TaskType;
            public ETaskStatus TaskStatus;
        }

        public struct ViewData {
            public IReadOnlyList<TaskData> PassRewards;
            public IReadOnlyDictionary<int, List<TaskData>> DmgRewards;
            public IReadOnlyDictionary<int, string> DmgRewardTagTitles;
            public IReadOnlyDictionary<int, IReadOnlyList<TaskData>> KillRewards; 
        }

        enum TagIndex {
            PassRewards = 0,
            KillRewards,
            DmgRewards,
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField, VarArray(3)] List<Toggle> _toggles;
        [SerializeField, VarArray(3)] List<UIRedPointItem> _redPointLs;
        [SerializeField] ToggleGroup _toggleGroup;
        [SerializeField] UIScrollRect _tagScrollRect;
        [SerializeField] RectTransform _tagScrollRectTrans;
        [SerializeField] RectTransform _tagScrollContentTrans;
        [SerializeField] GameObject _redpointTipGo;
        [SerializeField] UIBindScript _uIScrollView;
        [SerializeField] UIBindScript _uIScrollView_Dmg;
        [SerializeField] [VarArray(2)] private List<string> _itemPrefabPaths;
        [SerializeField] private Vector2 _tileUISize;
        [SerializeField] private Vector2 _contextUISize;
        
        UIScrollVarietyRect _uIScrollVariety = new UIScrollVarietyRect();
        UIScrollVarietyRect _uIScrollVariety_Dmg = new UIScrollVarietyRect();
        enum ScrollItemType {
            Title,
            Content,
        }
        Dictionary<int, (ScrollItemType, int)> _scrollContentInfo = new Dictionary<int, (ScrollItemType, int)>(); //key : Scroll index  item1: 1：标题 2：奖励  item2: 各自列表的实际index\
        List<string> _titleList = new List<string>();
        ViewData _viewData;
        TagIndex _curIndex = 0;
        IReadOnlyList<TaskData> _curList;
        int _dmgIndex = 1; //伤害对应bossIndex

        float _redPointWidth = 20f;
        float _redPointCheckDelta = 0;
        float _redPointCheckCD = 0.5f;
        bool _isInit = false;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            UpdateView(param);

            _tagScrollRect.SetElementAmount(_viewData.DmgRewards.Count);

            _isInit = true;
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();

            for (int i = 0; i < _toggles.Count; ++i) {
                var toggle = _toggles[i];
                toggle?.RemoveAllListeners();
            }
        }

        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);
            if (!_isInit)
                return;
            _redPointCheckDelta += Time.deltaTime;
            if (_redPointCheckDelta >= _redPointCheckCD) {
                _redPointCheckDelta -= _redPointCheckCD;
                var displayRect = _tagScrollRectTrans;
                Vector3 rootPos = _tagScrollContentTrans.anchoredPosition;
                for (int i = 0; i < _tagScrollRect.GetElementAmount(); ++i) {
                    var item = _tagScrollRect.GetElemenet(i) as UIGuildBossRewardDmgTag;
                    if (item != null && item.IsRedPointShow()) {
                        var rect = (item.gameObject.transform as RectTransform);
                        if (rect.offsetMax.x + rootPos.x > displayRect.sizeDelta.x + _redPointWidth) {
                            _redpointTipGo.SetActive(true);
                            return;
                        }
                    }
                }
                _redpointTipGo.SetActive(false);
            }
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);

            _tagScrollRect.Initialize(_controller);
            _tagScrollRect.onItemVisiable = OnTagVisiable;
            _tagScrollRect.OnCreateItemsComplete = OnTagCreateComplete;

            _uIScrollVariety.SetBindScript(_uIScrollView);
            _uIScrollVariety.onItemVisiable = OnItemScrollVisiable;
            _uIScrollVariety.OnCreateItemsComplete = OnItemCreateComplete;
            _uIScrollVariety.InitialLizeWithExternalElement(_itemPrefabPaths, _controller);

            _uIScrollVariety_Dmg.SetBindScript(_uIScrollView_Dmg);
            _uIScrollVariety_Dmg.onItemVisiable = OnItemScrollVisiable;
            _uIScrollVariety_Dmg.OnCreateItemsComplete = OnItemCreateComplete;
            _uIScrollVariety_Dmg.InitialLizeWithExternalElement(_itemPrefabPaths, _controller);

            for (int i = 0; i < _toggles.Count; ++i) {
                int index = i;
                var toggle = _toggles[i];
                toggle.onValueChanged.AddListener((bool result) => {
                    if(result) {
                        if (_curIndex != (TagIndex)index) {
                            _curIndex = (TagIndex)index;
                            OnSelectTag(_curIndex);
                        }
                        SoundManager.Instance.Play("tap_button");
                    }
                });
            }

            for (int i = 0; i < _redPointLs.Count; ++i) {
                var redPoint = _redPointLs[i];
                redPoint.SetParam(-1, i + 1);
            }
        }

        public void UpdateView(UIParam param) {
            if (param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                OnSelectTag(_curIndex);
            }
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void OnSelectTag(TagIndex index) {
            _tagScrollRect.gameObject.SetActive(false);
            if (index == TagIndex.PassRewards) {
                UpdateList(_viewData.PassRewards);
            }
            else if(index == TagIndex.KillRewards) {
                UpdateBossKillList();
            }
            else if(index == TagIndex.DmgRewards) {
                if(_viewData.DmgRewards.TryGetValue(_dmgIndex, out var list)) {
                    UpdateList(list);
                }
                _tagScrollRect.gameObject.SetActive(true);
            }
        }

        private void UpdateBossKillList() {
            _scrollContentInfo.Clear();
            var listVec = new List<Vector2>();
            var sortList = new List<int>();

            List<TaskData> taskDataList = new List<TaskData>();
            foreach (var kv in _viewData.KillRewards) {
                var layer = kv.Key;
                var taskData = kv.Value;

                _titleList.Add(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("CL_Team_FloorIndex"), layer));
                listVec.Add(new Vector2(_tileUISize.x, _tileUISize.y));
                sortList.Add(0);
                _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Title, _titleList.Count - 1));

                for (int i = 0; i < taskData.Count; ++i) {
                    listVec.Add(new Vector2(_contextUISize.x, _contextUISize.y));
                    sortList.Add(1);
                    taskDataList.Add(taskData[i]);
                    _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Content, taskDataList.Count - 1));
                }
            }

            UpdateScrollView(listVec, sortList, taskDataList);
        }

        private void UpdateList(IReadOnlyList<TaskData> list) {
            _scrollContentInfo.Clear();
            var listVec = new List<Vector2>();
            var sortList = new List<int>();

            for (int i = 0; i < list.Count; ++i) {
                listVec.Add(new Vector2(_contextUISize.x, _contextUISize.y));
                sortList.Add(1);
                _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Content, i));
            }
            UpdateScrollView(listVec, sortList, list);
        }

        private void UpdateScrollView(List<Vector2> listVec, List<int> sortList, IReadOnlyList<TaskData> list) {
            _curList = list;
            if(_curIndex == TagIndex.DmgRewards) {
                _uIScrollVariety_Dmg.SetElementAmount(listVec, sortList);
                _uIScrollVariety_Dmg.gameObject.SetActive(true);
                _uIScrollVariety.gameObject.SetActive(false);
            }
            else {
                _uIScrollVariety.SetElementAmount(listVec, sortList);
                _uIScrollVariety_Dmg.gameObject.SetActive(false);
                _uIScrollVariety.gameObject.SetActive(true);
            }
            OnItemCreateComplete();
        }

        private void OnTagClick(int tagIndex, bool isSelect) {
            if(isSelect) {
                _dmgIndex = tagIndex;
                OnSelectTag(_curIndex);
            }
        }

        private void OnTagVisiable(UIScrollElement element) {
            int index = element.m_index;
            var item = (element as UIGuildBossRewardDmgTag);
            if(_viewData.DmgRewardTagTitles != null && _viewData.DmgRewardTagTitles.TryGetValue(index + 1, out var title)) {
                item?.SetData(_toggleGroup, title, OnTagClick);
            }
        }

        private void OnTagCreateComplete() {
            var item = _tagScrollRect.GetElemenet(0);
            (item as UIGuildBossRewardDmgTag)?.OpenToggle();
        }

        private void OnItemCreateComplete() {
            UIScrollVarietyRect scroll = _uIScrollVariety;
            if(_curIndex == TagIndex.DmgRewards) {
                scroll = _uIScrollVariety_Dmg;
            }
            int index = 0;
            for (int i = 0; i < scroll.GetElementAmount(); i++) {
                var item = scroll.GetElemenet(i) as UIGuildBossRewardItem;
                if (item != null && item.GetTaskStatus() == ETaskStatus.Done) {
                    index = item.m_index;
                    break;
                }
            }
            scroll.ScrollToItem(index);
        }

        private void OnItemScrollVisiable(UIScrollElement item) {
            int itemIndex = item.m_index;
            if (_scrollContentInfo.TryGetValue(itemIndex, out (ScrollItemType, int) content)) {
                if (content.Item1 == ScrollItemType.Title) {
                    (item as UIGuildBossRewardTitle)?.SetData(_titleList[content.Item2]);
                }
                else {
                    (item as UIGuildBossRewardItem)?.SetData(_curList[content.Item2], OnRewardItemClick);
                }
            }
        }

        private void OnRewardItemClick(TaskData taskData) {
            (_clickEvent as IViewEvent)?.OnRewardItemClick(taskData);
        }
    }
}
