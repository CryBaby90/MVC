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
    public partial class UIGuildPVEEventNodeItem : UIScrollElement
    {
        [SerializeField] UIButton _selectBtn;
        [SerializeField] GameObject _highObj;

        [SerializeField] Text _descTxt;
        [SerializeField] UIHeadView _headView;
        
        [SerializeField] GameObject _tipsObj;
        [SerializeField] GameObject _downObj;

        public void SetData(ClanPveAreaModel areaModel, int eventId, int selectIndex, Action<int> clickAct)
        {
            if (areaModel == null)
            {
                return;
            }
            
            _selectBtn?.Setup(() => clickAct?.Invoke(m_index));
            
            _highObj?.SetActive(selectIndex == m_index);

            if (areaModel.GetEventDonePlayerDic().TryGetValue(eventId, out var uid))
            {
                _downObj.SetActive(true);
                _tipsObj.SetActive(false);

                var member = GuildDataManager.GetInstance().MyGuild.GetMember((ulong)uid);
                _headView?.gameObject.SetActive(true);
                _headView?.SetData(member, click: false);
            }
            else
            {
                _downObj?.SetActive(false);
                _headView?.gameObject.SetActive(false);

                var isPlayerDone = areaModel.IsEventTaskPlayerDone();
                var isConditionEnough = areaModel.GetEventTaskConditionEnough(eventId);
                _tipsObj?.SetActive(!isPlayerDone && isConditionEnough);
            }
            
            var eventTable = TableManager.GetInstance().GetTableItem<ClanPve_EventTask>(eventId);
            if (eventTable?.Condition.Length > 0 && eventTable.Condition[0].Length >= 2)
            {
                var id = eventTable.Condition[0][0];
                var conditionTable = TableManager.GetInstance().GetTableItem<Condition_Condition>(id);
                _descTxt?.SetText(LocalizationManager.GetTranslation(conditionTable?.AwardDesc));
            }
        }
    }
}