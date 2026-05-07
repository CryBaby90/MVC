using Datap;
using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveBattleStartPanelView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickStartBtn(RoleClanPveDragonSlot dragonSlot);
            void OpenDragonEdit(bool openEdit);
            void ClickConfirmSelectBtn(RoleClanPveDragonSlot dragonSlot);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _startBtn;
        [SerializeField] UIButton _confirmSelectBtn;
        [SerializeField] UIButton _dragonEditBtn;
        [SerializeField] Text _energyText;
        [SerializeField, VarArray(5)] List<UIGuildPveDragonItem> _dragonItems;

        public struct ViewData {
            public int EnergyCost;
            public int EnergyLimit;
            public IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> DragonDic;
            public bool IsShowSelect;
        }

        private ViewData _viewData;
        private RoleClanPveDragonSlot _dragonSlot = null;
        private UIGuildPveDragonItem _selectItem = null;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            UpdataView(param);
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _startBtn?.Dispose();
            _dragonEditBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _startBtn?.Setup(ClickStartBtn);
            _dragonEditBtn?.Setup(ClickDragonEditBtn);
            _confirmSelectBtn?.Setup(ClickConfirmSelectBtn);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickStartBtn() {
            (_clickEvent as IViewEvent)?.ClickStartBtn(_dragonSlot);
        }
        
        private void ClickConfirmSelectBtn() {
            (_clickEvent as IViewEvent)?.ClickConfirmSelectBtn(_dragonSlot);
        }

        private void ClickDragonEditBtn() {
            (_clickEvent as IViewEvent)?.OpenDragonEdit(false);
        }

        public void UpdataView(UIParam param) {
            if (param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;

                _energyText?.SetText(_viewData.EnergyCost.ToString());
                for (int i = 0; i < _dragonItems.Count; ++i) {
                    var item = _dragonItems[i];
                    if (_viewData.DragonDic.TryGetValue(i + 1, out var dragonInfo)) {
                        item?.SetData(dragonInfo.Item1, dragonInfo.Item2);
                        if(dragonInfo.Item1 != null) {
                            item?.UpdateEnergy(dragonInfo.Item1.Energy, _viewData.EnergyLimit);
                        }
                        item?.SetAction(OnDragonItemClick);
                        item?.gameObject?.SetActive(true);
                    }
                    else {
                        item?.gameObject?.SetActive(false);
                    }
                }
                
                _startBtn.gameObject.SetActive(!_viewData.IsShowSelect);
                _confirmSelectBtn.gameObject.SetActive(_viewData.IsShowSelect);
            }
        }

        private void OnDragonItemClick(RoleClanPveDragonSlot dragonSlot, UIGuildPveDragonItem selectItem) {
            if(dragonSlot != null && dragonSlot.DragonId != 0) {
                if(dragonSlot.Working != null && dragonSlot.Working.PointId != 0) {
                    LogPanel.Log(LocalizationManager.GetTranslation("ClanPveDragonInColloecting"));
                }
                else {
                    if (dragonSlot.Energy < _viewData.EnergyCost) {
                        //LogPanel.Log(LocalizationManager.GetTranslation("ClanPveDragonNotEnoughEnergy"));
                        UIManager.Instance.OpenUI<UIGuildPveDragonAddEnergyPanelController>();
                        return;
                    }
                    if (_selectItem != null && _dragonSlot != null) {
                        _selectItem?.Select(false);
                        _selectItem = null;
                        if (dragonSlot.DragonId == _dragonSlot.DragonId) {
                            _dragonSlot = null;
                            return;
                        }
                    }
                    _selectItem = selectItem;
                    _dragonSlot = dragonSlot;
                    _selectItem?.Select(true);
                }
            }
            else {
                (_clickEvent as IViewEvent)?.OpenDragonEdit(true);
            }
        }
    }
}