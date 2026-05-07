using Datap;
using HotFix_Project.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveSweepPanelView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void OpenDragonEdit();
            void ClickStartBtn(RoleClanPveDragonSlot dragonSlot, int times);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _startBtn;
        [SerializeField] UIButton _maxBtn;
        [SerializeField] UIButton _addBtn;
        [SerializeField] UIButton _reduceBtn;
        [SerializeField] Text _sweepTimes;
        [SerializeField] Text _energyText;
        [SerializeField] Text _myDmgAccum;
        [SerializeField, VarArray(5)] List<UIGuildPveDragonItem> _dragonItems;

        public struct ViewData {
            public long MaxDmg;
            public int EnergyCost;
            public int EnergyLimit;
            public IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> DragonDic;
        }

        private ViewData _viewData;
        private RoleClanPveDragonSlot _dragonSlot = null;
        private UIGuildPveDragonItem _selectItem = null;

        private int MaxTimes {
            get {
                int maxTimes = 0;
                if(_dragonSlot != null) {
                    maxTimes = (int)Math.Floor((double)_dragonSlot.Energy / _viewData.EnergyCost);
                }
                return maxTimes;
            }
        }
        private const int _minTimes = 1;

        private int _currTimes;
        private int CurrTimes {
            get { return _currTimes; }
            set {
                _currTimes = value;
                if (_currTimes >= MaxTimes) {
                    _currTimes = MaxTimes;
                    if(_currTimes > _minTimes) {
                        _reduceBtn.EnableButton();
                    }
                    _addBtn.DisableButton(LocalizationManager.GetTranslation("SweepTimeMax"));
                    _maxBtn.DisableButton(LocalizationManager.GetTranslation("SweepTimeMax"));
                }
                else if (_currTimes <= _minTimes) {
                    _currTimes = _minTimes;
                    _reduceBtn.DisableButton();
                    _addBtn.EnableButton();
                    _maxBtn.EnableButton();
                }
                else {
                    _addBtn.EnableButton();
                    _reduceBtn.EnableButton();
                    _maxBtn.EnableButton();
                }
                _sweepTimes.SetText(_currTimes.ToString());
                _energyText?.SetText(Math.Max(_viewData.EnergyCost, _viewData.EnergyCost * _currTimes).ToString());
            }
        }

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            UpdataView(param);
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _startBtn?.Dispose();
            _maxBtn?.Dispose();
            _addBtn?.Dispose();
            _reduceBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _startBtn?.Setup(ClickStartBtn);
            _maxBtn?.Setup(ClickMaxBtn);
            _addBtn?.Setup(ClickAddBtn);
            _reduceBtn?.Setup(ClickReduceBtn);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickStartBtn() {
            (_clickEvent as IViewEvent)?.ClickStartBtn(_dragonSlot, CurrTimes);
        }

        private void ClickMaxBtn() {
            CurrTimes = MaxTimes;
        }

        private void ClickAddBtn() {
            ++CurrTimes;
        }

        private void ClickReduceBtn() {
            --CurrTimes;
        }

        private void ClearCurrTimes() {
            _currTimes = 0;
            _addBtn?.DisableButton(LocalizationManager.GetTranslation("SweepTimeMax"));
            _maxBtn?.DisableButton(LocalizationManager.GetTranslation("SweepTimeMax"));
            _reduceBtn?.DisableButton();
            _startBtn?.DisableButton(LocalizationManager.GetTranslation("ClanPveChooseFightDragon"));
        }

        public void UpdataView(UIParam param) {
            if (param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                ClearCurrTimes();
                _myDmgAccum?.SetText(_viewData.MaxDmg.ToFoldString());
                _energyText?.SetText(_viewData.EnergyCost.ToString());
                if(_dragonItems != null) {
                    for (int i = 0; i < _dragonItems.Count; ++i) {
                        var item = _dragonItems[i];
                        if (_viewData.DragonDic != null && _viewData.DragonDic.TryGetValue(i + 1, out var dragonInfo)) {
                            item?.SetData(dragonInfo.Item1, dragonInfo.Item2);
                            item?.SetAction(OnDragonItemClick);
                            if (dragonInfo.Item1 != null && dragonInfo.Item2 != null) {
                                item?.UpdateEnergy(dragonInfo.Item1.Energy, _viewData.EnergyLimit);
                            }
                            if (_dragonSlot != null && _dragonSlot.DragonId == dragonInfo.Item1.DragonId) {
                                item?.Select(true);
                                _dragonSlot = dragonInfo.Item1;
                                CurrTimes = _minTimes;
                                if (_dragonSlot.Energy >= _viewData.EnergyCost) {
                                    _startBtn?.EnableButton();
                                }
                                else {
                                    item?.Select(false);
                                    _dragonSlot = null;
                                    _selectItem = null;
                                }
                            }
                            else {
                                item?.Select(false);
                            }
                            item?.gameObject?.SetActive(true);
                        }
                        else {
                            item?.gameObject?.SetActive(false);
                        }
                    }
                }
            }
        }

        private void OnDragonItemClick(RoleClanPveDragonSlot dragonSlot, UIGuildPveDragonItem selectItem) {
            if (dragonSlot != null && dragonSlot.DragonId != 0) {
                if (dragonSlot.Working != null && dragonSlot.Working.PointId != 0) {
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
                            ClearCurrTimes();
                            return;
                        }
                    }
                    _selectItem = selectItem;
                    _dragonSlot = dragonSlot;
                    _selectItem?.Select(true);
                    CurrTimes = _minTimes;
                    _startBtn.EnableButton();
                }
            }
            else {
                (_clickEvent as IViewEvent)?.OpenDragonEdit();
            }
        }
    }
}

