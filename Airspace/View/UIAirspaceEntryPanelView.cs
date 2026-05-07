using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static HotFix_Project.UI.View.TaskAwardButton;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceEntryPanelView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickRewardButton();
            void OnClickTaskAwardButton(AirSpaceTaskIndex taskIndex);
            void ClickChallengelInfoBtn();
            void ChangeLayerIndex(int layerIndex);
            void OnClickTeamItem();
            void ClickEditBtn();
            void ClickNextBtn();
            void ClickInfoBtn();
            void ClickWishBtn();
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] UIButton _wishBtn;
        [SerializeField] UIButton _editBtn;
        [SerializeField] UIButton _nextBtn;
        [SerializeField] Animator _ani;
        [SerializeField] GameObject _bgBlue;
        [SerializeField] GameObject _bgPurple;

        [Header("Top")]
        [SerializeField] Text _title;
        [SerializeField] Text _recommendLvl;
        [SerializeField] UIButton _leftBtn;
        [SerializeField] UIButton _rightBtn;
        [SerializeField] UIButton _rewardButton;
        [SerializeField] Text _tipsText;
        [SerializeField] Image _bgImage;

        [Header("挑战")]
        [SerializeField] UIButton _challengelInfoBtn;
        [SerializeField] Text _curStarText;
        [SerializeField] TaskDailyAwardButton _taskOneButton;
        [SerializeField] TaskDailyAwardButton _taskTwoButton;
        [SerializeField] TaskDailyAwardButton _taskThreeButton;
        [SerializeField] UIRedPointItem _taskOneRedPoint;
        [SerializeField] UIRedPointItem _taskTwoRedPoint;
        [SerializeField] UIRedPointItem _taskThreeRedPoint;
        [SerializeField] Slider _processSlider;
        [SerializeField] Image _processImage;
        [SerializeField] Text _starTextOne;
        [SerializeField] Text _starTextTwo;
        [SerializeField] Text _starTextThree;
        [SerializeField] Image _starImageOne;
        [SerializeField] Image _starImageTwo;
        [SerializeField] Image _starImageThree;
        [SerializeField] Sprite _unlockStar;
        [SerializeField] Sprite _lockStar;

        [Header("队伍")]
        [SerializeField] UIAirspaceTeamItem _teamItemOne;
        [SerializeField] UIAirspaceTeamItem _teamItemTwo;
        [SerializeField] UIAirspaceTeamItem _teamItemThree;

        List<Text> _starTexts = new List<Text>();
        List<Image> _starImages = new List<Image>();
        List<TaskDailyAwardButton> _taskBtns = new List<TaskDailyAwardButton>();
        List<UIRedPointItem> _taskRedPoints = new List<UIRedPointItem>();
        List<UIAirspaceTeamItem> _teamItems = new List<UIAirspaceTeamItem>();

        AirSpaceOneSeasonModel _curSeasonModel;
        AirSpaceOneLayerModel _curLayerModel;
        Dictionary<int, ElementDragonModel> _dragonDic;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if (param is UIParam<AirSpaceOneSeasonModel, AirSpaceOneLayerModel, Dictionary<int, ElementDragonModel>, int> uiParam) {
                _curSeasonModel = uiParam.Value1;
                UpdateDragonDic(uiParam.Value3);
                UpdatePanel(uiParam.Value2, uiParam.Value4);

                if (!_curSeasonModel.IsNormalSeason) {
                    _bgBlue.SetActive(false);
                    _bgPurple.SetActive(true);
                }
                else {
                    _bgBlue.SetActive(true);
                    _bgPurple.SetActive(false);
                    _wishBtn.gameObject.SetActive(false);
                }
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _wishBtn?.Dispose();
            _editBtn?.Dispose();
            _nextBtn?.Dispose();
            _leftBtn?.Dispose();
            _rightBtn?.Dispose();
            _rewardButton?.Dispose();
            _challengelInfoBtn?.Dispose();
            _processSlider.onValueChanged.RemoveAllListeners();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _wishBtn?.Setup(ClickWishBtn);
            _editBtn?.Setup(ClickEditBtn);
            _nextBtn?.Setup(ClickNextBtn);
            _leftBtn?.Setup(ClickLeftBtn);
            _rightBtn?.Setup(ClickRightBtn);
            _rewardButton?.Setup(ClickRewardButton);
            _challengelInfoBtn?.Setup(ClickChallengelInfoBtn);

            _processSlider.onValueChanged.AddListener((float value) => {
                _processImage.enabled = value == 0 ? false : true;
            });

            _taskBtns.Add(_taskOneButton);
            _taskBtns.Add(_taskTwoButton);
            _taskBtns.Add(_taskThreeButton);

            _taskRedPoints.Add(_taskOneRedPoint);
            _taskRedPoints.Add(_taskTwoRedPoint);
            _taskRedPoints.Add(_taskThreeRedPoint);

            _teamItems.Add(_teamItemOne);
            _teamItems.Add(_teamItemTwo);
            _teamItems.Add(_teamItemThree);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickWishBtn() {
            (_clickEvent as IViewEvent)?.ClickWishBtn();
        }

        private void ClickEditBtn() {
            (_clickEvent as IViewEvent)?.ClickEditBtn();
        }

        private void ClickNextBtn() {
            for (int i = 1; i <= _curLayerModel.LayerConfig.LevelNum; ++i) {
                if (!_dragonDic.TryGetValue(i, out var dragonModel)) {
                    LogPanel.Log(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("NotEnoughDrogon"), _curLayerModel.LayerConfig.LevelNum));
                    return;
                }
            }
            (_clickEvent as IViewEvent)?.ClickNextBtn();
        }

        private void ClickLeftBtn() {
            (_clickEvent as IViewEvent)?.ChangeLayerIndex(_curLayerModel.Layer - 1);
        }

        private void ClickRightBtn() {
            (_clickEvent as IViewEvent)?.ChangeLayerIndex(_curLayerModel.Layer + 1);
        }

        private void ClickRewardButton() {
            (_clickEvent as IViewEvent)?.ClickRewardButton();
        }

        private void ClickChallengelInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickChallengelInfoBtn();
        }

        public void UpdatePanel(AirSpaceOneLayerModel layerModel, int curIndex) {
            this._curLayerModel = layerModel;
            _leftBtn.gameObject.SetActive(true);
            _rightBtn.gameObject.SetActive(true);
            if(curIndex <= 1) {
                _leftBtn.gameObject.SetActive(false);
            }
            if(curIndex >= _curSeasonModel.CurLayerIndex) {
                _rightBtn.gameObject.SetActive(false);
            }
            _ani.SetTrigger("Play");
            _recommendLvl.SetText(LocalizationManager.GetTranslation("RecommandLevel") + layerModel.LayerConfig.RecommendLevel);
            if (layerModel.LayerConfig.RecommendLevel <= PlayerDataManager.Instance.UserLevel) {
                _recommendLvl.color = Color.white;
            }
            else {
                _recommendLvl.color = Color.red;
            }
            _title.SetText(LocalizationManager.GetTranslation(layerModel.LayerConfig.LayerName));
            _tipsText.SetText(LocalizationManager.GetTranslation(layerModel.LayerConfig.TipsText));
            _bgImage.SetSprite(layerModel.LayerConfig.Bg_path);
            UpdateStarInfo(layerModel);
            UpdateTeamInfo();
        }

        public void UpdateStarInfo(AirSpaceOneLayerModel layerModel) {
            _curStarText.SetText(layerModel.Star.ToString());
            _processSlider.value = layerModel.MaxStar;
            _processSlider.maxValue = layerModel.MaxStar;
            _processSlider.value = layerModel.Star;

            _taskBtns.Clear();
            _taskRedPoints.Clear();
            _starTexts.Clear();
            _starImages.Clear();
            var taskStatusDic = layerModel.GetTaskStatusDic();
            if (taskStatusDic.Count == 2) {
                _taskBtns.Add(_taskOneButton);
                _taskBtns.Add(_taskThreeButton);
                _taskBtns.Add(_taskTwoButton);

                _taskRedPoints.Add(_taskOneRedPoint);
                _taskRedPoints.Add(_taskThreeRedPoint);
                _taskRedPoints.Add(_taskTwoRedPoint);

                _starTexts.Add(_starTextOne);
                _starTexts.Add(_starTextThree);
                _starTexts.Add(_starTextTwo);

                _starImages.Add(_starImageOne);
                _starImages.Add(_starImageThree);
                _starImages.Add(_starImageTwo);
            }
            else {
                _taskBtns.Add(_taskOneButton);
                _taskBtns.Add(_taskTwoButton);
                _taskBtns.Add(_taskThreeButton);

                _taskRedPoints.Add(_taskOneRedPoint);
                _taskRedPoints.Add(_taskTwoRedPoint);
                _taskRedPoints.Add(_taskThreeRedPoint);

                _starTexts.Add(_starTextOne);
                _starTexts.Add(_starTextTwo);
                _starTexts.Add(_starTextThree);

                _starImages.Add(_starImageOne);
                _starImages.Add(_starImageTwo);
                _starImages.Add(_starImageThree);
            }

            for (int i = 0; i < AirspaceDataManager.MAXLEVELCOUNT; ++i) {
                if(i < _starTexts.Count) {
                    _starTexts[i].enabled = false;
                    _starImages[i].enabled = false;
                    _taskBtns[i].gameObject.SetActive(false);
                } 
            }
            int index = 0;
            for (int i = (int)AirSpaceTaskIndex.KAirSpaceTaskIndexStar1; i <= (int)AirSpaceTaskIndex.KAirSpaceTaskIndexStar3; ++i) {
                if (index < _starTexts.Count) {
                    var taskIndex = (AirSpaceTaskIndex)i;
                    if (taskStatusDic.TryGetValue(taskIndex, out TaskProcessStatus status)) {
                        ChestState chestState = ChestState.Idle;
                        TaskProcessStatus taskStatus = TaskProcessStatus.InProgress;
                        if (taskIndex == AirSpaceTaskIndex.KAirSpaceTaskIndexStar1) {
                            _starTexts[index].SetText(layerModel.LayerConfig.State1Star.ToString());
                            _starImages[index].SetSprite(layerModel.Star >= layerModel.LayerConfig.State1Star ? _unlockStar : _lockStar);
                            taskStatusDic.TryGetValue(AirSpaceTaskIndex.KAirSpaceTaskIndexStar1, out taskStatus);
                        }
                        else if (taskIndex == AirSpaceTaskIndex.KAirSpaceTaskIndexStar2) {
                            _starTexts[index].SetText(layerModel.LayerConfig.State2Star.ToString());
                            _starImages[index].SetSprite(layerModel.Star >= layerModel.LayerConfig.State2Star ? _unlockStar : _lockStar);
                            taskStatusDic.TryGetValue(AirSpaceTaskIndex.KAirSpaceTaskIndexStar2, out taskStatus);
                        }
                        else if (taskIndex == AirSpaceTaskIndex.KAirSpaceTaskIndexStar3) {
                            _starTexts[index].SetText(layerModel.LayerConfig.State3Star.ToString());
                            _starImages[index].SetSprite(layerModel.Star >= layerModel.LayerConfig.State3Star ? _unlockStar : _lockStar);
                            taskStatusDic.TryGetValue(AirSpaceTaskIndex.KAirSpaceTaskIndexStar3, out taskStatus);
                        }
                        _starTexts[index].enabled = true;
                        _starImages[index].enabled = true;
                        _taskBtns[index].gameObject.SetActive(true);
                        if (taskStatus == TaskProcessStatus.InProgress) {
                            chestState = ChestState.Idle;
                        }
                        else if (taskStatus == TaskProcessStatus.Done) {
                            chestState = ChestState.Ready;
                        }
                        else if (taskStatus == TaskProcessStatus.GotAward) {
                            chestState = ChestState.Over;
                        }
                        _taskBtns[index].RefreshState(chestState, 0);
                        _taskBtns[index].SetClickEvent(() => {
                            (_clickEvent as IViewEvent)?.OnClickTaskAwardButton(taskIndex);
                        });
                        _taskRedPoints[index].SetParam((long)taskIndex, (long)layerModel.ID);
                        ++index;
                    }
                }
            }
        }

        public void UpdateDragonDic(Dictionary<int, ElementDragonModel> dragonDic) {
            _dragonDic = dragonDic;
        }

        private void UpdateTeamInfo() {
            for (int i = 0; i < AirspaceDataManager.MAXLEVELCOUNT; ++i) {
                _teamItems[i].gameObject.SetActive(false);
            }
            for (int i = 0; i < _curLayerModel.LayerConfig.LevelNum; ++i) {
                if (i < _teamItems.Count) {
                    int dragonIndex = i + 1; //编队从1开始
                    _teamItems[i].gameObject.SetActive(true);
                    _teamItems[i].UseAddBtn(OnClickTeamItem);
                    _teamItems[i].SetOrder(i + 1, true);
                    if (_dragonDic.TryGetValue(dragonIndex, out ElementDragonModel dragonModel)) {
                        _teamItems[i].SetData(dragonModel);
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptySquad, 0, -1, (long)i + 1);
                    }
                    else {
                        _teamItems[i].HideDragonItem();
                        RedPointDataManager.GetInstance().SetValue(ERedPointId.AirspaceEmptySquad, 1, -1, (long)i + 1);
                    }
                    if (i == _curLayerModel.LayerConfig.LevelNum - 1)
                        _teamItems[i].HideArrow();
                }
            }
        }

        private void OnClickTeamItem() {
            (_clickEvent as IViewEvent)?.OnClickTeamItem();
        }
    }
}
