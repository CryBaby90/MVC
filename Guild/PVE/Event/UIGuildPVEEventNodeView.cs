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
    public partial class UIGuildPVEEventNodeView : UIViewBase
    {
        public interface IViewEvent : IViewEventBase
        {
            void OnRewardClick(RectTransform root);
            void OnShowClick(int eventId);
        }

        [SerializeField] UIButton _returnBtn;

        [SerializeField] Text _titleDescTxt;
        [SerializeField] Text _chestDescTxt;
        [SerializeField] GameObject _chestRedDot;
        [SerializeField] UIButton _chestRewardBtn;
        [SerializeField] Text _chestProgressTxt;
        [SerializeField] Slider _chestProgressSld;

        [SerializeField] GameObject _shelfDisplayObj;
        [SerializeField] Text _shelfNameTxt;
        [SerializeField] UIHeadView _shelfHeadView;

        [SerializeField] GameObject _shelfPreviewObj;
        [SerializeField] Text _shelfPreviewTxt;
        [SerializeField] UIScrollRect _shelfRewardScroll;
        [SerializeField] Text _shelfNodeTxt;
        [SerializeField] UIButton _shelfShowBtn;

        [SerializeField] UIScrollRect _eventRect;

        private ClanPveAreaModel _areaModel;

        private readonly List<int> _eventItem = new List<int>();
        private int _eventIndex = 0;

        protected override void OnInit()
        {
            base.OnInit();

            _returnBtn?.Setup(_controller.OnCloseHandler);

            var rootRect = _chestRewardBtn?.gameObject.transform as RectTransform;
            _chestRewardBtn?.Setup(() =>
            {
                (_controller as IViewEvent)?.OnRewardClick(rootRect);
            });
            
            _shelfShowBtn?.Setup(() =>
            {
                if (_eventIndex >= 0 && _eventIndex < _eventItem.Count)
                {
                    (_controller as IViewEvent)?.OnShowClick(_eventItem[_eventIndex]);
                }
            });

            if (_eventRect != null)
            {
                _eventRect.Initialize(_controller);
                _eventRect.onItemVisiable = OnEventItemVisiable;
            }
            
            if (_shelfRewardScroll != null)
            {
                _shelfRewardScroll.Initialize(_controller);
                _shelfRewardScroll.onItemVisiable = OnRewardItemVisiable;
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
            OnTaskRefresh();
            OnEventRefresh();
            
            OnEventItemClick(_eventIndex);
        }

        private void OnTaskRefresh()
        {
            if (_areaModel == null)
            {
                return;
            }
            
            var table = TableManager.GetInstance().GetTableItem<ClanPve_Event>(_areaModel.ContentId);
            if (table == null)
            {
                return;
            }
            
            var max = table.AwardsCount;
            var value = _areaModel.GetEventDonePlayerDic().Count;
            
            _titleDescTxt.SetText(LocalizationManager.GetTranslation(table.EventDesc));
            _chestDescTxt.SetText(ExtensionLocalizationString.FormatKey("TimemirrorDesc", max));
            _chestProgressTxt.SetText($"{value}/{max}");
            _chestProgressSld.minValue = 0;
            _chestProgressSld.maxValue = max;
            _chestProgressSld.value = value;
            
            var playerTask = TaskDataManager.Instance.GetTask(table.Task);
            _chestRedDot?.gameObject.SetActive(playerTask?.Status == ETaskStatus.Done);
        }

        private void OnEventRefresh()
        {
            if (_areaModel == null)
            {
                return;
            }

            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_EventTask));
            if (tables == null)
            {
                return;
            }
            
            var condition = _areaModel.ContentId;
            _eventItem.Clear();
            
            foreach (var item in tables)
            {
                if (!(item is ClanPve_EventTask table))
                {
                    continue;
                }

                if (table.EventID != condition)
                {
                    continue;
                }

                _eventItem.Add(table.ID);
            }

            var isPlayerDone = _areaModel.IsEventTaskPlayerDone();
            
            _eventItem.Sort((x, y) =>
            {
                var xEnough = !isPlayerDone && _areaModel.GetEventTaskConditionEnough(x);
                var yEnough = !isPlayerDone && _areaModel.GetEventTaskConditionEnough(y);

                if (xEnough != yEnough)
                {
                    return yEnough.CompareTo(xEnough);
                }
                
                var xDown = _areaModel.GetEventDonePlayerDic().ContainsKey(x);
                var yDown = _areaModel.GetEventDonePlayerDic().ContainsKey(y);

                if (xDown != yDown)
                {
                    return xDown.CompareTo(yDown);
                }
                else
                {
                    return x.CompareTo(y);
                }
            });
            
            _eventRect.SetElementAmount(_eventItem.Count);
        }

        private void OnShelfRefresh(int eventIndex)
        {
            if (_areaModel == null || eventIndex < 0 || eventIndex >= _eventItem.Count)
            {
                return;
            }

            var eventId = _eventItem[eventIndex];
            var eventTable = TableManager.GetInstance().GetTableItem<ClanPve_EventTask>(eventId);
            if (_areaModel.GetEventDonePlayerDic().TryGetValue(eventId, out var uid))
            {
                _shelfDisplayObj?.SetActive(true);
                _shelfPreviewObj?.SetActive(false);

                var member = GuildDataManager.Instance.MyGuild.GetMember((ulong)uid);
                _shelfNameTxt?.SetText(member?.Name);
                _shelfHeadView?.SetData(member, bubblePivot: FriendBubbleView.FriendBubblePivot.Top);
            }
            else
            {
                _shelfDisplayObj?.SetActive(false);
                _shelfPreviewObj?.SetActive(true);
                
                _shelfPreviewTxt?.SetText(LocalizationManager.GetTranslation("ClanPveCanGetHere"));
                var awards = eventTable.Awards.Length;
                _shelfRewardScroll?.SetElementAmount(awards);

                if (_areaModel.IsEventTaskPlayerDone())
                {
                    _shelfShowBtn?.gameObject.SetActive(false);
                    _shelfNodeTxt?.gameObject.SetActive(true);
                    _shelfNodeTxt.SetText(LocalizationManager.GetTranslation("ClanPveEventDone"));
                }
                else
                {
                    var isEnough = _areaModel.GetEventTaskConditionEnough(eventId);
                    _shelfShowBtn?.gameObject.SetActive(isEnough);
                    _shelfNodeTxt?.gameObject.SetActive(!isEnough);
                    _shelfNodeTxt.SetText(LocalizationManager.GetTranslation("ClanPveEventHaveNothing"));
                }
            }
        }
        
        private void OnRewardItemVisiable(UIScrollElement item)
        {
            if (!(item is ComProp propItem))
            {
                return;
            }

            if (_eventIndex < 0 || _eventIndex >= _eventItem.Count)
            {
                return;
            }

            var eventId = _eventItem[_eventIndex];
            var eventTable = TableManager.GetInstance().GetTableItem<ClanPve_EventTask>(eventId);
            if (item.m_index < 0 || item.m_index >= eventTable.Awards.Length)
            {
                return;
            }

            if (eventTable.Awards[item.m_index].Length < 2)
            {
                return;
            }

            var propId = eventTable.Awards[item.m_index][0];
            var propCount = eventTable.Awards[item.m_index][1];
            var propModel = new PropModel(propId, propCount);
            propItem.RefreshData(propModel);
        }

        private void OnEventItemVisiable(UIScrollElement item)
        {
            if (!(item is UIGuildPVEEventNodeItem pointItem))
            {
                return;
            }

            if (item.m_index < 0 || item.m_index >= _eventItem.Count)
            {
                return;
            }

            pointItem.SetData(_areaModel, _eventItem[item.m_index], _eventIndex, OnEventItemClick);
        }

        private void OnEventItemClick(int eventIndex)
        {
            _eventIndex = eventIndex;
            _eventRect.SetElementAmount(_eventItem.Count);

            OnShelfRefresh(eventIndex);
        }
    }
}