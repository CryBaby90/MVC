using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csp;
using Datap;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVECollectTeamView : UIPopWindow
    {
        public interface IViewEvent : IViewEventBase
        {
            void OnTeamBuffClick(RectTransform rect);
            void OnDispatchClick(List<IElementDragonModel> dragonList);
            void OnRecallClick();
            void OnClaimClick();
            void OnSlotClick();
        }

        [SerializeField] UIButton _returnBtn;
        [SerializeField] Text _titleTxt;

        [SerializeField] Text _arwardTipsTxt;
        [SerializeField] GameObject _arwardNoneObj;
        [SerializeField] Image _awardAttrImg;
        [SerializeField] UIButton _awardTeamBtn;
        [SerializeField] UIButton _awardInspireBtn;

        [SerializeField] UIScrollRect _awardItemScroll;

        [SerializeField] Text _dragonMainTipsTxt;
        [SerializeField] Text _dragonSubTipsTxt;
        [SerializeField] Text _dragonLastTipsTxt;
        [SerializeField] GameObject _dragonPowerObj;
        [SerializeField] GameObject _dragonWorkObj;
        [SerializeField] UIScrollRect _dragonItemScroll;

        [SerializeField] GameObject _teamObj;
        [SerializeField] Text _teamMainTipsTxt;
        [SerializeField] Text _teamSubTipsTxt;
        [SerializeField] UIScrollRect _teamItemScroll;

        [SerializeField] Text _menuRemainTxt;
        [SerializeField] UIButton _menuDispatchBtn;
        [SerializeField] UIButton _menuRecallBtn;
        [SerializeField] UIButton _menuClaimBtn;

        private ClanPveAreaModel _areaModel;
        private int _plotId;

        private readonly List<(IPropModel, string)> _awardItem = new List<(IPropModel, string)>();
        private readonly List<IElementDragonModel> _dispatchItem = new List<IElementDragonModel>();
        private readonly List<RoleClanPveDragonSlot> _teamItem = new List<RoleClanPveDragonSlot>();

        private readonly List<UIGuildPVECollectNodeItem.UIGuildPVECollectNodeData> _nodeItem =
            new List<UIGuildPVECollectNodeItem.UIGuildPVECollectNodeData>();


        protected override void OnInit()
        {
            base.OnInit();

            _returnBtn?.Setup(_controller.OnCloseHandler);

            var awardTeamRoot = _awardTeamBtn.gameObject.transform as RectTransform;
            _awardTeamBtn?.Setup(() => (_controller as IViewEvent).OnTeamBuffClick(awardTeamRoot));

            if (_awardItemScroll != null)
            {
                _awardItemScroll.Initialize(_controller);
                _awardItemScroll.onItemVisiable = OnAwardItemVisiable;
            }

            if (_dragonItemScroll != null)
            {
                _dragonItemScroll.Initialize(_controller);
                _dragonItemScroll.onItemVisiable = OnDragonItemVisiable;
            }

            if (_teamItemScroll != null)
            {
                _teamItemScroll.Initialize(_controller);
                _teamItemScroll.onItemVisiable = OnTeamItemVisiable;
            }

            _menuDispatchBtn?.Setup(() => (_controller as IViewEvent).OnDispatchClick(_dispatchItem));
            _menuRecallBtn?.Setup((_controller as IViewEvent).OnRecallClick);
            _menuClaimBtn?.Setup((_controller as IViewEvent).OnClaimClick);
        }

        protected override void OnOpen(UIParam param)
        {
            base.OnOpen(param);

            if (param is UIParam<ClanPveAreaModel, int> data && data.Value1 != null)
            {
                _areaModel = data.Value1;
                _plotId = data.Value2;
            }

            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (collectTable != null)
            {
                for (var i = 0; i < collectTable.CollectDragonCount; i++)
                {
                    _dispatchItem.Add(null);
                }
            }

            RefreshPanel();
        }

        public void RefreshPanel()
        {
            OnTeamRefresh();

            OnTitleRefresh();
            OnDragonRefresh();
            OnAwardRefresh();
            OnMenuRefresh();
        }

        private void OnTitleRefresh()
        {
            if (_areaModel == null || !_areaModel.GetCollectItemTable(_plotId, out var itemTable))
            {
                return;
            }

            string titleKey = null;

            if (!_areaModel.GetCollectPointModel(_plotId, out var plotModel))
            {
                titleKey = "ClanPvePleaseEditYourTeam";
            }
            else if (plotModel.GetWorkPass() >= itemTable.Dura)
            {
                titleKey = "CollectFinish";
            }
            else
            {
                titleKey = "ClanPveCollectOrder";
            }

            _titleTxt?.SetText(LocalizationManager.GetTranslation(titleKey));
        }

        private void OnAwardRefresh()
        {
            if (_areaModel == null || !_areaModel.GetCollectItemTable(_plotId, out var itemTable))
            {
                return;
            }

            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (collectTable == null)
            {
                return;
            }

            var awardRate = 1f;

            var clanPveModel = GuildDataManager.GetInstance().MyGuild?.ClanPveModel;
            var clanTeamBuff = clanPveModel?.GetMyPveGroupModel()?.OgnData?.BuffPoint;
            if (clanTeamBuff?.AreaId == _areaModel.AreaId && clanTeamBuff.MapId == _areaModel.MapId)
            {
                awardRate += clanPveModel.CollectGroupAddition / 1000f;
                _awardTeamBtn?.gameObject.SetActive(true);
            }
            else
            {
                _awardTeamBtn?.gameObject.SetActive(false);
            }

            int[] inspireItem = null;
            float inspireRate = 0;
            var inspireTime = GuildDataManager.Instance.MyGuild.PveInspireOffTime;
            if (inspireTime > 0 && inspireTime >= TimeManager.Instance.GetServerTimeSeconds())
            {
                var buffId = GuildDataManager.Instance.GetCurPveInspireConfig()?.Buff ?? 0;
                var buffTable = TableManager.GetInstance().GetTableItem<ClanPve_Buff>(buffId);
                if (buffTable != null && buffTable.BuffParam.Length >= 2)
                {
                    foreach (var item in buffTable.BuffParam[0])
                    {
                        if (item == (int)CSEnmClanItemChangeScene.ClanItemChangeSceneGainCollectOnce)
                        {
                            inspireItem = buffTable.BuffParam[1];

                            switch (buffTable.ValueUnit)
                            {
                                case EValueUnit.ValueUnitAbs:
                                    inspireRate = buffTable.Value;
                                    break;
                                case EValueUnit.ValueUnitPermillage:
                                    inspireRate = buffTable.Value / 1000f;
                                    break;
                            }

                            break;
                        }
                    }
                }

                _awardInspireBtn?.SetActive(true);
            }
            else
            {
                _awardInspireBtn?.SetActive(false);
            }

            var isEnoughDragon = _areaModel.GetCollectDragonAddition(out var elementInt, out var sectInt);
            if (!isEnoughDragon)
            {
                _awardAttrImg?.gameObject.SetActive(false);
            }
            else
            {
                var isShow = false;

                if (elementInt != default)
                {
                    foreach (var dragon in _dispatchItem)
                    {
                        if (dragon == null || (int)dragon.ElementType != elementInt)
                        {
                            continue;
                        }

                        if (!isShow)
                        {
                            isShow = true;
                        }

                        awardRate += _areaModel.GetCollectDragonAddRate((int)dragon.Quality, dragon.Star);
                    }
                }

                if (sectInt != default)
                {
                    foreach (var dragon in _dispatchItem)
                    {
                        if (dragon == null || (int)dragon.RelicSect != sectInt)
                        {
                            continue;
                        }

                        if (!isShow)
                        {
                            isShow = true;
                        }

                        awardRate += _areaModel.GetCollectDragonAddRate((int)dragon.Quality, dragon.Star);
                    }
                }

                if (elementInt != default && isShow)
                {
                    var path = Utility.GameUtility.Item.GetRelicElementIconPath(elementInt);
                    _awardAttrImg.SetSprite(path);
                }

                if (sectInt != default && isShow)
                {
                    var path = Utility.GameUtility.Item.GetRelicIconPath(sectInt);
                    _awardAttrImg.SetSprite(path);
                }

                _awardAttrImg?.gameObject.SetActive(isShow);
            }

            var awardTimer = 0;
            if (!_areaModel.GetCollectPointModel(_plotId, out var plotModel) || plotModel.Collector == null)
            {
                _arwardTipsTxt?.SetText(LocalizationManager.GetTranslation("ClanPveCollectCanHave"));
                awardTimer = itemTable.Dura - (plotModel?.TimePass ?? 0);
            }
            else
            {
                _arwardTipsTxt?.SetText(LocalizationManager.GetTranslation("ClanPveReward"));

                var workPass = plotModel.GetWorkPass();
                if (workPass >= itemTable.Dura)
                {
                    awardTimer = itemTable.Dura - plotModel.TimePass;
                }
                else
                {
                    awardTimer = workPass - plotModel.TimePass;
                }
            }

            _awardItem.Clear();
            SetAward(itemTable.PointClanAwards, LocalizationManager.GetTranslation("ClanOwn"));
            SetAward(itemTable.PointPersonalAwards, null);

            void SetAward(int[][] rewards, string tips)
            {
                foreach (var item in rewards)
                {
                    if (item.Length < 2)
                    {
                        continue;
                    }

                    var id = item[0];
                    var num = item[1];

                    var isInspire = false;
                    if (inspireItem != null)
                    {
                        foreach (var inspireId in inspireItem)
                        {
                            if (inspireId == id)
                            {
                                isInspire = true;
                                break;
                            }
                        }
                    }

                    if (!isInspire)
                    {
                        num = Mathf.FloorToInt(num * awardTimer * awardRate);
                    }
                    else
                    {
                        num = Mathf.FloorToInt(Mathf.FloorToInt(num * awardTimer * awardRate) * (1 + inspireRate));
                    }

                    if (num == 0)
                    {
                        continue;
                    }

                    _awardItem.Add((new PropModel(id, num), tips));
                }
            }

            _awardItemScroll.SetElementAmount(_awardItem.Count);
            _arwardNoneObj?.SetActive(_awardItem.Count == 0);
        }

        private void OnAwardItemVisiable(UIScrollElement item)
        {
            if (!(item is ComProp propItem))
            {
                return;
            }

            if (item.m_index < 0 || item.m_index >= _awardItem.Count)
            {
                return;
            }

            propItem.RefreshData(_awardItem[item.m_index].Item1);

            var propTips = _awardItem[item.m_index].Item2;
            var tipsObj = propItem.gameObject.transform.Find("Tips");
            if (string.IsNullOrEmpty(propTips))
            {
                tipsObj?.gameObject.SetActive(false);
            }
            else
            {
                tipsObj?.gameObject.SetActive(true);
                propItem.gameObject.transform.Find("Tips/Text")?.GetComponent<Text>()?.SetText(propTips);
            }
        }

        private void OnDragonRefresh()
        {
            if (_areaModel == null || !_areaModel.GetCollectItemTable(_plotId, out var itemTable))
            {
                return;
            }

            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (collectTable == null)
            {
                return;
            }

            if (_areaModel.GetCollectPointModel(_plotId, out var plotModel) && plotModel.Collector != null)
            {
                if ((long)plotModel.Collector.Uid != PlayerDataManager.GetInstance().UID)
                {
                    return;
                }

                _dragonSubTipsTxt?.gameObject.SetActive(false);
                _dragonLastTipsTxt?.gameObject.SetActive(false);
                _dragonPowerObj?.SetActive(false);

                if (plotModel.GetWorkPass() >= itemTable.Dura)
                {
                    _dragonWorkObj.SetActive(false);
                    _dragonMainTipsTxt.SetText(LocalizationManager.GetTranslation("ClanPveCollectDone"));
                }
                else
                {
                    _dragonWorkObj.SetActive(true);
                    _dragonMainTipsTxt.SetText(LocalizationManager.GetTranslation("ClanPvecollecting"));
                }

                for (var i = 0; i < collectTable.CollectDragonCount; i++)
                {
                    if (i >= plotModel.DragonList.Count)
                    {
                        _dispatchItem[i] = null;
                    }
                    else
                    {
                        var dragonId = plotModel.DragonList[i];
                        _dispatchItem[i] = ElementDragonDataManager.GetInstance().GetDragon(dragonId);
                    }
                }
            }
            else
            {
                _dragonMainTipsTxt.SetText(LocalizationManager.GetTranslation("ClanPveCollectSpot"));
                _dragonSubTipsTxt?.gameObject.SetActive(true);
                _dragonLastTipsTxt?.gameObject.SetActive(true);
                _dragonSubTipsTxt.SetText(LocalizationManager.GetTranslation("ClanPveEveryDragonCost"));
                _dragonLastTipsTxt.SetText(collectTable.CollectCost.ToString());
                _dragonWorkObj.SetActive(false);
                _dragonPowerObj?.SetActive(true);
            }

            _dragonItemScroll?.SetElementAmount(_dispatchItem.Count);
        }

        private void OnDragonItemVisiable(UIScrollElement item)
        {
            if (!(item is UIAirspaceTeamItem dragonItem))
            {
                return;
            }

            if (item.m_index < 0 || item.m_index >= _dispatchItem.Count)
            {
                return;
            }

            dragonItem.SetData(_dispatchItem[item.m_index]);
        }

        private void OnTeamRefresh()
        {
            if (_areaModel == null || !_areaModel.GetCollectItemTable(_plotId, out var itemTable))
            {
                return;
            }

            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (collectTable == null)
            {
                return;
            }

            if (_areaModel.GetCollectPointModel(_plotId, out var plotModel) && plotModel.Collector != null)
            {
                _teamObj?.SetActive(false);
                return;
            }

            _teamObj?.SetActive(true);

            _teamMainTipsTxt.SetText(LocalizationManager.GetTranslation("ClanPvePleaseSelectCollectDragon"));

            if (!_areaModel.GetCollectDragonAddition(out var elementInt, out var sectInt))
            {
                _teamSubTipsTxt.gameObject.transform.parent.gameObject.SetActive(false);
            }
            else
            {
                _teamSubTipsTxt.gameObject.transform.parent.gameObject.SetActive(true);

                string type = null;

                if (elementInt != default)
                {
                    type = Utility.GameUtility.Item.GetElementName((CardElementType)elementInt);
                }

                if (sectInt != default)
                {
                    type = Utility.GameUtility.Item.GetRelicCategoryName((ERelicCategory)sectInt);
                }

                var desc = $"<color=#C6810C>{type}</color>";
                var value = ExtensionLocalizationString.FormatKey("ClanPveUseXElementhaveBuff", desc);
                _teamSubTipsTxt.SetText(value);
            }

            _teamItem.Clear();
            _teamItem.AddRange(GuildDataManager.GetInstance().GetClanPveDragonSlots());

            var teamCount = GuildDataManager.GetInstance().MyGuild.ClanPveModel?.DragonListCount ?? 0;
            for (var i = 0; i < teamCount; i++)
            {
                if (i >= _teamItem.Count)
                {
                    _teamItem.Add(null);
                }
            }

            for (var i = 0; i < _dispatchItem.Count; i++)
            {
                var dragonItem = _dispatchItem[i];
                if (dragonItem == null)
                {
                    continue;
                }

                var isFind = false;
                foreach (var teamItem in _teamItem)
                {
                    if (dragonItem.Id == teamItem.DragonId)
                    {
                        isFind = true;
                        break;
                    }
                }

                if (!isFind)
                {
                    _dispatchItem[i] = null;
                }
            }


            _teamItemScroll.SetElementAmount(_teamItem?.Count ?? default);
        }

        private void OnTeamItemVisiable(UIScrollElement item)
        {
            if (!(item is UIGuildPveDragonItem dragonItem))
            {
                return;
            }

            if (item.m_index < 0 || item.m_index >= _teamItem.Count)
            {
                return;
            }

            var soltModel = _teamItem[item.m_index];

            dragonItem.SetData(soltModel);
            dragonItem.SetAction(OnTeamItemClick);

            if (soltModel == null)
            {
                return;
            }

            var isSelect = false;
            foreach (var dragonModel in _dispatchItem)
            {
                if (dragonModel == null)
                {
                    continue;
                }

                if (dragonModel.Id == soltModel.DragonId)
                {
                    isSelect = true;
                    break;
                }
            }

            dragonItem.Select(isSelect);

            if (!_areaModel.GetCollectDragonAddition(out var element, out var sect))
            {
                dragonItem.ShowRec(false);
            }
            else
            {
                var dragonModel = ElementDragonDataManager.Instance.GetDragon(soltModel.DragonId);
                if (dragonModel == null)
                {
                    dragonItem.ShowRec(false);
                }
                else
                {
                    var isShow = (element != 0 && (int)dragonModel.ElementType == element) ||
                                 (sect != 0 && (int)dragonModel.RelicSect == sect);
                    dragonItem.ShowRec(isShow);
                }
            }

            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (collectTable != null)
            {
                var num = soltModel.Energy;
                var isRed = num < collectTable.CollectCost;
                var value = Utility.GameUtility.GetRichText(isRed ? "FF0000" : "FFFFFF", num.ToString());
                var max = GuildDataManager.Instance.MyGuild?.ClanPveModel?.DrgonEnergyLimit ?? 0;
                dragonItem.UpdateEnergy($"{value}/{max}");
            }
        }

        private void OnTeamItemClick(RoleClanPveDragonSlot dragonSlot, UIGuildPveDragonItem _)
        {
            if (_areaModel == null)
            {
                return;
            }

            if (dragonSlot == null || dragonSlot.DragonId == default)
            {
                (_controller as IViewEvent).OnSlotClick();
                return;
            }

            if (dragonSlot.Working?.Scene == ClanPveDragonScene.KClanPveDragonSceneCollect)
            {
                LogPanel.Log(LocalizationManager.GetTranslation("ClanPveDragonCollecting"));
                return;
            }

            var collectTable = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (collectTable == null)
            {
                return;
            }

            if (dragonSlot.Energy < collectTable.CollectCost)
            {
                UIManager.Instance.OpenUI<UIGuildPveDragonAddEnergyPanelController>();
                return;
            }

            var dragonModel = ElementDragonDataManager.Instance.GetDragon(dragonSlot.DragonId);
            if (dragonModel == null)
            {
                return;
            }

            for (var i = 0; i < _dispatchItem.Count; i++)
            {
                if (_dispatchItem[i] != null && _dispatchItem[i].Id == dragonSlot.DragonId)
                {
                    _dispatchItem[i] = null;
                    RefreshPanel();
                    return;
                }
            }

            for (var i = 0; i < _dispatchItem.Count; i++)
            {
                if (_dispatchItem[i] == null)
                {
                    _dispatchItem[i] = dragonModel;
                    RefreshPanel();
                    return;
                }
            }

            LogPanel.Log(LocalizationManager.GetTranslation("DragonNowMax"));
        }

        private void OnMenuRefresh()
        {
            if (_areaModel == null || !_areaModel.GetCollectItemTable(_plotId, out var itemTable))
            {
                return;
            }

            var dragonCount = 0;
            foreach (var item in _dispatchItem)
            {
                if (item != null)
                {
                    dragonCount++;
                }
            }

            if (dragonCount == 0)
            {
                dragonCount = 1;
            }

            ulong timer;

            if (!_areaModel.GetCollectPointModel(_plotId, out var plotModel) || plotModel.Collector == null)
            {
                _menuDispatchBtn?.SetActive(true);
                _menuRecallBtn?.SetActive(false);
                _menuClaimBtn?.SetActive(false);
                _menuRemainTxt.gameObject.transform.parent.gameObject.SetActive(true);


                timer = (ulong)((itemTable.Dura - (plotModel?.TimePass ?? 0)) / (float)dragonCount * 60);
            }
            else
            {
                if ((long)plotModel.Collector.Uid != PlayerDataManager.GetInstance().UID)
                {
                    return;
                }

                var workPass = plotModel.GetWorkPass();

                if (workPass >= itemTable.Dura)
                {
                    _menuDispatchBtn?.SetActive(false);
                    _menuRecallBtn?.SetActive(false);
                    _menuClaimBtn?.SetActive(true);
                    _menuRemainTxt.gameObject.transform.parent.gameObject.SetActive(false);
                    return;
                }
                else
                {
                    _menuDispatchBtn?.SetActive(false);
                    _menuRecallBtn?.SetActive(true);
                    _menuClaimBtn?.SetActive(false);
                    _menuRemainTxt.gameObject.transform.parent.gameObject.SetActive(true);
                    timer = (ulong)((itemTable.Dura - workPass) / (float)dragonCount * 60);
                }
            }

            _menuRemainTxt.SetText(Utility.GameUtility.Time.GetRemainTimeDesc(timer));
        }
    }
}