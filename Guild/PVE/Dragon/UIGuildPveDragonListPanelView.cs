using Datap;
using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveDragonListPanelView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(Dictionary<int, IElementDragonModel> dragonShowList, bool showTips);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] Text _title;
        [SerializeField] SelectableDragonListPanel _monoPanel;
        [SerializeField, VarArray(5)] List<UIGuildPveDragonItem> _dragonItems;
        [SerializeField] UIGuildPveDragonItem _curDragonItem;
        [SerializeField] UIGuildPveDragonItem _replaceDragonItem;

        public struct ViewData {
            public int OperateIndex;
            public int DragonEnergyLimit;
            public int InitDragonEnergy;
            public IReadOnlyList<IElementDragonModel> DragonList;
            public IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> OriginalDragonDic;
        }
        private ViewData _viewData;
        

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                var dragonDic = new Dictionary<int, IElementDragonModel>(_viewData.OriginalDragonDic.Count);
                foreach (var kv in _viewData.OriginalDragonDic) {
                    var index = kv.Key;
                    var model = kv.Value.Item2;
                    dragonDic.Add(index, model);
                    OnDragonSelected(index, model);
                }

                _monoPanel?.SetData(levelNum: dragonDic.Count, _viewData.DragonList, dragonDic, (_clickEvent as IViewEvent).ClickConfirmBtn, _controller);
                _monoPanel?.SetOperateIndex(_viewData.OperateIndex);
                _monoPanel?.SetSelectAction(OnDragonSelected);

                if (_viewData.OperateIndex > 0) {
                    _title.SetText(LocalizationManager.GetTranslation("ClanPveReplaceDragon"));
                    if (_viewData.OriginalDragonDic.TryGetValue(_viewData.OperateIndex, out var value)) {
                        if (value.Item1 != null) {
                            _curDragonItem.UpdateEnergy($"{value.Item1.Energy}/{_viewData.InitDragonEnergy}");
                        }
                    }
                    _replaceDragonItem.UpdateEnergy("0/0");
                }
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);

            foreach (var item in _dragonItems) {
                item.gameObject.SetActive(true);
            }
            _curDragonItem.gameObject.SetActive(true);
            _replaceDragonItem.gameObject.SetActive(true);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void OnDragonSelected(int index, IElementDragonModel selectModel) {
            if (_viewData.OperateIndex < 0) return;

            int energy = 0;
            if (selectModel != null && _viewData.OriginalDragonDic.TryGetValue(index, out var dragonInfo)) {
                if(dragonInfo.Item2 == null) {
                    energy = _viewData.InitDragonEnergy;
                }
                else {
                    if(selectModel.Id == dragonInfo.Item2.Id && dragonInfo.Item1 != null) {
                        energy = dragonInfo.Item1.Energy;
                    }
                }
            }
            if(index - 1 < _dragonItems.Count) {
                _dragonItems[index - 1]?.UpdateEnergy(energy, _viewData.DragonEnergyLimit);
                bool originalDragon = false;
                if(_viewData.OriginalDragonDic.TryGetValue(index, out var value)) {
                    if(value.Item2 != null) {
                        originalDragon = true;
                    }
                }
                _dragonItems[index - 1]?.Mask(selectModel != null && index != _viewData.OperateIndex && _viewData.OperateIndex != -1 && originalDragon);
            }
        }
    }
}

