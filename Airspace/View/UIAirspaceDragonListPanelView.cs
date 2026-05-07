using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceDragonListPanelView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(Dictionary<int, ElementDragonModel> dragonShowList);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] CanvasGroup _emptyListTips;
        [SerializeField, VarArray(3)] List<UIAirspaceTeamItem> _teamItems;

        List<ElementDragonModel> _dragonList = new List<ElementDragonModel>();
        Dictionary<int, ElementDragonModel> _dragonShowDic;
        AirSpaceOneLayerModel _curLayerModel;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<AirSpaceOneLayerModel, List<ElementDragonModel>, Dictionary<int, ElementDragonModel>> uiParam) {
                _curLayerModel = uiParam.Value1;
                _dragonList = uiParam.Value2;
                _dragonShowDic = uiParam.Value3;

                _uIScrollRect.SetElementAmount(_dragonList.Count);
                _emptyListTips.alpha = _dragonList.Count > 0 ? 0 : 1;
                UpdateTeamInfo();
            }   
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var dragonItem = (item as UIAirspaceDragonItem);
            dragonItem?.SetData(_dragonList[index]);
            dragonItem?.SetClickAction(OnClickItem);
            int order;
            var selected = IsSelectDragon(dragonItem.GetModel() as ElementDragonModel, out order);
            dragonItem?.Select(selected, order);
        }

        private bool IsSelectDragon(ElementDragonModel model, out int order) {
            bool select = false;
            order = 0;
            foreach (var kv in _dragonShowDic) {
                if (kv.Value == null) continue;
                if (kv.Value.Id == model.Id) {
                    select = true;
                    order = kv.Key;
                    break;
                }
            }
            return select;
        }

        private void OnClickItem(UIScrollElement element) {
            var item = (element as UIAirspaceDragonItem);
            if (item != null) {;
                var active = item.ActiveSelf();
                if (active) {
                    if (!CheckSquad()) {
                        AddToShowDic(item.GetModel() as ElementDragonModel);
                    }
                    else {
                        LogPanel.Log(LocalizationManager.GetTranslation("DragonNowMax"));
                    }
                }
                else {
                    RemoveFromShowDic(item.GetSelectOrder());
                }
            }
        }


        private void AddToShowDic(ElementDragonModel model) {
            foreach (var kv in _dragonShowDic) {
                if (kv.Value == null) {
                    _dragonShowDic[kv.Key] = model;
                    break;
                }
            }

            UpdateTeamInfo();
            _uIScrollRect.SetElementAmount(0);
            _uIScrollRect.SetElementAmount(_dragonList.Count);
        }

        private void RemoveFromShowDic(int index) {
            if(!_dragonShowDic.ContainsKey(index)) return;

            _dragonShowDic[index] = null;
            UpdateTeamInfo();
            _uIScrollRect.SetElementAmount(0);
            _uIScrollRect.SetElementAmount(_dragonList.Count);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            (_clickEvent as IViewEvent)?.ClickConfirmBtn(_dragonShowDic);
        }

        private bool CheckSquad() {
            bool full = true;
            foreach (var kv in _dragonShowDic) {
                if(kv.Value == null) {
                    full = false;
                    break;
                }
            }
            return full;
        }

        private void UpdateTeamInfo() {
            for (int i = 0; i < _teamItems.Count; ++i) {
                _teamItems[i].gameObject.SetActive(false);
                _teamItems[i].ShowUnselectBtn(false);
            }

            for (int i = 0; i < _curLayerModel.LayerConfig.LevelNum; ++i) {
                if (i < _teamItems.Count) {
                    int order = i + 1;
                    _teamItems[i].gameObject.SetActive(true);
                    _teamItems[i].SetOrder(order);
                    if (i < _dragonShowDic.Count) {
                        _teamItems[i].SetData(_dragonShowDic[order]);
                        _teamItems[i].ShowUnselectBtn(true);
                        _teamItems[i].UseUnselectBtn(ClickUnselectBtn);
                    }
                    else {
                        _teamItems[i].HideDragonItem();
                    }
                    if (i == _curLayerModel.LayerConfig.LevelNum - 1)
                        _teamItems[i].HideArrow();
                }
            }
        }

        private void ClickUnselectBtn(int order) {
            RemoveFromShowDic(order);
        }
    }
}

