using System.Collections;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Datap;
using HotFix_Project.Table;
using UnityEngine;

namespace HotFix_Project.Model
{
    public class ClanPveGrowInfoModel
    {
        private MapField<int, ClanPveGrowInfo> _growData;

        public readonly ClanPveModel ClanModel;
        public const int MainAreaId = 0;
        public const int MainSpotId = 1;

        public ClanPveGrowInfoModel(ClanPveModel clanModel)
        {
            ClanModel = clanModel;
        }

        public void OnRefresh(MapField<int, ClanPveGrowInfo> growData)
        {
            if (growData == null)
            {
                return;
            }

            _growData = growData;
        }

        public void OnRefresh(int growId, int level)
        {
            if (_growData == null)
            {
                _growData = new MapField<int, ClanPveGrowInfo>();
            }

            if (_growData.TryGetValue(growId, out var target))
            {
                target.Lv = level;
            }
            else
            {
                _growData.Add(growId, new ClanPveGrowInfo()
                {
                    Lv = level
                });
            }
        }

        public ClanPveGrowInfo GetGrowData(int growId)
        {
            if (_growData == null || !_growData.TryGetValue(growId, out var value))
            {
                return null;
            }

            return value;
        }

        public ClanPveGrowInfo GetGrowData(int areaId, int spotId)
        {
            if (_growData == null)
            {
                return null;
            }

            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_Grow));
            if (tables == null)
            {
                return null;
            }
            
            foreach (var item in tables)
            {
                if (!(item is ClanPve_Grow table))
                {
                    continue;
                }

                if (table.Area != areaId || table.AreaSpot != spotId)
                {
                    continue;
                }

                if (_growData.TryGetValue(table.GrowID, out var value))
                {
                    return value;
                }
            }
            
            return null;
        }

        public ClanPve_Grow GetGrowTable(int areaId, int spotId, int lv)
        {
            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_Grow));
            if (tables == null)
            {
                return null;
            }
            
            foreach (var item in tables)
            {
                if (!(item is ClanPve_Grow table))
                {
                    continue;
                }

                if (table.Area == areaId && table.AreaSpot == spotId && table.Level == lv)
                {
                    return table;
                }
            }
            
            return null;
        }

        public int GetGrowLvCount(int areaId, int spotId)
        {
            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_Grow));
            if (tables == null)
            {
                return 0;
            }

            var count = 0;
            
            foreach (var item in tables)
            {
                if (!(item is ClanPve_Grow table))
                {
                    continue;
                }

                if (table.Area == areaId && table.AreaSpot == spotId)
                {
                    count++;
                }
            }
            
            return count;
        }

        public bool GetAreaStatusDown(int areaId)
        {
            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_Area));
            if (tables == null)
            {
                return false;
            }

            ClanPve_Area table = null;
            
            foreach (var item in tables)
            {
                if (!(item is ClanPve_Area itemTable))
                {
                    continue;
                }

                if (itemTable.AreaID == areaId)
                {
                    table = itemTable;
                    break;
                }
            }
            
            if (table == null)
            {
                return false;
            }

            var mapModel = ClanModel.GetPveMapModel(table.MapID);
            if (mapModel == null)
            {
                return false;
            }

            if (!mapModel.GetPveAreaDic().TryGetValue(areaId, out var areaModel))
            {
                return false;
            }

            return areaModel.ClanPveNodeStatus == ClanPveNodeStatus.KClanPveNodeStatusDone;
        }

        public float GetBuffValue(EClanPveBuffType type)
        {
            var growTables = TableManager.GetInstance().GetTable(typeof(ClanPve_Grow));
            if (growTables == null || _growData == null)
            {
                return 0;
            }

            var value = 0f;
            
            foreach (var growItem in growTables)
            {
                if (!(growItem is ClanPve_Grow growTable))
                {
                    continue;
                }

                if (!_growData.TryGetValue(growTable.GrowID, out var growModel))
                {
                    continue;
                }

                if (growTable.Level > growModel.Lv)
                {
                    continue;
                }

                foreach (var buffId in growTable.Buff)
                {
                    var buffTable = TableManager.GetInstance().GetTableItem<ClanPve_Buff>(buffId);
                    if (buffTable == null)
                    {
                        continue;
                    }

                    if (buffTable.BuffType != type)
                    {
                        continue;
                    }

                    if (buffTable.ValueUnit == EValueUnit.ValueUnitAbs)
                    {
                        value += buffTable.Value;
                    }

                    if (buffTable.ValueUnit == EValueUnit.ValueUnitPermillage)
                    {
                        value += buffTable.Value / 1000f;
                    }
                }
            }

            return value;
        }
        
        /// <summary>
        /// 根据BuffId获取成长数据
        /// </summary>
        /// <param name="buffId">Buff的唯一标识符</param>
        /// <returns>一个元组，包含两个元素。第一个元素表示是否活跃，第二个元素为对应的成长配置</returns>
        public (bool isActive,ClanPve_Grow growCfg) GetGrowDataByBuffId(int buffId) {
            (bool isActive,ClanPve_Grow growCfg) ret = (false, null);
            var growTables = TableManager.GetInstance().GetTable(typeof(ClanPve_Grow));
            if (growTables == null || _growData == null)
            {
                return ret;
            }
            
            foreach (var growItem in growTables)
            {
                if (!(growItem is ClanPve_Grow growTable))
                {
                    continue;
                }

                if (growTable.Buff.Contains(buffId)) {
                    _growData.TryGetValue(growTable.GrowID, out var growModel);
                    if (growModel != null) {
                        ret.isActive = growTable.Level <= growModel.Lv;
                    }
                    else {
                        ret.isActive = false;
                    }
                    
                    ret.growCfg = growTable;
                    break;
                }
            }

            return ret;
        }

        /// <summary>
        /// 获取指定类型的增益详情信息列表
        /// </summary>
        /// <param name="type">增益类型</param>
        /// <returns>返回一个包含增益详情信息的列表，每个元素由布尔值（表示是否激活）、ClanPve_Buff对象（增益效果）和ClanPve_Grow对象（科技信息）组成</returns>
        public List<(bool isActive,ClanPve_Buff buffCfg, ClanPve_Grow growCfg)> GetBuffDetailInfo(EClanPveBuffType type) {
            var result = new List<(bool isActive,ClanPve_Buff buffCfg, ClanPve_Grow growCfg)>();
            var buffTables = TableManager.GetInstance().GetTable(typeof(ClanPve_Buff));
            if (buffTables == null || _growData == null)
            {
                return result;
            }
            
            foreach (ClanPve_Buff buffItem in buffTables)
            {
                if (buffItem.BuffType != type)
                {
                    continue;
                }
                
                var growTable = GetGrowDataByBuffId(buffItem.ID);
                result.Add((growTable.isActive, buffItem, growTable.growCfg)); 
            }
            return result;
        }
    }
}