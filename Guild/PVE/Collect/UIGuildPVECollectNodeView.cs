using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVECollectNodeView : UIViewBase
    {
        public interface IViewEvent : IViewEventBase
        {
            void OnRewardClick(RectTransform root);
            void OnShowClick(int order);
            void OnBuffClick(RectTransform root);
        }

        [SerializeField] UIButton _returnBtn;

        [SerializeField] Text _titleDescTxt;
        [SerializeField] Text _titleTipsTxt;
        [SerializeField] UIButton _buffBtn;

        [SerializeField] GameObject _chestObj;
        [SerializeField] Text _chestDescTxt;
        [SerializeField] GameObject _chestRedDot;
        [SerializeField] UIButton _chestRewardBtn;
        [SerializeField] Text _chestProgressTxt;
        [SerializeField] Slider _chestProgressSld;

        [SerializeField] Image _contentBackImg;

        [SerializeField] UIScrollRect _singleRect;
        [SerializeField] UIScrollRect _multipleRect;

        [SerializeField] [VarArray(2)] List<int> _singleHide;
        [SerializeField] int _singleCount;
        [SerializeField] int _multipleCount;

        private ClanPveAreaModel _areaModel;

        private readonly List<UIGuildPVECollectNodeItem.UIGuildPVECollectNodeData> _nodeItem =
            new List<UIGuildPVECollectNodeItem.UIGuildPVECollectNodeData>();

        protected override void OnInit()
        {
            base.OnInit();

            _returnBtn?.Setup(_controller.OnCloseHandler);

            var chestRect = _chestRewardBtn?.gameObject.transform as RectTransform;
            _chestRewardBtn?.Setup(() => { (_controller as IViewEvent)?.OnRewardClick(chestRect); });

            var buffRect = _buffBtn?.gameObject.transform as RectTransform;
            _buffBtn?.Setup(() => { (_controller as IViewEvent)?.OnBuffClick(buffRect); });

            if (_singleRect != null)
            {
                _singleRect.Initialize(_controller);
                _singleRect.onItemVisiable = OnNodeItemVisiable;
            }

            if (_multipleRect != null)
            {
                _multipleRect.Initialize(_controller);
                _multipleRect.onItemVisiable = OnNodeItemVisiable;
            }
        }

        protected override void OnOpen(UIParam param)
        {
            base.OnOpen(param);

            if (param is UIParam<ClanPveAreaModel> data && data.Value != null)
            {
                _areaModel = data.Value;
            }

            RefreshPanel();
        }

        public void RefreshPanel()
        {
            OnTitleRefresh();
            OnTaskRefresh();
            OnSingleRefresh();
            OnMultipleRefresh();
        }

        private void OnTitleRefresh()
        {
            if (_areaModel == null)
            {
                return;
            }
            
            var table = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (table == null)
            {
                return;
            }

            _titleDescTxt?.SetText(LocalizationManager.GetTranslation(table.TitleDesc));
            _titleDescTxt?.gameObject.SetActive(!string.IsNullOrEmpty(table.TitleDesc));
            _titleTipsTxt?.SetText(LocalizationManager.GetTranslation(table.SubTitleDesc));
            _titleTipsTxt?.gameObject.SetActive(!string.IsNullOrEmpty(table.SubTitleDesc));
            _contentBackImg?.SetSprite(table.BackPath);

            var groupModel = GuildDataManager.GetInstance().MyGuild?.ClanPveModel?.GetMyPveGroupModel();
            if (groupModel?.OgnData?.BuffPoint != null)
            {
                var mapId = groupModel.OgnData.BuffPoint.MapId;
                var areaId = groupModel.OgnData.BuffPoint.AreaId;
                
                _buffBtn?.gameObject.SetActive(mapId == _areaModel.MapId && areaId == _areaModel.AreaId);
            }
            else
            {
                _buffBtn?.gameObject.SetActive(false);
            }
        }

        private void OnTaskRefresh()
        {
            if (_areaModel == null || _areaModel.GetCollectPlotMaxCount() != (_singleCount - _singleHide.Count))
            {
                _chestObj?.SetActive(false);
                return;
            }

            _chestObj?.SetActive(true);

            var table = TableManager.GetInstance().GetTableItem<ClanPve_Collect>(_areaModel.ContentId);
            if (table == null)
            {
                return;
            }

            var max = table.AwardsCount;
            var value = _areaModel.GetCollectItemDoneCount();

            _chestDescTxt.SetText(ExtensionLocalizationString.FormatKey("TimemirrorDesc", max));
            _chestProgressTxt.SetText($"{value}/{max}");
            _chestProgressSld.minValue = 0;
            _chestProgressSld.maxValue = max;
            _chestProgressSld.value = value;

            var playerTask = TaskDataManager.Instance.GetTask(table.FinalAwardsPersonalTask);
            _chestRedDot?.gameObject.SetActive(playerTask?.Status == ETaskStatus.Done);
        }

        private void OnSingleRefresh()
        {
            if (_areaModel == null || _areaModel.GetCollectPlotMaxCount() != (_singleCount - _singleHide.Count))
            {
                _singleRect?.gameObject.SetActive(false);
                return;
            }

            _singleRect?.gameObject.SetActive(true);
            
            _nodeItem.Clear();
            for (var i = 0; i < _singleCount; i++)
            {
                var order = i + 1;
                var isHide = false;
                foreach (var hideItem in _singleHide)
                {
                    if (hideItem == i)
                    {
                        isHide = true;
                    }

                    if (hideItem < i)
                    {
                        order--;
                    }
                }
                
                if (!_areaModel.GetCollectItemTable(order, out var table))
                {
                    continue;
                }
                
                var item = new UIGuildPVECollectNodeItem.UIGuildPVECollectNodeData()
                {
                    ItemColor = table.ItemColor,
                    ItemIcon = table.ItemIcon,
                    isHide = isHide,
                    
                    areaModel = _areaModel,
                    nodeId = order,
                    clickAction = OnNodeItemClick,
                };
            
                _nodeItem.Add(item);
            }

            _singleRect.SetElementAmount(_singleCount);
        }

        private void OnMultipleRefresh()
        {
            if (_areaModel == null || _areaModel.GetCollectPlotMaxCount() != _multipleCount)
            {
                _multipleRect?.gameObject.SetActive(false);
                return;
            }

            _multipleRect?.gameObject.SetActive(true);
            
            _nodeItem.Clear();
            for (var i = 0; i < _multipleCount; i++)
            {
                var order = i + 1;
                
                if (!_areaModel.GetCollectItemTable(order, out var table))
                {
                    continue;
                }
                
                var item = new UIGuildPVECollectNodeItem.UIGuildPVECollectNodeData()
                {
                    ItemColor = table.ItemColor,
                    ItemIcon = table.ItemIcon,
                    isHide = false,
                    
                    areaModel = _areaModel,
                    nodeId = order,
                    clickAction = OnNodeItemClick,
                };
            
                _nodeItem.Add(item);
            }

            _multipleRect.SetElementAmount(_multipleCount);
        }

        private void OnNodeItemVisiable(UIScrollElement item)
        {
            if (!(item is UIGuildPVECollectNodeItem nodeItem))
            {
                return;
            }
            
            if (item.m_index < 0 || item.m_index >= _nodeItem.Count)
            {
                return;
            }
            
            nodeItem.SetData(_nodeItem[item.m_index]);
        }

        private void OnNodeItemClick(int order)
        {
            if (_areaModel == null)
            {
                return;
            }

            (_controller as IViewEvent)?.OnShowClick(order);
        }
    }
}