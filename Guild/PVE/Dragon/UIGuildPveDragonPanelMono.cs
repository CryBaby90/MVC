using Datap;
using DG.Tweening;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public class UIGuildPveDragonPanelMono : MonoBehaviour {
        [SerializeField] GameObject _btnPanelGo;
        [SerializeField] UIBindScript _equipBtnScript;
        [SerializeField] UIBindScript _replaceBtnScript;
        [SerializeField] UIBindScript _workingBtnScript;
        [SerializeField] Image _imgSelect;
        [SerializeField] Text _workingBtnText;
        [SerializeField] UIBindScript _uIScrollRectScript;
        
        [Header("祝福配置")]
        [SerializeField] GameObject _relicPanel;
        [SerializeField] UIBindScript _relicPanelCloseBtnScript;
        [SerializeField] UIBindScript _relicConfigBtnScript;
        [SerializeField] UIBindScript _relicEditBtnScript;
        [SerializeField] UIBindScript _uISlectRelicScrollRectScript;
        [SerializeField] UIBindScript _relicConfBtnRedScript;
        
        [Header("其他")]
        //公会战体力面板
        [SerializeField] UIClanPveEnergyPanel _clanPveEnergyPanel;

        UIRedPointItem _relicConfBtnRed;

        public enum EPanelType {
            None,
            DragonInfo,
            DragonRelic,
            Max,
        }
        private EPanelType _panelType = EPanelType.None;
        private EPanelType PanelType {
            get { return _panelType; }
            set {
                if (_panelType != value) {
                    _panelType = value;
                    if (_panelType == EPanelType.DragonInfo) {
                        _relicPanel.SetActive(false);
                        _btnPanelGo.SetActive(true);
                        _relicConfigAction?.Invoke(true);
                    }
                    else if (_panelType == EPanelType.DragonRelic) {
                        _relicPanel.SetActive(true);
                        _btnPanelGo.SetActive(false);
                        _relicConfigAction?.Invoke(false);
                    }
                }
            }
        }

        UIScrollRect _uIScrollRect;
        UIScrollRect _uISlectRelicScrollRect;

        UIButton _equipBtn;
        UIButton _replaceBtn;
        UIButton _workingBtn;
        UIButton _relicPanelCloseBtn;
        UIButton _relicConfigBtn;
        UIButton _relicEditBtn;

        Sprite _activeStar;
        Sprite _emptyStar;

        int _dragonEnergyLimit;
        int _curSlotIndex = 1;
        IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> _guildPveData;
        (RoleClanPveDragonSlot, IElementDragonModel) _selectDragon;
        IReadOnlyDictionary<int, IReadOnlyList<IRelicPosModel>> _relicPosDic;
        IReadOnlyList<IRelicPosModel> _selectRelicPosList;

        Action<IElementDragonModel, int> _clickAction;
        Action<RoleClanPveDragonSlot> _replaceAction;
        Action _equipAction;
        Action<bool> _relicConfigAction;
        Action<IElementDragonModel, IReadOnlyList<IRelicPosModel>> _relicEditAction;
        Action<IRelicModel> _relicItemClickAction;
        Action<RoleClanPveDragonSlot> _workingBtnAction;

        private void Awake() {
            _imgSelect.DOFade(0.4f, 1f).SetEase(Ease.Flash, 2, 0).SetLoops(-1);

            _uIScrollRect = new UIScrollRect();
            _uIScrollRect.SetBindScript(_uIScrollRectScript);
            _uIScrollRect.onItemVisiable = OnItemVisible;
            _uIScrollRect.OnCreateItemsComplete = OnCreateItemsComplete;

            _uISlectRelicScrollRect = new UIScrollRect();
            _uISlectRelicScrollRect.SetBindScript(_uISlectRelicScrollRectScript);
            _uISlectRelicScrollRect.onItemVisiable = OnSelectRelicItemVisiable;

            _equipBtn = new UIButton();
            _equipBtn.SetBindScript(_equipBtnScript);
            _equipBtn?.Setup(OnClickEquipBtn);

            _replaceBtn = new UIButton();
            _replaceBtn.SetBindScript(_replaceBtnScript);
            _replaceBtn?.Setup(OnClickReplaceBtn);

            _workingBtn = new UIButton();
            _workingBtn.SetBindScript(_workingBtnScript);
            _workingBtn?.Setup(OnClickWorkingBtn);

            _relicPanelCloseBtn = new UIButton();
            _relicPanelCloseBtn.SetBindScript(_relicPanelCloseBtnScript);
            _relicPanelCloseBtn?.Setup(OnClickRelickPanelCloseBtn);

            _relicConfigBtn = new UIButton();
            _relicConfigBtn.SetBindScript(_relicConfigBtnScript);
            _relicConfigBtn?.Setup(OnClickRelicConfigBtn);

            _relicConfBtnRed = new UIRedPointItem();
            _relicConfBtnRed.SetBindScript(_relicConfBtnRedScript);

            _relicEditBtn = new UIButton();
            _relicEditBtn.SetBindScript(_relicEditBtnScript);
            _relicEditBtn?.Setup(OnClickRelicEditBtn);
            
            _clanPveEnergyPanel.InitPanel();
        }

        private void OnDestroy() {
            _equipBtn?.Dispose();
            _replaceBtn?.Dispose();
            _workingBtn?.Dispose();
            _relicPanelCloseBtn?.Dispose();
            _relicConfigBtn?.Dispose();
            _relicEditBtn?.Dispose();
        }

        private void OnClickEquipBtn() {
            if(_equipAction != null) {
                _equipAction.Invoke();
            }
        }

        private void OnClickReplaceBtn() {
            if(_replaceAction != null && _selectDragon.Item2 != null) {
                _replaceAction.Invoke(_selectDragon.Item1);
            }
        }

        private void OnClickWorkingBtn() {
            if(_workingBtnAction != null && _selectDragon.Item2 != null) {
                _workingBtnAction.Invoke(_selectDragon.Item1);
            }
        }

        private void OnClickRelickPanelCloseBtn() {
            PanelType = EPanelType.DragonInfo;
        }

        private void OnClickRelicConfigBtn() {
            var index = (int)PanelType + 1;
            if (index >= (int)EPanelType.Max) {
                index = (int)EPanelType.None + 1;
            }
            PanelType = (EPanelType)index;
        }

        private void OnClickRelicEditBtn() {
            if(_selectRelicPosList != null && _selectDragon.Item2 != null) {
                _relicEditAction?.Invoke(_selectDragon.Item2, _selectRelicPosList);
            }
        }

        public void SetEquipAction(Action action) {
            _equipAction = action;
        }

        public void SetReplaceAction(Action<RoleClanPveDragonSlot> replaceAction) {
            _replaceAction = replaceAction;
        }

        public void SetRelicConfigBtnAction(Action<bool> relicConfigAction) {
            _relicConfigAction = relicConfigAction;
        }

        public void SetRelicEditBtnAction(Action<IElementDragonModel, IReadOnlyList<IRelicPosModel>> relicEditAction) {
            _relicEditAction = relicEditAction;
        }

        public void SetRelicItemAction(Action<IRelicModel> action) {
            _relicItemClickAction = action;
        }

        public void SetWorkingBtnAction(Action<RoleClanPveDragonSlot> workingAction) {
            _workingBtnAction = workingAction;
        }

        public void InitData(IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> guildPveData, IReadOnlyDictionary<int, IReadOnlyList<IRelicPosModel>> relicPosDic, int dragonEnergyLimit, Sprite activeStar, Sprite emptyStar, UIControllerBase controller, Action<IElementDragonModel, int> clickAction) {
            _dragonEnergyLimit = dragonEnergyLimit;
            _activeStar = activeStar;
            _emptyStar = emptyStar;
            _clickAction = clickAction;

            _uIScrollRect.Initialize(controller);
            _uISlectRelicScrollRect.Initialize(controller);
            PanelType = EPanelType.DragonInfo;

            UpdateView(guildPveData, relicPosDic);

            foreach (var kv in guildPveData) {
                if(kv.Value.Item2 != null) {
                    _curSlotIndex = kv.Key;
                    break;
                }
            }

            if (guildPveData.TryGetValue(_curSlotIndex, out var value) && value.Item2 != null) {
                _relicConfBtnRed.SetParam(-1, value.Item2.Id);
            }
        }

        public void UpdateView(IReadOnlyDictionary<int, (RoleClanPveDragonSlot, IElementDragonModel)> dic = null, IReadOnlyDictionary<int, IReadOnlyList<IRelicPosModel>> relicPosDic = null) {
            if(dic != null) {
                _guildPveData = dic;
            }
            if(relicPosDic != null) {
                _relicPosDic = relicPosDic;
            }
            
            if(_guildPveData != null) {
                _uIScrollRect.SetElementAmount(_guildPveData.Count);
            }

            if (_selectRelicPosList != null) {
                _uISlectRelicScrollRect.SetElementAmount(_selectRelicPosList.Count);
            }

            if (_guildPveData.TryGetValue(_curSlotIndex, out var value)) {
                _selectDragon = value;
                var working = _selectDragon.Item1.Working != null && _selectDragon.Item1.Working.PointId != 0 ? true : false;
                _workingBtn.gameObject.SetActive(working);
                if (working) {
                    var workingData = _selectDragon.Item1.Working;
                    var workingDone = GuildDataManager.Instance.GetCloolectItemIsPass(workingData.MapId, workingData.AreaId, workingData.PointId);
                    _workingBtnText.SetText(workingDone ? LocalizationManager.GetTranslation("Collect") : LocalizationManager.GetTranslation("ClanPveCallback"));
                }
            }
            
            _clanPveEnergyPanel.UpdateView();
        }

        private void OnCreateItemsComplete() {
            var element = _uIScrollRect.GetElemenet(_curSlotIndex - 1);
            if(element != null && _guildPveData != null && _guildPveData.TryGetValue(_curSlotIndex, out var data)) {
                OnClickItem(element);
            }
        }

        private void OnItemVisible(UIScrollElement item) {
            int index = item.m_index + 1;
            var dragonItem = (item as UIGuildPveDragonMainItem);
            if (_guildPveData.TryGetValue(index, out var value)) {
                dragonItem?.SetData(index, value, _dragonEnergyLimit, _activeStar, _emptyStar, OnClickItem);
            }
        }

        private void OnClickItem(UIScrollElement item) {
            if(_clickAction != null) {
                int index = item.m_index + 1;
                if(_guildPveData.TryGetValue(index, out var data)) {
                    _clickAction.Invoke(data.Item2, item.m_index); //列表的Index
                    if (data.Item2 != null) {
                        var working = data.Item1.Working != null && data.Item1.Working.PointId != 0 ? true : false;
                        _workingBtn.gameObject.SetActive(working);
                        if (working) {
                            var workingData = data.Item1.Working;
                            var workingDone = GuildDataManager.Instance.GetCloolectItemIsPass(workingData.MapId, workingData.AreaId, workingData.PointId);
                            _workingBtnText.SetText(workingDone ? LocalizationManager.GetTranslation("Collect") : LocalizationManager.GetTranslation("ClanPveCallback"));
                        }

                        _imgSelect.transform.SetParent(item.gameObject.transform);
                        _imgSelect.transform.localPosition = Vector3.zero;
                        _imgSelect.transform.SetAsLastSibling();

                        _selectDragon = data;
                        _curSlotIndex = index;
                        if (_guildPveData.TryGetValue(_curSlotIndex, out var value) && value.Item2 != null) {
                            _relicConfBtnRed.SetParam(-1, value.Item2.Id);
                        }
                    }
                    if(_relicPosDic.TryGetValue(index, out var list)) {
                        _selectRelicPosList = list;
                        if (_selectRelicPosList != null) {
                            _uISlectRelicScrollRect.SetElementAmount(_selectRelicPosList.Count);
                        }
                    }
                }
            }
        }

        private void OnSelectRelicItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var relicItem = (item as UISnowSurvivalRelicItem);
            if (_selectRelicPosList != null) {
                var posModel = _selectRelicPosList[index];
                int id = posModel.RelicModel != null ? posModel.RelicModel.ID : 0;
                int realRelicId = posModel.RelicModel != null ? posModel.RelicModel.RelicID : 0;
                relicItem?.SetData(id, realRelicId, posModel.Unlock, posModel.RelicModel != null ? posModel.RelicModel.Quality : 0, posModel.FramePath, posModel.LockTip, posModel.RelicConfig, ERedPointId.GuildPveEmptyRelic);
                relicItem?.SetRedpoint(posModel.Position, _curSlotIndex);
                relicItem?.SetPointUpAction(OnClickSelectRelicItem);
            }
            else {
                relicItem?.ClearInfo();
            }
        }

        private void OnClickSelectRelicItem(int id) {
            if(id == 0) {
                OnClickRelicEditBtn();
            }
            else {
                if(_relicItemClickAction != null) {
                    foreach (var item in _selectRelicPosList) {
                        if(item.RelicModel != null && item.RelicModel.ID == id) {
                            _relicItemClickAction.Invoke(item.RelicModel);
                        }
                    }
                }
            }
        }
    }
}
