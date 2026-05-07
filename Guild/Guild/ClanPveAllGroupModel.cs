using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Datap;
using Google.Protobuf.Collections;
using HotFix_Project.Table;
using UnityEngine;

namespace HotFix_Project.Model {
    public class ClanPveAllGroupModel {
        private MapField<int, ClanPveGroupModel> _groupData;
        public MapField<int, ClanPveGroupModel> GroupDataDict => _groupData;
        public int ActivityId { get; private set; } // 活动ID
        public List<ClanPveGroupModel> GroupDataList { get; private set; }
        private readonly Dictionary<int, ClanPveMapModel> mapDict;

        public ClanPveAllGroupModel(int activityId, Dictionary<int, ClanPveMapModel> mapDict) {
            ActivityId = activityId;
            this.mapDict = mapDict;
        }

        public void OnRefresh(MapField<int, ClanPveGroup> groupData) {
            if (groupData == null) {
                return;
            }

            if (_groupData == null) {
                _groupData = new MapField<int, ClanPveGroupModel>();
            }

            _groupData.Clear();
            foreach (var group in groupData) {
                var model = new ClanPveGroupModel(group.Key, ActivityId, mapDict);
                model.OnRefresh(group.Value);
                _groupData.Add(group.Key, model);
                model.UpdateSocialBatchInfoReq();
            }

            GroupDataList = _groupData.Values.ToList();
            GroupDataList.Sort(SortGroup);
        }

        public ClanPveGroupModel GetGroupData(int groupId) {
            if (_groupData == null || !_groupData.TryGetValue(groupId, out var value)) {
                return null;
            }

            return value;
        }

        public void DeleteOneGroupData(int groupId) {
            if (_groupData == null || !_groupData.TryGetValue(groupId, out var value)) {
                return;
            }

            _groupData.Remove(groupId);
            GroupDataList = _groupData.Values.ToList();
            GroupDataList.Sort(SortGroup);
        }

        public void UpdateOneGroupData(int groupId, ClanPveGroup data) {
            if (data == null) {
                return;
            }

            if (_groupData == null) {
                _groupData = new MapField<int, ClanPveGroupModel>();
            }

            var model = new ClanPveGroupModel(groupId, ActivityId, mapDict);
            model.OnRefresh(data);
            if (!_groupData.TryGetValue(groupId, out var value)) {
                _groupData.Add(groupId, model);
            }
            else {
                _groupData[groupId] = model;
            }

            GroupDataList = _groupData.Values.ToList();
            GroupDataList.Sort(SortGroup);
            model.UpdateSocialBatchInfoReq();
        }
        
        int SortGroup(ClanPveGroupModel l, ClanPveGroupModel r) {
            if (l.MembersList.Count == r.MembersList.Count) {
                return l.GroupId.CompareTo(r.GroupId);
            }
            return l.MembersList.Count.CompareTo(r.MembersList.Count);
        }

        public void SetRoleInfo() {
            foreach (var group in _groupData.Values)
                if (group.ApplyList.Count > 0) {
                    RoleBriefInfoDataManager.Instance.UpdateBriefInfo(group.ApplyList);
                }
        }
    }
}