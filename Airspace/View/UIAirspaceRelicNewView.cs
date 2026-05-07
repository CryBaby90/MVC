using DG.Tweening;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicNewView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickRelicInfoBtn(RelicPosModel relicModel);
            void ClickStartRelicInfoBtn(RectTransform rect);
            void ClickSupplyRelicInfoBtn(RectTransform rect);
            void ClickStartBtn(Dictionary<int, ElementDragonModel> dragonDic, Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>> relicDic);
            void OpenEditUI(EAirspaceRelicType relicType, int curChapterIndex);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _startBtn;
        [SerializeField] SpineUIDragonAndRole _dragonAndRole;
        [SerializeField] UIButton _startRelicInfoBtn;
        [SerializeField] UIButton _supplyRelicInfoBtn;
        [SerializeField] RectTransform _startRelicInfoRect;
        [SerializeField] RectTransform _supplyRelicInfoRect;

        [Header("龙列表")]
        [SerializeField, VarArray(3)] List<UIAirspaceRelicDragonInfo> _dragonInfoGroups;
        [SerializeField, VarArray(3)] List<UIAirspaceDragonSmallItem> _dragonItems;
        [SerializeField, VarArray(3)] List<UIRedPointItem> _emptyRedPoints;

        [Header("祝福")]
        [SerializeField] UIScrollRect _startRelicScrollRect;
        [SerializeField] UIScrollRect _supplyRelicScrollRect;
        [SerializeField] UIButton _startRelicBtn;
        [SerializeField] UIButton _supplyRelicBtn;

        Dictionary<int, ElementDragonModel> _dragonDic;
        Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>> _relicDic;
        List<RelicPosModel> _curStartRelicList;
        List<RelicPosModel> _curSupplyRelicList;

        AirSpaceOneSeasonModel _curSeasonModel;
        AirSpaceOneLayerModel _curLayerModel;

        int _curChapterIndex = 0;
        public int CurChapterIndex {
            get { return _curChapterIndex; }
            set {
                if (_curChapterIndex != value) {
                    _curChapterIndex = value;

                    UpdateDragonShowPanel(_curChapterIndex);
                    UpdateRelicShowPanel(_curChapterIndex);
                    SetDragonItemPos(_curChapterIndex);
                }
            }
        }

        List<Vector2> _dragonItemsStartPos = new List<Vector2>();
        float _dragonItemAniTime = 0.2f;
        string _curLayerRedPointString = "AirspaceCheckNewLayer_{0}-{1}";

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if (param is UIParam<AirSpaceOneSeasonModel, AirSpaceOneLayerModel, Dictionary<int, ElementDragonModel>, Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>>> uiParam) {
                _curSeasonModel = uiParam.Value1;
                _curLayerModel = uiParam.Value2;
                _dragonDic = uiParam.Value3;
                _relicDic = uiParam.Value4;

                CurChapterIndex = 1;

                InitTeamInfo();
                CheckEmptyRedPoint();
                CheckNewLayerRedPoint();

                for (int i = 0; i < _emptyRedPoints.Count; ++i) {
                    _emptyRedPoints[i].SetData(ERedPointId.AirspaceEmptyRelic, -1, i + 1);
                    _emptyRedPoints[i].SetData(ERedPointId.AirspaceNewSquad, i + 1, _curSeasonModel.SeasonID);
                }
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _startBtn?.Dispose();
            _startRelicInfoBtn?.Dispose();
            _supplyRelicInfoBtn?.Dispose();
            _startRelicBtn?.Dispose();
            _supplyRelicBtn?.Dispose();
        }

        private void Init() {
            _dragonAndRole.Init(this, _controller.WindowCanvas, SpineUIDragonPlayMode.ProbabilityOfSwitching, true);

            _startRelicScrollRect.Initialize(_controller);
            _startRelicScrollRect.onItemVisiable = OnStartRelicItemVisiable;

            _supplyRelicScrollRect.Initialize(_controller);
            _supplyRelicScrollRect.onItemVisiable = OnSupplyRelicItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _startBtn?.Setup(ClickStartBtn);
            _startRelicInfoBtn?.Setup(ClickStartRelicInfoBtn);
            _supplyRelicInfoBtn?.Setup(ClickSupplyRelicInfoBtn);
            _startRelicBtn?.Setup(ClickStartRelic);
            _supplyRelicBtn?.Setup(ClickSupplyRelic);

            for (int i = 0; i < _dragonItems.Count; ++i) {
                _dragonItemsStartPos.Add(_dragonItems[i].gameObject.transform.position);
            }

            _dragonItems[1].gameObject.transform.position = new Vector3(_dragonInfoGroups[0].gameObject.transform.position.x + 0.1f, _dragonItems[1].gameObject.transform.position.y, _dragonItems[1].gameObject.transform.position.z);
            _dragonItems[2].gameObject.transform.position = new Vector3(_dragonInfoGroups[1].gameObject.transform.position.x + 0.1f, _dragonItems[2].gameObject.transform.position.y, _dragonItems[2].gameObject.transform.position.z);
        }

        public void CheckEmptyRedPoint() {
            foreach (var item in _relicDic) {
                var chapterIndex = item.Key;
                int mainPoint = 0;
                foreach (var kv in item.Value) {
                    var posType = kv.Key;
                    if (posType == EAirspaceRelicType.AirspaceRelicTypeStarting) continue; //初始卡牌不判空了
                    var list = kv.Value;
                    for (int i = 0; i < list.Count; ++i) {
                        var posModel = list[i];
                        if (posModel.RealRelicID == 0) {
                            mainPoint = 1;
                            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyRelic, 1, posModel.ID, chapterIndex);
                        }
                        else {
                            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyRelic, 0, posModel.ID, chapterIndex);
                        }
                    }
                }
                RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptyRelic, mainPoint, -1, chapterIndex);
            }
        }

        /// <summary>
        /// 检测第一次进入本层红点
        /// </summary>
        private void CheckNewLayerRedPoint() {
            var key = ExtensionLocalizationString.Format(_curLayerRedPointString, _curSeasonModel.SeasonID, _curLayerModel.Layer);
            var value = (int)PlayerDataManager.Instance.GetSaveData(key, 0);
            RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEntryNewLayer, value == 1 ? 0 : 1);
        }

        private void SetDragonItemPos(int chapterIndex) {
            //_dragonItemsStartPos 使用自己的index
            //_dragonInfoGroups 是用的上一个的index
            try {
                for (int i = 0; i < _dragonInfoGroups.Count; ++i) {
                    _dragonInfoGroups[i].Show(false);
                }

                if (chapterIndex == 1) {
                    _dragonItems[1].gameObject.transform.DOMoveX(_dragonInfoGroups[0].gameObject.transform.position.x + 0.1f, _dragonItemAniTime);
                    _dragonItems[2].gameObject.transform.DOMoveX(_dragonInfoGroups[1].gameObject.transform.position.x + 0.1f, _dragonItemAniTime).OnComplete(() => {
                        _dragonInfoGroups[0].Show(true);
                    });
                }
                else if (chapterIndex == 2) {
                    _dragonItems[1].gameObject.transform.DOMoveX(_dragonItemsStartPos[1].x, _dragonItemAniTime);
                    _dragonItems[2].gameObject.transform.DOMoveX(_dragonInfoGroups[1].gameObject.transform.position.x + 0.1f, _dragonItemAniTime).OnComplete(() => {
                        _dragonInfoGroups[1].Show(true);
                    }); ;
                }
                else if (chapterIndex == 3) {
                    _dragonItems[1].gameObject.transform.DOMoveX(_dragonItemsStartPos[1].x, _dragonItemAniTime);
                    _dragonItems[2].gameObject.transform.DOMoveX(_dragonItemsStartPos[2].x, _dragonItemAniTime).OnComplete(() => {
                        _dragonInfoGroups[2].Show(true);
                    });
                }
            }
            catch (Exception ex) {
                DBug.LogError("【UIAirspaceRelic】 SetDragonItemPos ：" + ex.Message);
            }
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickStartBtn() {
            (_clickEvent as IViewEvent)?.ClickStartBtn(_dragonDic, _relicDic);
        }

        private void ClickStartRelicInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickStartRelicInfoBtn(_startRelicInfoRect);
        }

        private void ClickSupplyRelicInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickSupplyRelicInfoBtn(_supplyRelicInfoRect);
        }

        private void ClickStartRelic() {
            (_clickEvent as IViewEvent)?.OpenEditUI(EAirspaceRelicType.AirspaceRelicTypeStarting, CurChapterIndex);
            CheckNewLayerRedPoint();
        }

        private void ClickSupplyRelic() {
            (_clickEvent as IViewEvent)?.OpenEditUI(EAirspaceRelicType.AirspaceRelicTypeSubstitute, CurChapterIndex);
            CheckNewLayerRedPoint();
        }

        private void InitTeamInfo() {
            for (int i = 0; i < _dragonInfoGroups.Count; ++i) {
                _dragonInfoGroups[i].Show(false);
                _dragonItems[i].Show(false);
            }
            for (int i = 0; i < _curLayerModel.LayerConfig.LevelNum; ++i) {
                if (i < _dragonInfoGroups.Count) {
                    if (i == 0)
                        _dragonInfoGroups[i].Show(true);
                    int dragonIndex = i + 1; //编队从1开始
                    if (_dragonDic.TryGetValue(dragonIndex, out ElementDragonModel dragonModel)) {
                        _dragonInfoGroups[i].SetData(LocalizationManager.GetTranslation(dragonModel.Name));
                    }
                }

                if (i < _dragonItems.Count) {
                    int dragonIndex = i + 1; //编队从1开始
                    _dragonItems[i].Show(true);
                    if (_dragonDic.TryGetValue(dragonIndex, out ElementDragonModel dragonModel)) {
                        _dragonItems[i].SetData(dragonModel);
                        _dragonItems[i].SetClickAction((UIScrollElement item, ElementDragonModel model) => {
                            CurChapterIndex = dragonIndex;
                        });
                    }
                }
            }
        }

        private void OnStartRelicItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var posModel = _curStartRelicList[index];
            var relicItem = (item as UIAirspaceRelicItem);
            relicItem.SetData(posModel, OnRelicTargetItemClick);
            relicItem.SetRedpoint(posModel.ID, _curChapterIndex);
            relicItem.SetPointUpAction(OnClickRelicItem);
        }

        public void OnRelicTargetItemClick(UIScrollElement item, RelicPosModel relicModel) {
            if (_dragonDic.TryGetValue(_curChapterIndex, out ElementDragonModel dragonModel)) {
                (_clickEvent as IViewEvent)?.ClickRelicInfoBtn(relicModel);
            }
        }

        private void OnSupplyRelicItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var relicItem = (item as UIAirspaceRelicItem);
            var posModel = _curSupplyRelicList[index];
            relicItem.SetData(posModel, OnRelicTargetItemClick);
            relicItem.SetRedpoint(posModel.ID, _curChapterIndex);
            relicItem.SetPointUpAction(OnClickRelicItem);
        }

        private void OnClickRelicItem(RelicPosModel model) {
            (_clickEvent as IViewEvent)?.OpenEditUI(model.PosType, CurChapterIndex);
            CheckNewLayerRedPoint();
        }

        private void UpdateDragonShowPanel(int chapterIndex) {
            if (_dragonDic.TryGetValue(chapterIndex, out ElementDragonModel dragonModel)) {
                _dragonAndRole.SetDragonSpineAsset(dragonModel);
            }
        }

        public void UpdateRelicShowData(Dictionary<int, Dictionary<EAirspaceRelicType, List<RelicPosModel>>> relicDic) {
            _relicDic = relicDic;
            UpdateRelicShowPanel(CurChapterIndex, false);
        }

        private void UpdateRelicShowPanel(int chapterIndex, bool reset = true) {
            if (_relicDic.TryGetValue(chapterIndex, out Dictionary<EAirspaceRelicType, List<RelicPosModel>> dic)) {
                if (dic.TryGetValue(EAirspaceRelicType.AirspaceRelicTypeStarting, out _curStartRelicList)) {
                    _startRelicScrollRect.SetElementAmount(0);
                    _startRelicScrollRect.SetElementAmount(_curStartRelicList.Count);
                }
                if (dic.TryGetValue(EAirspaceRelicType.AirspaceRelicTypeSubstitute, out _curSupplyRelicList)) {
                    _supplyRelicScrollRect.SetElementAmount(0);
                    _supplyRelicScrollRect.SetElementAmount(_curSupplyRelicList.Count);
                }
            }
        }

        public void UpdateUIDragonSort() {
            if (_dragonAndRole != null)
                _dragonAndRole.UpdateCanvasSort();
        }
    }
}

