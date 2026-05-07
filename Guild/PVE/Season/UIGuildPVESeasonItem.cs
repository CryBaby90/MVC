using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Datap;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public class UIGuildPVESeasonItem : MonoBehaviour
    {
        [SerializeField] Image _icon;
        [SerializeField] Text _name;
        [SerializeField] Text _score;
        [SerializeField] Text _rank;
        [SerializeField] Text _lader;
        [SerializeField] UIBindScript _head;
        [SerializeField] FriendBubbleView.FriendBubblePivot bubblePivot;

        private UIHeadView _headView;

        public void SetData(UIGuildPVESeasonView.ItemData itemData)
        {
            if (itemData.Rank == 0)
            {
                gameObject.SetActive(false);
                return;
            }
            
            if (_headView == null && _head != null)
            {
                _headView = new UIHeadView();
                _headView.SetBindScript(_head);
            }
            
            gameObject.SetActive(true);
            
            _score?.SetText(SetScore(itemData.Score));
            
            _name?.SetText(itemData.GuildModel?.Name);
            _icon?.SetSprite(itemData.GuildModel?.HeadIcon);
            
            
            _lader?.SetText(itemData.LaderModel?.Name);
            _headView?.SetData(itemData.LaderModel, bubblePivot: bubblePivot);
        }
        
        public void SetData(ClanPveHistoryInfo infoModel)
        {
            var guildModel = GuildDataManager.GetInstance().MyGuild;
            if (guildModel == null)
            {
                return;
            }
            
            _name?.SetText(guildModel.Name);
            _icon?.SetSprite(guildModel.HeadIcon);
            
            _rank?.SetText(ClanPveHistoryModel.GetRank(infoModel.Ranking));
            _score?.SetText(SetScore(infoModel.Score));
        }

        private string SetScore(long score)
        {
            var desc = LocalizationManager.GetTranslation("ClanPveTotalTime");
            var value = ClanPveHistoryModel.GetScore(score);
            return $"{desc}\n{value}";
        }
    }
}