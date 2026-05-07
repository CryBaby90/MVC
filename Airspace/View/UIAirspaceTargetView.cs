using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceTargetView : UIPopWindow {
        [SerializeField] UIButton _closedBtn;
        [SerializeField] RectTransform _bgRect;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] Text _tips;
        [SerializeField] GameObject _toggleGroup;
        [SerializeField, VarArray(3)] List<Toggle> _toggles;

        AirSpaceOneLayerModel _layerModel;
        Dictionary<int, List<AirspaceGoal>> _goalDic;
        List<AirspaceGoal> _goalList;

        enum TogglePage {
            One = 0,
            Two,
            Three,
        }

        TogglePage _page = TogglePage.One;
        TogglePage Page {
            get { return _page; }
            set {
                if (_page == value) return;
                _page = value;
                if(_page == TogglePage.One) {
                    _tips.SetText(_layerModel.LayerConfigLevel1Desc);
                }
                else if(_page == TogglePage.Two) {
                    _tips.SetText(_layerModel.LayerConfigLevel2Desc);
                }
                else if (_page == TogglePage.Three) {
                    _tips.SetText(_layerModel.LayerConfigLevel3Desc);
                }
                UpdatePanel();
            }
        }

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            if (param is UIParam<AirSpaceOneLayerModel, Dictionary<int, List<AirspaceGoal>>> uiParam) {
                _layerModel = uiParam.Value1;
                _goalDic = uiParam.Value2;
            }
            Init();
            UpdatePanel();
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();

            for (int i = 0; i < _toggles.Count; ++i) {
                _toggles[i].onValueChanged.RemoveAllListeners();
            }
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            if (_layerModel.LayerConfig.LevelNum <= 1) {
                _bgRect.sizeDelta = new Vector2(_bgRect.rect.width, 954f);
            }
            else {  
                for (int i = 0; i < _layerModel.LayerConfig.LevelNum; ++i) {
                    if (i < _toggles.Count) {
                        int index = i;
                        _toggles[i].gameObject.SetActive(true);
                        _toggles[i].onValueChanged.AddListener((bool result) => {
                            if (result) {
                                Page = (TogglePage)index;
                            }
                        });
                    }
                }
            }

            _tips.SetText(_layerModel.LayerConfigLevel1Desc);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var goalItem = (item as UIAirspaceGoal);
            goalItem?.SetData(_goalList[index].Desc, _goalList[index].Passed);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void UpdatePanel() {
            if (_goalDic.TryGetValue((int)Page, out _goalList)) {
                _uIScrollRect.SetElementAmount(_goalList.Count);
            }
        }
    }
}

