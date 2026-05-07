using Csp;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceGameOverView : UIViewBase {
        public enum ResultType {
            Lose,
            Win,
            Passed,
        }

        public struct AirspaceOneLevelInfo {
            public int Star;
            public int TimeCostSeconds;
            public EAirspaceOneLayerStatus Status;
        }

        public struct AirspaceInfo {
            public int ActivityID;
            public int SeasonId;
            public int Layer;
            public int Level;
            public bool Finish;
            public bool IsLastChapter;
            public int NextChapter;
            
            public Dictionary<int, AirspaceOneLevelInfo> OnLevelDic;
            public List<Item> RewardsList;
            public List<int> RelicsList;
        }

        public interface IViewEvent : IViewEventBase {
            void ClickNextBtn();
            void ClickLeaveBtn();
            void OnRelicItemClick(RelicPreviewModel previewModel);
        }

        [SerializeField] UIButton _nextBtn;
        [SerializeField] UIButton _leaveBtn;
        [SerializeField] Button _closeRewardBtn;
        [SerializeField] Text _totelTime;
        [SerializeField] CanvasGroup _closeRewardGroup;
        [SerializeField] CanvasGroup _winTitleGroup;
        [SerializeField] CanvasGroup _loseTitleGroup;
        [SerializeField] Text _nextBtnText;
        [SerializeField] Animator _ani;
        [SerializeField] Animator _rewardAni;
        [SerializeField] GameObject _effect1;
        [SerializeField] GameObject _effect2;

        [Header("关卡")]
        [SerializeField] GameObject _lineCouple;
        [SerializeField] GameObject _lineOne;
        [SerializeField] GameObject _lineTwo;
        [SerializeField] Image _fullCouple;
        [SerializeField] Image _fullOne;
        [SerializeField] Image _fullTwo;
        [SerializeField] GameObject _arrowCouple;
        [SerializeField] GameObject _arrowOne;
        [SerializeField] GameObject _arrowTwo;

        [SerializeField] UIAirspaceGOItem _goItem1;
        [SerializeField] UIAirspaceGOItem _goItem2;
        [SerializeField] UIAirspaceGOItem _goItem3;

        [Header("目标")]
        [SerializeField] GameObject _goalPanel;
        [SerializeField] Text _levelText;
        [SerializeField, VarArray(2)] List<UIAirspaceGoal> _goalItems;

        [Header("奖励")]
        [SerializeField] GameObject _rewardPanel;
        [SerializeField] UIScrollRect _scrollReward;
        [SerializeField] UIScrollRect _scrollRelic;

        List<UIAirspaceGOItem> _goItemList = new List<UIAirspaceGOItem>();
        ResultType _result;
        IReadOnlyList<AirspaceGameOverModel> _models;
        IReadOnlyDictionary<int, List<AirspaceGoal>> _goals;
        IReadOnlyList<IPropModel> _rewardList;
        IReadOnlyList<RelicPreviewModel> _relicList;

        AirspaceInfo _airspaceInfo;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if (param is UIParam<ResultType, AirspaceInfo, IReadOnlyList<AirspaceGameOverModel>, IReadOnlyDictionary<int, List<AirspaceGoal>>, IReadOnlyList<IPropModel>, IReadOnlyList<RelicPreviewModel>> uiParam) {
                _result = uiParam.Value1;
                _airspaceInfo = uiParam.Value2;
                _models = uiParam.Value3;
                _goals = uiParam.Value4;
                _rewardList = uiParam.Value5;
                _relicList = uiParam.Value6;

                UpdatePanel();
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _nextBtn?.Dispose();
            _leaveBtn?.Dispose();
            _closeRewardBtn?.RemoveAllListeners();
        }

        private void Init() {
            //_rewardPanel.SetActive(false);
            _closeRewardGroup.gameObject.SetActive(false);

            _scrollReward.Initialize(_controller);
            _scrollReward.onItemVisiable = OnRwardItemVisiable;

            _scrollRelic.Initialize(_controller);
            _scrollRelic.onItemVisiable = OnRelicItemVisiable;

            _nextBtn?.Setup(ClickNextBtn);
            _leaveBtn?.Setup(ClickLeaveBtn);
            _closeRewardBtn?.AddListener(ClickCloseRewardBtn);

            _goItemList.Add(_goItem1);
            _goItemList.Add(_goItem2);
            _goItemList.Add(_goItem3);

            _goalPanel.gameObject.SetActive(false);

            for (int i = 0; i < _goItemList.Count; ++i) {
                _goItemList[i].gameObject.SetActive(false);
            }
        }

        void OnRwardItemVisiable(UIScrollElement item) {
            var script = item as ComProp;
            if (script != null && _rewardList != null && item.m_index < _rewardList.Count) {
                script.RefreshData(_rewardList[script.m_index]);
            }
        }

        void OnRelicItemVisiable(UIScrollElement item) {
            var script = item as UIAirspaceGORelicItem;
            if (script != null && _relicList != null && item.m_index < _relicList.Count) {
                script.SetData(_relicList[script.m_index], OnRelicItemClick);
            }
        }
        
        private void OnRelicItemClick(RelicPreviewModel previewModel) {
            (_clickEvent as IViewEvent)?.OnRelicItemClick(previewModel);
        }

        private void ClickNextBtn() {
            (_clickEvent as IViewEvent)?.ClickNextBtn();
        }

        private void ClickLeaveBtn() {
            (_clickEvent as IViewEvent)?.ClickLeaveBtn();
        }

        private void ClickCloseRewardBtn() {
            _closeRewardGroup.gameObject.SetActive(false);
            _rewardPanel.SetActive(false);
        }

        private void ShowEffect() {
            _effect1.gameObject.SetActive(true);
            _effect2.gameObject.SetActive(true);
        }

        private void UpdatePanel() {
            if (_models.Count <= 0) return;
            _levelText.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("CL_Team_FloorIndex"), _airspaceInfo.Layer) + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space) + ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("Trial1"), _airspaceInfo.Level));
            _winTitleGroup.alpha = _result == ResultType.Win || _result == ResultType.Passed ? 1 : 0;
            _loseTitleGroup.alpha = _result == ResultType.Lose ? 1 : 0;

            if(_result == ResultType.Win) {
                _nextBtnText.SetText(LocalizationManager.GetTranslation("ReStartBattle"));
                _ani.SetTrigger("Win");
                Invoke(ShowEffect, 0.8f);
            }
            else if(_result == ResultType.Lose) {
                _nextBtnText.SetText(LocalizationManager.GetTranslation("ClearBattle"));
                _ani.SetTrigger("Lose");
            }
            else if(_result == ResultType.Passed) {
                _nextBtnText.SetText(LocalizationManager.GetTranslation("ReStartBattle"));
                _ani.SetTrigger("Win");
                Invoke(ShowEffect, 0.8f);
            }

            int totelCost = 0;
            var goalIndex = -1;
            if (_models.Count == 2) {
                if(_models[0].Status == EAirspaceOneLayerStatus.Passed) {
                    if(_models[1].Status == EAirspaceOneLayerStatus.Passed) {
                        _lineCouple.SetActive(true);
                        _fullCouple.enabled = true;
                    }
                    else {
                        _arrowCouple.SetActive(true);
                    }
                }
                else {
                    _lineCouple.SetActive(true);
                }
            }

            for (int i = 0; i < _models.Count; ++i) {
                if(_models[i].Status == EAirspaceOneLayerStatus.Passed) {
                    goalIndex = i;
                }
                else if(_models[i].Status == EAirspaceOneLayerStatus.Unlock) {
                    goalIndex = -1;
                }
                if(i < _goItemList.Count) {
                    _goItemList[i].gameObject.SetActive(true);
                    _goItemList[i].SetData(_models[i]);
                }
                try {
                    if (_models.Count == 3 && i == 0 && _models[i].Status == EAirspaceOneLayerStatus.Passed) {
                        if (_models[0].Status == EAirspaceOneLayerStatus.Passed) {
                            if (_models[1].Status == EAirspaceOneLayerStatus.Passed) {
                                _lineOne.SetActive(true);
                                _fullOne.enabled = true;
                            }
                            else {
                                _arrowOne.SetActive(true);
                            }
                        }
                        else {
                            _lineOne.SetActive(true);
                        }
                    }
                    else if (_models.Count == 3 && i == 1 && _models[i].Status == EAirspaceOneLayerStatus.Passed) {
                        if (_models[1].Status == EAirspaceOneLayerStatus.Passed) {
                            if (_models[2].Status == EAirspaceOneLayerStatus.Passed) {
                                _lineTwo.SetActive(true);
                                _fullTwo.enabled = true;
                            }
                            else {
                                _arrowTwo.SetActive(true);
                            }
                        }
                        else {
                            _lineTwo.SetActive(true);
                        }
                    }
                }
                catch (Exception ex) {
                    DBug.Log("【UIAirspaceGameOver】 SetLine or Arrow : " + ex.Message);
                }
                
                totelCost += _models[i].CostTime;
            }

            if(_goals.TryGetValue(goalIndex, out List<AirspaceGoal> list)){
                _goalPanel.gameObject.SetActive(true);
                for (int i = 0; i < list.Count; ++i) {
                    if(i < _goalItems.Count) {
                        _goalItems[i].gameObject.SetActive(true);
                        _goalItems[i].SetData(list[i].Desc, list[i].Passed);
                    }
                }
            }
            else {
                _goalPanel.gameObject.SetActive(false);
            }

            _totelTime.SetText(LocalizationManager.GetTranslation("TotalTime") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space) + TimeUtility.GetTimeMS((ulong)totelCost));

            if(_rewardList.Count > 0) {
                _scrollReward.SetElementAmount(_rewardList.Count);
                _scrollRelic.SetElementAmount(_relicList.Count);

                _rewardPanel.SetActive(true);
                _closeRewardGroup.gameObject.SetActive(true);
            }
            else {
                _rewardPanel.SetActive(false);
            }
        }
    }
}
