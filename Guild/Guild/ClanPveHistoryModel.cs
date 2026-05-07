using System.Collections;
using System.Collections.Generic;
using Datap;
using Google.Protobuf.Collections;
using HotFix_Project.Table;
using HotFix_Project.UI;

namespace HotFix_Project.Model
{
    public class ClanPveHistoryModel
    {
        public readonly int ActivityId;

        private MapField<int, ClanPveHistoryInfo> _playerHistory;

        public ClanPveHistoryModel(int activityId)
        {
            ActivityId = activityId;
        }

        /// <summary>
        /// 更新玩家公会历史信息
        /// </summary>
        public void OnRefreshPlayerData(MapField<int, ClanPveHistoryInfo> data)
        {
            _playerHistory = data;
        }

        /// <summary>
        /// 获取玩家公会历史信息
        /// </summary>
        public bool GetPlayerHistory(out ClanPveHistoryInfo info)
        {
            if (_playerHistory == null)
            {
                info = null;
                return false;
            }

            return _playerHistory.TryGetValue(ActivityId, out info);
        }
        
        public static string GetRank(int rank)
        {
            return rank >= 100 ? $"99+" : rank.ToString();
        }

        public static string GetScore(long score)
        {
            var timestamp = (long)ClanPveMisc.KClanPveMiscRankScoreMax - score;
            return Utility.GameUtility.Time.GetRemainTimeDesc((ulong)timestamp);
        }

        public IReadOnlyDictionary<int, ClanPveHistoryInfo> GetPlayerHistoryDic() {
            return _playerHistory;
        }
    }
}