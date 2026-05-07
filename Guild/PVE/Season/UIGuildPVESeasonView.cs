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
    public partial class UIGuildPVESeasonView : UIViewBase
    {
        [SerializeField] UIButton _returnBtn;
        [SerializeField] UIButton _leftBtn;
        [SerializeField] UIButton _rightBtn;

        [SerializeField] Text _titleTxt;
        [SerializeField] UIGuildPVESeasonItem _playerItem;
        [SerializeField] [VarArray(3)] List<UIGuildPVESeasonItem> _rankItem;

        private readonly List<(int, List<ItemData>)> _rankData = new List<(int, List<ItemData>)>();
        private List<GuildBriefInfoModel> _guildModel;
        private List<RoleBriefInfoModel> _laderModel;
        private int _rankIndex = -1;

        public struct ItemData
        {
            public long Score;
            public int Rank;
            public GuildBriefInfoModel GuildModel;
            public RoleBriefInfoModel LaderModel;
        }

        protected override void OnInit()
        {
            base.OnInit();
            _returnBtn?.Setup(_controller.OnCloseHandler);
            _leftBtn?.Setup(OnLeftClick);
            _rightBtn?.Setup(OnRightClick);
        }

        public void RefreshPanel(List<GuildBriefInfoModel> guildData, List<RoleBriefInfoModel> laderData)
        {
            _guildModel = guildData;
            _laderModel = laderData;

            var rankDict = GuildDataManager.GetInstance().GetPveHistoryRank();
            if (rankDict == null)
            {
                return;
            }

            _rankData.Clear();
            foreach (var item in rankDict)
            {
                var actId = item.Value.ActivityId;
                var actData = item.Value;

                var rankList = new List<ItemData>(3);

                for (var i = 0; i < 3; i++)
                {
                    if (i >= actData.RankList.Count)
                    {
                        rankList.Add(default);
                    }
                    else
                    {
                        var rankOne = actData.RankList[i];
                        var (guildModel, laderModel) = GetRankItemData(rankOne.ClanId);

                        rankList.Add(new ItemData()
                        {
                            Score = rankOne.RankInfo.Score,
                            Rank = rankOne.RankInfo.Ranking,

                            GuildModel = guildModel,
                            LaderModel = laderModel,
                        });
                    }
                }

                _rankData.Add((actId, rankList));
            }

            if (_rankIndex == -1)
            {
                _rankIndex = _rankData.Count - 1;
            }

            OnRefreshPanel();
        }

        private void OnRefreshPanel()
        {
            OnTitleRefresh();
            OnRankGuildRefresh();
            OnRankPlayerRefresh();
        }

        private void OnTitleRefresh()
        {
            _leftBtn?.gameObject.SetActive(_rankIndex != 0);
            _rightBtn?.gameObject.SetActive(_rankIndex < _rankData.Count - 1);

            var activityId = _rankData[_rankIndex].Item1;
            if (!GuildDataManager.GetInstance().GetPveHistoryRank(activityId, out var rankList))
            {
                return;
            }

            var miscTable = GetRankItemMisc(rankList.TemplateId);
            if (miscTable == null)
            {
                return;
            }

            _titleTxt.SetText(ExtensionLocalizationString.FormatKey("ClanPveHonorTitle", miscTable.OrderId));
        }

        private void OnRankPlayerRefresh()
        {
            if (_rankIndex < 0 || _rankIndex >= _rankData.Count)
            {
                return;
            }

            var activityId = _rankData[_rankIndex].Item1;
            var clanId = GuildDataManager.GetInstance().MyGuild?.GuildId ?? 0;

            if (!GuildDataManager.GetInstance().GetPveHistoryRank(activityId, (long)clanId, out var rankOne))
            {
                _playerItem.gameObject.SetActive(false);
            }
            else
            {
                _playerItem.gameObject.SetActive(true);
                _playerItem.SetData(rankOne.RankInfo);
            }
        }

        private void OnRankGuildRefresh()
        {
            if (_rankIndex < 0 || _rankIndex >= _rankData.Count)
            {
                return;
            }

            var rankData = _rankData[_rankIndex];
            for (var i = 0; i < _rankItem.Count; i++)
            {
                var rankItem = _rankItem[i];
                if (i >= rankData.Item2.Count)
                {
                    rankItem.gameObject.SetActive(false);
                    continue;
                }

                rankItem.gameObject.SetActive(true);
                rankItem.SetData(rankData.Item2[i]);
            }
        }

        private (GuildBriefInfoModel guildModel, RoleBriefInfoModel laderModel) GetRankItemData(long clanId)
        {
            GuildBriefInfoModel guildModel = null;
            RoleBriefInfoModel laderModel = null;

            if (clanId != 0 && _guildModel != null)
            {
                foreach (var item in _guildModel)
                {
                    if ((long)item.Uid == clanId)
                    {
                        guildModel = item;
                        break;
                    }
                }
            }

            var ownerId = (ulong)guildModel.Owner;
            if (ownerId != 0 && _laderModel != null)
            {
                foreach (var item in _laderModel)
                {
                    if (item.Uid == ownerId)
                    {
                        laderModel = item;
                        break;
                    }
                }
            }

            return (guildModel, laderModel);
        }

        private ClanPve_Misc GetRankItemMisc(int templateId)
        {
            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_Misc));
            if (tables == null)
            {
                return null;
            }

            foreach (var item in tables)
            {
                if (!(item is ClanPve_Misc miscTable))
                {
                    continue;
                }

                if (miscTable.ActivityID == templateId)
                {
                    return miscTable;
                }
            }

            return null;
        }

        private void OnLeftClick()
        {
            if (_rankData == null || _rankData.Count == 0)
            {
                return;
            }

            if (_rankIndex == 0)
            {
                _rankIndex = _rankData.Count - 1;
            }
            else
            {
                _rankIndex = --_rankIndex % _rankData.Count;
            }

            OnRefreshPanel();
        }

        private void OnRightClick()
        {
            if (_rankData == null || _rankData.Count == 0)
            {
                return;
            }

            _rankIndex = ++_rankIndex % _rankData.Count;
            OnRefreshPanel();
        }
    }
}