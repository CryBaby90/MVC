using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.ILRunTime_Project.Widgets;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVEEventShowView : UIPopWindow
    {
        public interface IViewEvent : IViewEventBase
        {
            void OnShowClick();
        }

        [SerializeField] UIButton _returnBtn;
        [SerializeField] UIButton _showBtn;

        [SerializeField] Text _titleTxt;
        [SerializeField] UIBindScript _uIScrollRect;
        [SerializeField] [VarArray(2)] List<string> _itemPath;
        [SerializeField] [VarArray(2)] List<Vector2> _itemVect;

        private ClanPveAreaModel _areaModel;
        private int _eventId;

        private readonly UIScrollVarietyRect _itemRect = new UIScrollVarietyRect();
        private readonly List<Vector2> _tempVct = new List<Vector2>();
        private readonly List<int> _tempInt = new List<int>();
        private readonly List<CardModel> _treasureItem = new List<CardModel>();
        private readonly List<ElementDragonModel> _dragonItem = new List<ElementDragonModel>();
        private int _selectIndex = -1;

        protected override void OnOpen(UIParam param)
        {
            base.OnOpen(param);

            _returnBtn?.Setup(_controller.OnCloseHandler);
            _showBtn?.Setup(OnShowBtnClick);

            if (_uIScrollRect != null)
            {
                _itemRect.SetBindScript(_uIScrollRect);
                _itemRect.onItemVisiable = OnNodeItemVisiable;
                _itemRect.InitialLizeWithExternalElement(_itemPath, _controller);
            }

            if (param is UIParam<ClanPveAreaModel, int> data && data.Value1 != null)
            {
                _areaModel = data.Value1;
                _eventId = data.Value2;
            }

            RefreshPanel();
        }

        public void RefreshPanel()
        {
            if (_areaModel == null)
            {
                return;
            }

            var eventTable = TableManager.GetInstance().GetTableItem<ClanPve_EventTask>(_eventId);
            if (eventTable == null)
            {
                return;
            }

            if (eventTable.Condition.Length <= 0 || eventTable.Condition[0].Length < 2)
            {
                return;
            }

            var conditionId = eventTable.Condition[0][0];
            var conditionTable = TableManager.GetInstance().GetTableItem<Condition_Condition>(conditionId);
            if (conditionTable == null)
            {
                return;
            }

            OnTreasureRefresh(conditionTable);
            OnDragonRefresh(conditionTable);
        }

        private void OnTreasureRefresh(Condition_Condition table)
        {
            if (_areaModel == null)
            {
                return;
            }

            _treasureItem.Clear();

            var cardList = CardSystemDataManagerNew.GetInstance().GetAfterSortingAllCards();
            if (cardList != null && table.Params.Length >= 2)
            {
                var params1 = table.Params[0];
                var params2 = table.Params[1];

                if (table.StatType == EConditionParamterType.CardStarRelicOwn)
                {
                    foreach (var card in cardList)
                    {
                        if (!card.IsWholeCard || !card.IsActivated)
                        {
                            continue;
                        }
                        
                        var starEnough = false;
                        foreach (var target in params1)
                        {
                            if (card.Star >= target)
                            {
                                starEnough = true;
                                break;
                            }
                        }

                        if (!starEnough)
                        {
                            continue;
                        }

                        var campEnough = false;
                        foreach (var target in params2)
                        {
                            if ((int)card.ElementType == target)
                            {
                                campEnough = true;
                                break;
                            }
                        }

                        if (!campEnough)
                        {
                            continue;
                        }

                        _treasureItem.Add(card);
                    }
                }

                if (table.StatType == EConditionParamterType.CardStarIDOwn)
                {
                    foreach (var card in cardList)
                    {
                        var starEnough = false;
                        foreach (var target in params1)
                        {
                            if (card.Star >= target)
                            {
                                starEnough = true;
                                break;
                            }
                        }

                        if (!starEnough)
                        {
                            continue;
                        }
                        
                        var idEnough = false;
                        foreach (var target in params2)
                        {
                            if (card.Id == target)
                            {
                                idEnough = true;
                                break;
                            }
                        }

                        if (!idEnough)
                        {
                            continue;
                        }

                        _treasureItem.Add(card);
                    }
                }
            }

            if (_treasureItem.Count == 0)
            {
                return;
            }

            _tempInt.Clear();
            _tempVct.Clear();
            foreach (var _ in _treasureItem)
            {
                _tempInt.Add(1);
                _tempVct.Add(_itemVect[1]);
            }

            _titleTxt.SetText(LocalizationManager.GetTranslation("ClanPveEligibleCard"));
            _itemRect.SetElementAmount(_tempVct, _tempInt);
        }

        private void OnDragonRefresh(Condition_Condition table)
        {
            if (_areaModel == null)
            {
                return;
            }

            _dragonItem.Clear();

            var dragonList = ElementDragonDataManager.GetInstance().GetUnlockedDragonModelList();
            if (dragonList != null && table.Params.Length >= 2)
            {
                var params1 = table.Params[0];
                var params2 = table.Params[1];

                if (table.StatType == EConditionParamterType.DragonLevelElementOwn)
                {
                    foreach (var dragon in dragonList)
                    {
                        var lvEnough = false;
                        foreach (var t in params1)
                        {
                            if (dragon.Level >= t)
                            {
                                lvEnough = true;
                                break;
                            }
                        }

                        if (!lvEnough)
                        {
                            continue;
                        }

                        var elementEnough = false;
                        foreach (var t in params2)
                        {
                            if ((int)dragon.ElementType == t)
                            {
                                elementEnough = true;
                                break;
                            }
                        }

                        if (!elementEnough)
                        {
                            continue;
                        }

                        _dragonItem.Add(dragon);
                    }
                }

                if (table.StatType == EConditionParamterType.DragonStarElementOwn)
                {
                    foreach (var dragon in dragonList)
                    {
                        var starEnough = false;
                        foreach (var t in params1)
                        {
                            if (dragon.Star >= t)
                            {
                                starEnough = true;
                                break;
                            }
                        }

                        if (!starEnough)
                        {
                            continue;
                        }

                        var elementEnough = false;
                        foreach (var t in params2)
                        {
                            if ((int)dragon.ElementType == t)
                            {
                                elementEnough = true;
                                break;
                            }
                        }

                        if (!elementEnough)
                        {
                            continue;
                        }

                        _dragonItem.Add(dragon);
                    }
                }

                if (table.StatType == EConditionParamterType.DragonStarIDOwn)
                {
                    foreach (var dragon in dragonList)
                    {
                        var starEnough = false;
                        foreach (var t in params1)
                        {
                            if (dragon.Star >= t)
                            {
                                starEnough = true;
                                break;
                            }
                        }

                        if (!starEnough)
                        {
                            continue;
                        }

                        var idEnough = false;
                        foreach (var t in params2)
                        {
                            if (dragon.Id == t)
                            {
                                idEnough = true;
                                break;
                            }
                        }

                        if (!idEnough)
                        {
                            continue;
                        }

                        _dragonItem.Add(dragon);
                    }
                }
            }

            if (_dragonItem.Count == 0)
            {
                return;
            }

            _tempInt.Clear();
            _tempVct.Clear();
            foreach (var _ in _dragonItem)
            {
                _tempInt.Add(0);
                _tempVct.Add(_itemVect[0]);
            }

            _titleTxt.SetText(LocalizationManager.GetTranslation("ClanPveEligibleDragon"));
            _itemRect.SetElementAmount(_tempVct, _tempInt);
        }

        private void OnNodeItemVisiable(UIScrollElement item)
        {
            if (item is UIGuildPVEEventShowTreasure treasureItem)
            {
                if (item.m_index < 0 || item.m_index >= _treasureItem.Count)
                {
                    return;
                }

                treasureItem.SetData(_treasureItem[item.m_index], _selectIndex, OnNodeItemClick);
            }

            if (item is UIGuildPVEEventShowDragon dargonItem)
            {
                if (item.m_index < 0 || item.m_index >= _dragonItem.Count)
                {
                    return;
                }

                dargonItem.SetData(_dragonItem[item.m_index], _selectIndex, OnNodeItemClick);
            }
        }

        private void OnNodeItemClick(int eventIndex)
        {
            _selectIndex = eventIndex;
            _itemRect.SetElementAmount(_tempVct, _tempInt);
        }

        private void OnShowBtnClick()
        {
            if (_selectIndex == -1)
            {
                LogPanel.Log(LocalizationManager.GetTranslation("ClanPvePleaseChoose"));
                return;
            }

            (_controller as IViewEvent)?.OnShowClick();
        }
    }
}