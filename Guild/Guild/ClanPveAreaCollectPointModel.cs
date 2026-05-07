using System;
using System.Collections;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using HotFix_Project.Table;
using UnityEngine;

namespace HotFix_Project.Model {
    public class ClanPveAreaCollectPointModel {
        public int CollectPointId { get; private set; } // 采集点ID
        public int TimePass { get; set; } // 已经采集过的时长 
        public bool Done { get; private set; } // 是否已经采集完成
        
        public GuildMemberModel Collector { get; private set; } // 采集者
        
        public long StartAt { get; private set; } // 开始时间
        
        public RepeatedField<int> DragonList { get; private set; } // 幻化ID

        public ClanPveAreaCollectPointModel(int collectPointId)
        {
            CollectPointId = collectPointId;
        }

        public void UpdateData(Datap.ClanPveAreaCollectPoint data)
        {
            TimePass = data.TimePass;
            Done = data.Done;

            var collector = data.Collector;
            if (collector == null || collector.Uid == 0)
            {
                Collector = null;
                StartAt = 0;
                DragonList = null;
            }
            else
            {
                Collector = GuildDataManager.Instance.MyGuild.GetMember((ulong)collector.Uid);
                StartAt = collector.StartAt;
                DragonList = collector.DragonList;
            }
        }

        /// <summary>
        /// 采集了多长时间
        /// </summary>
        /// <returns>时间（分钟）</returns>
        public int GetWorkPass()
        {
            if (Collector == null)
            {
                return TimePass;
            }
            
            var rate = GuildDataManager.Instance.MyGuild?.ClanPveModel?.GetPveGrowModel()?
                .GetBuffValue(EClanPveBuffType.ClanPveBuffTypeCollectSpeed) ?? 0;
            
            var timeNow = TimeManager.Instance.GetServerTimeSeconds();
            var timeStart = (ulong)StartAt;
            var timePassed = (timeNow >= timeStart ? timeNow - timeStart : 0) / 60;
            var timeResult = Mathf.FloorToInt(timePassed * (ulong)DragonList.Count * (1f + rate));
            return TimePass + timeResult;
        }
    }
}
