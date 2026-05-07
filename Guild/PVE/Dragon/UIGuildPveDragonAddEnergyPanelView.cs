using System;
using Datap;
using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveDragonAddEnergyPanelView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(RoleClanPveDragonSlot dragonSlot);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;
        [SerializeField] Text _textPropDesc;
        [SerializeField] Text _textPropCnt;
        [SerializeField, VarArray(5)] List<UIGuildPveDragonItem> _dragonItems;

        public struct ViewData {
            public int EnergyLimit;
            public IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> DragonDic;
        }

        private ViewData _viewData;
        private RoleClanPveDragonSlot _dragonSlot = null;
        private UIGuildPveDragonItem _selectItem = null;
        private long _propNowCnt = 0;
        private int _hyperLink = 0;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            UpdataView(param);
        }

        protected override void OnClose() {
            base.OnClose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }
        
        private void ClickConfirmBtn() {
            if (_propNowCnt <= 0) {
                if (_hyperLink > 0) {
                    UIManager.Instance.OpenUI<UITextPopupController>(new UIParam<string, Action<bool>, bool>(LocalizationManager.GetTranslation("ClanPveGobuyEnergy"), (bool result) => {
                        if(result)
                            UIManager.Instance.OpenHyperLink(_hyperLink);
                    }, true));  
                }
                else {
                    LogPanel.Log(LocalizationManager.GetTranslation("ClanPveNotEnoughItem"));
                }
                return;
            }
            (_clickEvent as IViewEvent)?.ClickConfirmBtn(_dragonSlot);
        }

        public void UpdataView(UIParam param) {
            if (param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                
                for (int i = 0; i < _dragonItems.Count; ++i) {
                    var item = _dragonItems[i];
                    if (_viewData.DragonDic.TryGetValue(i + 1, out var dragonInfo)) {
                        item?.SetData(dragonInfo.Item1, dragonInfo.Item2);
                        if(dragonInfo.Item1 != null) {
                            item?.UpdateEnergy(dragonInfo.Item1.Energy, _viewData.EnergyLimit);
                            item?.SetAction(OnDragonItemClick);
                            item?.gameObject?.SetActive(true);
                        }
                        else {
                            item?.gameObject?.SetActive(false);
                        }
                    }
                    else {
                        item?.gameObject?.SetActive(false);
                    }
                }
                var dragonEnergyExchange = GuildDataManager.GetInstance().MyGuild?.ClanPveModel?.DragonEnergyExchange;
                var propId = dragonEnergyExchange[0];
                var energyRestore = dragonEnergyExchange[1];
                _textPropDesc.SetText(String.Format(LocalizationManager.GetTranslation("ClanPveUseAddEnergy"),energyRestore));
                var cnt = PropDataManager.GetInstance().GetUserPropCount(propId);
                _propNowCnt = cnt;
                _hyperLink = PropDataManager.GetInstance().FindPropDetail(propId).HyperLink;
                if (cnt == 0) {
                    _textPropCnt.color = Color.red;
                }
                else {
                    _textPropCnt.color = Color.white;
                }

                _textPropCnt.text = $"{cnt.ToFoldString()}/1";

            }
        }

        private void OnDragonItemClick(RoleClanPveDragonSlot dragonSlot, UIGuildPveDragonItem selectItem) {
            if (dragonSlot != null && dragonSlot.DragonId != 0) {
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
    }
}