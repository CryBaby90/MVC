using Assets.ILRunTime_Project.Widgets;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicEditView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickEditRelicInfoBtn(EditRelicModel relicModel);
            void ClickRelicInfoBtn(RelicPosModel relicModel);
            void ClickSaveRelicBtn(Dictionary<int, ElementDragonModel> dragonDic, Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>> relicDic);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;
        [SerializeField] UIButton _deleteBtn;
        [SerializeField] CanvasGroup _startTitleGroup;
        [SerializeField] CanvasGroup _supplyTitleGroup;
        [SerializeField] CanvasGroup _emptyTipsGroup;
        [SerializeField] UIScrollRect _relicTagScrollRect;
        [SerializeField] Text _selectCount;
        [SerializeField] UIScrollRect _selectRelicScrollRect;

        [Header("编辑列表")]
        [SerializeField] UIBindScript _uIScrollRelicEdit;
        [SerializeField] [VarArray(2)] private List<string> _itemPrefabPaths;
        [SerializeField] private Vector2 _tileUISize;
        [SerializeField] private Vector2 _relicUISize;

        UIScrollVarietyRect _uIScrollRelicEditVariety = new UIScrollVarietyRect();
        enum ScrollItemType {
            Title,
            Content,
        }
        Dictionary<int, (ScrollItemType, int)> _scrollContentInfo = new Dictionary<int, (ScrollItemType, int)>(); //key : Scroll index  item1: 1：标题 2：祝福   item2: 各自列表的实际index 
        List<(string, string)> _editRelicTitleList = new List<(string, string)>();
        List<EditRelicModel> _editRelicList = new List<EditRelicModel>();

        int _curDragonId;
        ElementDragonModel _curDragonModel;
        Dictionary<int, ElementDragonModel> _dragonDic;
        Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>> _relicDic;
        Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>> _relicOriginalDic;
        Dictionary<(int, RelicType), int> _editRelicOrderDic = new Dictionary<(int, RelicType), int>(); //编辑列表的排序
        List<AirspaceRelicTagModel> _relicTags = new List<AirspaceRelicTagModel>(); //标签
        Dictionary<string, int> _comboDic = new Dictionary<string, int>(); //羁绊
        AirspaceRelicTagModel _curTagModel;
        List<int> _seasonRelicList; //赛季可选祝福
        EAirspaceRelicType _relicType;
        int _curChapterIndex = 1;
        ushort _maxRelicCount = AirspaceDataManager.MAXSELECTRELICCOUNT;
        short _curRelicCount = 0;
        short CurRelicCount {
            get {
                return _curRelicCount;
            }
            set {
                _curRelicCount = value;
                UpdateSelectRelic();
                UpdateSelectCountText();
                CheckCombo();
            }
        }

        const int ROWCOUNT = 5; //一行5个

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<Dictionary<int, ElementDragonModel>, Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>>,
                List<int>, EAirspaceRelicType, int, List<RelicPool_RelicTag>> uiParam) {
                _dragonDic = uiParam.Value1;
                _relicDic = uiParam.Value2;
                _seasonRelicList = uiParam.Value3;
                _relicType = uiParam.Value4;
                _curChapterIndex = uiParam.Value5;
                if (_dragonDic.TryGetValue(_curChapterIndex, out _curDragonModel)) {
                    _curDragonId = _curDragonModel.Id;
                }
                InitRelicTags(uiParam.Value6);
                if (_relicType == EAirspaceRelicType.AirspaceRelicTypeStarting) {
                    _startTitleGroup.alpha = 1;
                }
                else if (_relicType == EAirspaceRelicType.AirspaceRelicTypeSubstitute) {
                    _supplyTitleGroup.alpha = 1;
                }

                ushort unlockCount = 0;
                short curRelicCount = 0;
                if (_relicDic.TryGetValue(_curChapterIndex, out var dic)) {
                    if (dic.TryGetValue(_relicType, out var list)) {
                        for (int i = 0; i < list.Count; ++i) {
                            if (list[i].Unlock) {
                                ++unlockCount;
                            }
                            if (list[i].AirspaceRelicID != 0) {
                                ++curRelicCount;
                            }
                        }
                    }
                }

                if (unlockCount > 0 && unlockCount < _maxRelicCount) {
                    _maxRelicCount = unlockCount;
                }
                CurRelicCount = curRelicCount;
                UpdateEditPanel(_curChapterIndex);

                _relicOriginalDic = new Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>>();
                foreach (var item in _relicDic) {
                    var tempIndex = item.Key;
                    var tempDic = item.Value;
                    var targetDic = new Dictionary<EAirspaceRelicType, List<RelicPosModel>>();
                    foreach (var kv in tempDic) {
                        var tempPosType = kv.Key;
                        var templist = kv.Value;
                        var targetList = new List<RelicPosModel>();
                        for (int i = 0; i < templist.Count; ++i) {
                            var posModel = templist[i];
                            targetList.Add(posModel);
                        }
                        targetDic.Add(tempPosType, targetList);
                    }
                    _relicOriginalDic.Add(tempIndex, targetDic);
                }
            }
        }

        private void UpdateSelectRelic() {
            var equipRelicList = _relicDic[_curChapterIndex][_relicType];
            _selectRelicScrollRect.SetElementAmount(equipRelicList.Count);
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();
            _deleteBtn?.Dispose();
        }

        private void Init() {
            _selectRelicScrollRect.Initialize(_controller);
            _selectRelicScrollRect.onItemVisiable = OnSelectRelicItemVisiable;

            _relicTagScrollRect.Initialize(_controller);
            _relicTagScrollRect.onItemVisiable = OnRelicTagVisiable;

            _uIScrollRelicEditVariety.SetBindScript(_uIScrollRelicEdit);
            _uIScrollRelicEditVariety.onItemVisiable = OnRelicEditItemScrollVisiable;
            _uIScrollRelicEditVariety.InitialLizeWithExternalElement(_itemPrefabPaths, _controller);

            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);
            _deleteBtn?.Setup(ClickDeleteBtn);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            (_clickEvent as IViewEvent)?.ClickSaveRelicBtn(_dragonDic, _relicDic);
        }

        private void ClickDeleteBtn() {
            var equipRelicList = _relicDic[_curChapterIndex][_relicType];
            for (int i = 0; i < equipRelicList.Count; ++i) {
                var model = equipRelicList[i];
                model.ClearRelicData();
                equipRelicList[i] = model;
            }
            foreach (var item in _relicOriginalDic) { //取消选择时候，检查一下是不是这张卡之前属于别的编队
                var chapterIndex = item.Key;
                foreach (var kv in item.Value) {
                    var posType = kv.Key;
                    var list = kv.Value;
                    if (chapterIndex != _curChapterIndex || posType != _relicType) {
                        for (int j = 0; j < list.Count; ++j) {
                            var posModel = list[j];
                            var equipRelicList_2 = _relicDic[chapterIndex][posType];
                            equipRelicList_2[j] = posModel;
                        }
                    }

                }
            }
            CurRelicCount = 0;
            UpdateEditPanel(_curChapterIndex);
        }

        private void OnRelicTagClick(AirspaceRelicTagModel tagModel) {
            SetCurTagModel(tagModel);
        }

        private void SetCurTagModel(AirspaceRelicTagModel tagModel) {
            _curTagModel = tagModel;
            for (int i = 0; i < _relicTagScrollRect.GetElementAmount(); ++i) {
                var item = _relicTagScrollRect.GetElemenet(i) as UIAirspaceRelicTag;
                item?.Select(_curTagModel);
            }
            UpdateEditPanel(_curChapterIndex);
        }

        private void OnSelectRelicItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var equipRelicList = _relicDic[_curChapterIndex][_relicType];
            var posModel = equipRelicList[index];
            var relicItem = (item as UIAirspaceRelicItem);
            relicItem.SetData(posModel, OnSelectRelicItemClick);
            relicItem.SetPointUpAction(OnClickSelectRelicItem);
        }

        public void OnSelectRelicItemClick(UIScrollElement item, RelicPosModel relicModel) {
            if (_dragonDic.TryGetValue(_curChapterIndex, out ElementDragonModel dragonModel)) {
                (_clickEvent as IViewEvent)?.ClickRelicInfoBtn(relicModel);
            }
        }

        private void OnClickSelectRelicItem(RelicPosModel model) {
            if (model.AirspaceRelicID != 0) {
                UnSelectRelic(model.AirspaceRelicID, model.PosType);
                UpdateEditPanel(_curChapterIndex);
            }
        }

        private void OnRelicTagVisiable(UIScrollElement item) {
            int itemIndex = item.m_index;
            var tagModel = _relicTags[itemIndex];
            (item as UIAirspaceRelicTag)?.SetData(tagModel, OnRelicTagClick);
            (item as UIAirspaceRelicTag)?.Select(_curTagModel);
            (item as UIAirspaceRelicTag)?.ShowRecommend(tagModel.TagName == _curDragonModel.ElementType.ToString() || tagModel.TagName == _curDragonModel.RelicSect.ToString());
        }

        private void OnRelicEditItemScrollVisiable(UIScrollElement item) {
            int itemIndex = item.m_index;
            if (_scrollContentInfo.TryGetValue(itemIndex, out (ScrollItemType, int) content)) {
                if (content.Item1 == ScrollItemType.Title) {
                    (item as UIAirspaceRelicEditTitle)?.SetData(_editRelicTitleList[content.Item2].Item1, _editRelicTitleList[content.Item2].Item2);
                }
                else {
                    (item as UIAirspaceRelicEditItem)?.SetData(_editRelicList[content.Item2], _curDragonId, _relicType);
                    (item as UIAirspaceRelicEditItem)?.SetSelectAction(OnRelicEditItemSelect);
                    (item as UIAirspaceRelicEditItem)?.SetRelicInfoAction(ShowRelicInfo);
                }
            }
        }

        private void UnSelectRelic(int relicId, EAirspaceRelicType relicType) {
            var equipRelicList = _relicDic[_curChapterIndex][_relicType];
            for (int i = 0; i < equipRelicList.Count; ++i) {
                var model = equipRelicList[i];
                if (model.AirspaceRelicID == relicId) {
                    model.ClearRelicData();
                    foreach (var item in _relicOriginalDic) {
                        var chapterIndex = item.Key;
                        foreach (var kv in item.Value) {
                            var posType = kv.Key;
                            var list = kv.Value;
                            for (int j = 0; j < list.Count; ++j) {
                                var posModel = list[j];
                                if ((posModel.AirspaceRelicID == relicId)
                                    && (chapterIndex != _curChapterIndex || posType != relicType)) { //取消选择时候，检查一下是不是这张卡之前属于别的编队
                                    var equipRelicList_2 = _relicDic[chapterIndex][posType];
                                    equipRelicList_2[j] = posModel;
                                    goto BreakCheckOriginalDic;
                                }
                            }
                        }
                    }
                BreakCheckOriginalDic:
                    {
                        equipRelicList[i] = model;
                        break;
                    }
                }
            }
            --CurRelicCount;
        }

        private void OnRelicEditItemSelect(EditRelicModel relicModel) {
            try {
                if (relicModel.AirspaceRelicID == 0) return;
                if (relicModel.DragonID == _curDragonId && relicModel.PosType == _relicType) { //取消选择
                    UnSelectRelic(relicModel.AirspaceRelicID, relicModel.PosType);
                }
                else { //选择
                    if (_curRelicCount >= _maxRelicCount) {
                        LogPanel.Log_Bg(LocalizationManager.GetTranslation("FullRelic"));
                        return;
                    }
                    if (relicModel.DragonID != 0) {
                        var dragonModel = ElementDragonDataManager.GetInstance().GetDragon(relicModel.DragonID);
                        var dragonName = LocalizationManager.GetTranslation(dragonModel?.Name);
                        var content = ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("SureReplaceRelic"), dragonName);
                        UIManager.Instance.OpenUI<UITextPopupController>(new UIParam<string, Action<bool>, bool>
                            (content, (bool result) => {
                                if (result) {
                                    SelectOneRelic(relicModel);
                                    UpdateEditPanel(_curChapterIndex);
                                }
                            }, true));
                        return;
                    }
                    SelectOneRelic(relicModel);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【UIAirspaceRelicEdit】OnRelicEditItemSelect : " + ex.Message + " " + ex.StackTrace);
            }

            UpdateEditPanel(_curChapterIndex);
        }

        private void InitRelicTags(List<RelicPool_RelicTag> configs) {
            AirspaceRelicTagModel allTag = new AirspaceRelicTagModel("", string.Empty, 0, EAirspaceRelicTagType.All);
            _relicTags.Add(allTag);
            SetCurTagModel(allTag);
            foreach (var item in configs) {
                if (item.IfShow == 1 ? true : false) {
                    AirspaceRelicTagModel tag = new AirspaceRelicTagModel(item.TagName, item.Icon, item.ComboCount);
                    _relicTags.Add(tag);
                }
            }
        }

        private void CheckCombo() {
            if (_relicType == EAirspaceRelicType.AirspaceRelicTypeStarting) {
                ClearComboDic();
                foreach (var item in _relicDic) {
                    var chapterIndex = item.Key;
                    if (chapterIndex != _curChapterIndex) continue;

                    foreach (var kv in item.Value) {
                        var posType = kv.Key;
                        if (posType != _relicType) continue;
                        var list = kv.Value;
                        for (int i = 0; i < list.Count; ++i) {
                            var posModel = list[i];
                            if (posModel.RealRelicID == 0) continue;
                            var config = posModel.RelicConfig;
                            if (config != null) {
                                foreach (var tag in config.SelfTag) {
                                    if (string.IsNullOrEmpty(tag)) continue;
                                    if (_comboDic.ContainsKey(tag)) {
                                        ++_comboDic[tag];
                                    }
                                    else {
                                        _comboDic.Add(tag, 1);
                                    }
                                }
                            }
                        }
                    }
                }

                foreach (var item in _relicTags) {
                    if (_comboDic.TryGetValue(item.TagName, out var count)) {
                        item.SetComboCount(count);
                    }
                    else {
                        item.SetComboCount(0);
                    }
                }
                _relicTags.Sort(SortRelicTagList);
            }

            _relicTagScrollRect.SetElementAmount(_relicTags.Count);
        }

        private int SortRelicTagList(AirspaceRelicTagModel a, AirspaceRelicTagModel b) {
            try {
                var typeA = (int)a.TagType;
                var typeB = (int)b.TagType;
                if (typeA == typeB) {
                    var countA = a.ComboCount;
                    var countB = b.ComboCount;
                    if (countA == countB) {
                        return 0;
                    }
                    return countA < countB ? 1 : -1;
                }

                return typeA < typeB ? -1 : 1;
            }
            catch (Exception ex) {
                DBug.LogError("【UIAirspaceRelicEdit】SortRelicTagList : " + ex.Message + " " + ex.StackTrace);
                return 0;
            }
        }

        private void ClearComboDic() {
            foreach (var key in _comboDic.Keys.ToList()) {
                _comboDic[key] = 0;
            }
        }

        private void SelectOneRelic(EditRelicModel relicModel) {
            foreach (var item in _relicDic) {
                var chapterIndex = item.Key;
                foreach (var kv in item.Value) {
                    var posType = kv.Key;
                    var list = kv.Value;
                    for (int i = 0; i < list.Count; ++i) {
                        var posModel = list[i];
                        if (posModel.CheckDuplicateRelic(relicModel.AirspaceRelicID)) {
                            list[i] = posModel;
                        }
                    }
                }
            }

            var equipRelicList = _relicDic[_curChapterIndex][_relicType];
            for (int i = 0; i < equipRelicList.Count; ++i) {
                var model = equipRelicList[i];
                if (model.AirspaceRelicID == 0) {
                    model.SetRelic(relicModel.RelicData);
                    equipRelicList[i] = model;
                    break;
                }
            }
            ++CurRelicCount;
        }

        private void ShowRelicInfo(EditRelicModel relicModel) {
            (_clickEvent as IViewEvent)?.ClickEditRelicInfoBtn(relicModel);
        }

        private void UpdateSelectCountText() {
            _selectCount.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("AbleToChoose"), CurRelicCount, _maxRelicCount));
            if (_relicType == EAirspaceRelicType.AirspaceRelicTypeSubstitute && CurRelicCount < _maxRelicCount) {
                _confirmBtn.DisableButton(LocalizationManager.GetTranslation("NotEnoughRelic"));
            }
            else {
                _confirmBtn.EnableButton();
            }
        }

        bool _inited = false;
        private void UpdateEditPanel(int chapterIndex) {
            _scrollContentInfo.Clear();
            _editRelicTitleList.Clear();
            _editRelicList.Clear();

            if (_dragonDic.TryGetValue(chapterIndex, out ElementDragonModel dragonModel)) {
                List<EditRelicModel> tempRelicList = new List<EditRelicModel>();
                var listVec = new List<Vector2>();
                var sortList = new List<int>();

                CreateDragonRelic(dragonModel, tempRelicList, listVec, sortList);
                if(_relicType == EAirspaceRelicType.AirspaceRelicTypeStarting) {
                    CreateDragonLinkRelic(dragonModel, tempRelicList, listVec, sortList);
                }
                CreateSeasonRelic(tempRelicList, listVec, sortList);

                if (!_inited) {
                    _editRelicList.Sort(SortEditRelicList);
                    _editRelicOrderDic.Clear();
                    for (int i = 0; i < _editRelicList.Count; ++i) {
                        var relic = _editRelicList[i];
                        if (!_editRelicOrderDic.ContainsKey((relic.AirspaceRelicID, relic.RelicType))) {
                            _editRelicOrderDic.Add((relic.AirspaceRelicID, relic.RelicType), i);
                        }
                        else {
                            _editRelicOrderDic[(relic.AirspaceRelicID, relic.RelicType)] = i;
                        } 
                    }
                    _inited = true;
                }
                else {
                    _editRelicList.Sort(SortEditRlicListByOrder);
                }
                if (_editRelicList.Count > 0) {
                    _emptyTipsGroup.alpha = 0;
                    _uIScrollRelicEditVariety.SetElementAmount(listVec, sortList);
                }
                else {
                    _emptyTipsGroup.alpha = 1;
                    _uIScrollRelicEditVariety.SetElementAmount(0);
                }
            }
        }

        private void CreateDragonRelic(ElementDragonModel dragonModel, List<EditRelicModel> tempRelicList, List<Vector2> listVec, List<int> sortList) {
            tempRelicList.Clear();
            var dragonRelicList = dragonModel.GetAllUnlockRelic();
            for (int i = 0; i < dragonRelicList.Count; ++i) {
                var dragonRelic = dragonRelicList[i];
                var relicID = dragonRelic.CurrRelicId;
                if (_curTagModel != null && _curTagModel.TagType == EAirspaceRelicTagType.Single) {
                    var relicConfig = TableManager.GetInstance().GetTableItem<RelicPool_RelicData>(relicID);
                    if (relicConfig != null) {
                        var tagName = relicConfig.SelfTag.Find(s => _curTagModel.TagName.Contains(s));
                        if (string.IsNullOrEmpty(tagName)) {
                            continue;
                        }
                    }
                }
                EditRelicModel relicModel = CheckIsUsed(relicID, RelicType.KRelicTypeDragonRelic, dragonRelic.dragon, dragonRelic.slotId);
                tempRelicList.Add(relicModel);
            }
            if (tempRelicList.Count > 0) {
                _editRelicTitleList.Add((LocalizationManager.GetTranslation("ExclusiveRelic"), string.Empty));
                listVec.Add(new Vector2(_tileUISize.x, _tileUISize.y));
                sortList.Add(0);
                _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Title, _editRelicTitleList.Count - 1));

                for (int i = 0; i < tempRelicList.Count; i += ROWCOUNT) {
                    var tempList = tempRelicList.GetRange(i, Math.Min(ROWCOUNT, tempRelicList.Count - i));
                    for (int j = 0; j < ROWCOUNT; j++) {
                        if (j < tempRelicList.Count) {
                            _editRelicList.Add(tempRelicList[j]);
                        }
                        else {
                            SquadRelicData squadRelicData = new SquadRelicData() {
                                DragonId = 0,
                                SlotId = 0,
                                SpecRelicId = 0,
                                RelicType = RelicType.KRelicTypeDragonRelic,
                            };
                            EditRelicModel relicModel = new EditRelicModel(0, squadRelicData, EAirspaceRelicType.AirspaceRelicTypeNone, RelicType.KRelicTypeDragonRelic);
                            _editRelicList.Add(relicModel);
                        }
                        listVec.Add(new Vector2(_relicUISize.x, _relicUISize.y));
                        sortList.Add(1);
                        _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Content, _editRelicList.Count - 1));
                    }
                }
            }
            if (!_editRelicOrderDic.ContainsKey((0, RelicType.KRelicTypeDragonRelic))) {
                _editRelicOrderDic.Add((0, RelicType.KRelicTypeDragonRelic), _editRelicList.Count);
            }
        }

        private void CreateDragonLinkRelic(ElementDragonModel dragonModel, List<EditRelicModel> tempRelicList, List<Vector2> listVec, List<int> sortList) {
            tempRelicList.Clear();
            var linkRelicList = dragonModel.GetRelicLinkSlots();
            foreach (var linkRelic in linkRelicList) {
                var linkDragonID = linkRelic.LinkDragonId;
                if (linkDragonID == 0) continue;

                var linkSlotID = linkRelic.LinkRelicSlotId;
                var linkDragonModel = ElementDragonDataManager.Instance.GetDragon(linkDragonID);
                if(linkDragonModel != null) {
                    var relic = linkDragonModel.GetRelic(linkSlotID);
                    if(relic != null) {
                        var relicID = relic.CurrRelicId;
                        if (_curTagModel != null && _curTagModel.TagType == EAirspaceRelicTagType.Single) {
                            var relicConfig = TableManager.GetInstance().GetTableItem<RelicPool_RelicData>(relicID);
                            if (relicConfig != null) {
                                var tagName = relicConfig.SelfTag.Find(s => _curTagModel.TagName.Contains(s));
                                if (string.IsNullOrEmpty(tagName)) {
                                    continue;
                                }
                            }
                        }
                        //连携的relicID用负数
                        EditRelicModel relicModel = CheckIsUsed(-relicID, RelicType.KRelicTypeComboRelic, dragonModel.Id, linkRelic.SlotId);
                        tempRelicList.Add(relicModel);
                    }
                    else {
                        DBug.LogError("【UIAirspaceRelicEdit】CreateDragonLinkRelic LinkDragonRelic is NULL RelicSlotId : " + linkDragonID);
                    }
                }
                else {
                    DBug.LogError("【UIAirspaceRelicEdit】CreateDragonLinkRelic LinkDragonModel is NULL linkDragonId : " + linkDragonID);
                }
            }

            if (tempRelicList.Count > 0) {
                _editRelicTitleList.Add((LocalizationManager.GetTranslation("UsableComboRelic"), LocalizationManager.GetTranslation("ComboRelicSpaceRule")));
                listVec.Add(new Vector2(_tileUISize.x, _tileUISize.y));
                sortList.Add(0);
                _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Title, _editRelicTitleList.Count - 1));

                for (int i = 0; i < tempRelicList.Count; i += ROWCOUNT) {
                    var tempList = tempRelicList.GetRange(i, Math.Min(ROWCOUNT, tempRelicList.Count - i));
                    for (int j = 0; j < ROWCOUNT; j++) {
                        if (j < tempRelicList.Count) {
                            _editRelicList.Add(tempRelicList[j]);
                        }
                        else {
                            SquadRelicData squadRelicData = new SquadRelicData() {
                                DragonId = 0,
                                SlotId = 0,
                                SpecRelicId = 0,
                                RelicType = RelicType.KRelicTypeComboRelic,
                            };
                            EditRelicModel relicModel = new EditRelicModel(0, squadRelicData, EAirspaceRelicType.AirspaceRelicTypeNone, RelicType.KRelicTypeComboRelic);
                            _editRelicList.Add(relicModel);
                        }
                        listVec.Add(new Vector2(_relicUISize.x, _relicUISize.y));
                        sortList.Add(1);
                        _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Content, _editRelicList.Count - 1));
                    }
                }
                if (!_editRelicOrderDic.ContainsKey((0, RelicType.KRelicTypeComboRelic))) {
                    _editRelicOrderDic.Add((0, RelicType.KRelicTypeComboRelic), _editRelicList.Count);
                }
            }
        }

        private void CreateSeasonRelic(List<EditRelicModel> tempRelicList, List<Vector2> listVec, List<int> sortList) {
            tempRelicList.Clear();
            for (int i = 0; i < _seasonRelicList.Count; ++i) {
                var airspaceRelicID = _seasonRelicList[i];
                var relicID = airspaceRelicID;
                var airspaceRelic = TableManager.GetInstance().GetTableItem<Airspace_airspaceRelic>(airspaceRelicID);
                if (airspaceRelic != null) {
                    relicID = airspaceRelic.RelicId;
                }

                if (_curTagModel != null && _curTagModel.TagType == EAirspaceRelicTagType.Single) {
                    var relicConfig = TableManager.GetInstance().GetTableItem<RelicPool_RelicData>(relicID);
                    if (relicConfig != null) {
                        var tagName = relicConfig.SelfTag.Find(s => _curTagModel.TagName.Contains(s));
                        if (string.IsNullOrEmpty(tagName)) {
                            continue;
                        }
                    }
                }

                EditRelicModel relicModel = CheckIsUsed(airspaceRelicID, RelicType.KRelicTypeAirspaceRelic);
                tempRelicList.Add(relicModel);
            }

            if (tempRelicList.Count > 0) {
                _editRelicTitleList.Add((LocalizationManager.GetTranslation("SeasonUnlockRelic"), string.Empty));
                listVec.Add(new Vector2(_tileUISize.x, _tileUISize.y));
                sortList.Add(0);
                _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Title, _editRelicTitleList.Count - 1));

                for (int i = 0; i < tempRelicList.Count; ++i) {
                    _editRelicList.Add(tempRelicList[i]);

                    listVec.Add(new Vector2(_relicUISize.x, _relicUISize.y));
                    sortList.Add(1);
                    _scrollContentInfo.Add(sortList.Count - 1, (ScrollItemType.Content, _editRelicList.Count - 1));
                }
            }
        }

        private int SortEditRlicListByOrder(EditRelicModel a, EditRelicModel b) {
            try {
                var order_A = _editRelicOrderDic[(a.AirspaceRelicID, a.RelicType)];
                var order_B = _editRelicOrderDic[(b.AirspaceRelicID, b.RelicType)];
                if (order_A == order_B)
                    return 0;
                return order_A < order_B ? -1 : 1;
            }
            catch (Exception ex) {
                DBug.LogError("【UIAirspaceRelicEdit】SortEditRlicListByOrder : " + ex.Message + " " + ex.StackTrace);
                return 0;
            }
        }

        private int SortEditRelicList(EditRelicModel a, EditRelicModel b) {
            try {
                //是不是同一类型
                var type_A = (int)a.RelicType;
                var type_B = (int)b.RelicType;
                if (type_A == type_B) {
                    //假数据排在后面
                    var emptyRelic_A = Math.Abs(a.AirspaceRelicID) == 0 ? 1 : 0;
                    var emptyRelic_B = Math.Abs(b.AirspaceRelicID) == 0 ? 1 : 0;
                    if (emptyRelic_A == emptyRelic_B) {
                        //是否被选中
                        var unSelect_A = a.DragonID == 0 ? 0 : 1;
                        var unSelect_B = b.DragonID == 0 ? 0 : 1;
                        if (unSelect_A == unSelect_B) {
                            if (unSelect_A == 0 && unSelect_B == 0) {
                                return 0;
                            }
                            else {
                                //是否是当前编队的配置
                                var curDragon_A = a.DragonID == _curDragonId ? 0 : 1;
                                var curDragon_B = b.DragonID == _curDragonId ? 0 : 1;
                                if (curDragon_A == curDragon_B) {
                                    if (curDragon_A == 0 && curDragon_B == 0) {
                                        // 当前的类型排前面
                                        var curType_A = a.PosType == _relicType ? 0 : 1;
                                        var curType_B = b.PosType == _relicType ? 0 : 1;
                                        if (curType_A == curType_B) {
                                            return 0;
                                        }
                                        return curType_A < curType_B ? -1 : 1;
                                    }
                                    return 0;
                                }
                                return curDragon_A < curDragon_B ? -1 : 1;
                            }
                        }
                        return unSelect_A < unSelect_B ? -1 : 1;
                    }
                    return emptyRelic_A < emptyRelic_B ? -1 : 1;
                }
                return type_A < type_B ? -1 : 1;
            }
            catch (Exception ex) {
                DBug.LogError("【UIAirspaceRelicEdit】SortEditRelicList : " + ex.Message + " " + ex.StackTrace);
                return 0;
            }
        }

        private EditRelicModel CheckIsUsed(int relicID, RelicType relicType, int dragonId = 0, int slotId = 0) {
            SquadRelicData squadRelicData = new SquadRelicData() {
                DragonId = dragonId,
                SlotId = slotId,
                SpecRelicId = relicID,
                RelicType = relicType,
            };
            EditRelicModel relicModel = new EditRelicModel(0, squadRelicData, EAirspaceRelicType.AirspaceRelicTypeNone, relicType);
            foreach (var item in _relicDic) {
                var chpaterIndex = item.Key;
                foreach (var kv in item.Value) {
                    var posType = kv.Key;
                    var list = kv.Value;
                    for (int i = 0; i < list.Count; ++i) {
                        var posModel = list[i];
                        if (posModel.AirspaceRelicID == relicID) {
                            if (_dragonDic.TryGetValue(chpaterIndex, out ElementDragonModel dragonModel)) {
                                relicModel.SetDragonAndPos(dragonModel.Id, posType);
                            }
                        }
                    }
                }
            }
            return relicModel;
        }
    }
}
