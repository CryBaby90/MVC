using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Datap;
using Csp;
using System;
using System.Linq;
using HotFix_Project.UI;
using HotFix_Project.Table;

namespace HotFix_Project.Model {
    public class GuildBriefInfoModel : BaseRoleInfo, IRoleBriefInfo {
        public string Name { get; private set; }
        private int _headID;
        public int HeadID {
            get { return this._headID; }
            set {
                if (this._headID == value) return;
                this._headID = value;
                var table = TableManager.GetInstance().GetTableItem<Clan_Head>(HeadID);
                if (table != null) {
                    this.HeadIcon = table.Icon;
                }
            }
        }
        public long Owner { get; private set; }
        public string HeadIcon { get; private set; }

        public int Level { get; private set; }

        public override ulong Uid => _uid;
        ulong _uid;
        public string FrameIcon => "Assets/Sprites/MetaUI/Icon/Player_Head_Info/head_circle_common.png";

        public ulong AfkTime { get; private set; }

        public GuildBriefInfoModel(ulong uid) {
            this._uid = uid;
        }

        public void SetClanInfo(ClanBriefData clanBriefInfo) {
            this.Name = clanBriefInfo.Name;
            this.HeadID = clanBriefInfo.Dress.Head;
            this.Owner = clanBriefInfo.Owner;
        }
        public bool IsMyFriend {
            get {
                var friendModel = FriendDataManager.Instance.GetFriendModel(FriendDataManager.Instance.FriendList, this.Uid);
                return friendModel != null ? true : false;
            }
        }
        public bool Block {
            get {
                var blockModel = FriendDataManager.Instance.GetFriendModel(FriendDataManager.Instance.BlackList, this.Uid);
                return blockModel != null ? true : false;
            }
        }

        public int HonorId { get; private set; }
        public bool HasTag(int tag) {
            throw new NotImplementedException();
        }
    }

    public class GuildBriefInfoDataManager : DataManagerSingleton<GuildBriefInfoDataManager> {
        //缓存类
        private sealed class GuildCacheBriefInfoModel {
            public ClanBriefData ClanBriefInfo { get; private set; }
            public ulong NextUpdateTime { get; private set; } // 下一次拉取时间

            public void SetInfo(ClanBriefData clanBriefData) {
                if (clanBriefData == null) return;

                this.ClanBriefInfo = clanBriefData;
            }

            public void UpdateRefreshTime(ulong time) {
                this.NextUpdateTime = time;
            }
        }

        Dictionary<ulong, GuildCacheBriefInfoModel> _roleBriefInfoDic = new Dictionary<ulong, GuildCacheBriefInfoModel>();
        Queue<Dictionary<List<long>, int>> _reqQueue = new Queue<Dictionary<List<long>, int>>();

        const int CecheTime = 180; //3分钟后

        int _checkGap = 300000; //5分钟 (毫秒)
        int _checkTimer = 0;

        public override void Init() {
            base.Init();

            _roleBriefInfoDic.Clear();
            _reqQueue.Clear();
            AddNetListener(CSMsgID.KCsmsgClanBriefList, OnClanBriefList);
        }

        public override void Clear() {
            base.Clear();

            _roleBriefInfoDic.Clear();
            _reqQueue.Clear();
        }

        public override void LateUpdate(int delta) {
            base.LateUpdate(delta);
            if (_roleBriefInfoDic.Count > 0) {
                _checkTimer += delta;
                if (this._checkTimer >= _checkGap) {
                    CheckUselessCache();
                    _checkTimer = 0;
                }
            }
            SendReq();
        }

        #region Functions
        /// <summary>
        /// 更新列表数据
        /// </summary>
        public void UpdateBriefInfo<T>(List<T> list, Comparison<T> sortFuc = null) where T : GuildBriefInfoModel {
            try {
                for (int i = 0; i < list.Count; ++i) {
                    var model = list[i];
                    UpdateBriefInfo(model);
                }
                if (sortFuc != null) {
                    list.Sort(sortFuc);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【RoleBriefInfoDataManager】UpdateRoleInfo : " + ex.Message);
            }
        }

        public void UpdateBriefInfo<T>(T model) where T : GuildBriefInfoModel {
            if (_roleBriefInfoDic.TryGetValue(model.Uid, out GuildCacheBriefInfoModel value)) {
                if (value != null && value.ClanBriefInfo != null) {
                    model.SetClanInfo(value.ClanBriefInfo);
                }
            }
        }

        public void AddToCacheDic(ulong id, ClanBriefData guildInfo) {
            var nextUpdateTime = TimeManager.Instance.GetServerTimeSeconds() + CecheTime;
            if (guildInfo == null)
                nextUpdateTime = 0;
            if (!_roleBriefInfoDic.TryGetValue(id, out GuildCacheBriefInfoModel briefModel)) {
                briefModel = new GuildCacheBriefInfoModel();
                _roleBriefInfoDic.Add(id, briefModel);
            }
            briefModel.SetInfo(guildInfo);
            briefModel.UpdateRefreshTime(nextUpdateTime);
        }

        private void RemoveFromCacheDic(ulong id) {
            if (_roleBriefInfoDic.TryGetValue(id, out GuildCacheBriefInfoModel briefModel)) {
                _roleBriefInfoDic.Remove(id);
            }
            if (_roleBriefInfoDic.Count == 0)
                _checkTimer = 0;
        }

        private void CheckUselessCache() {
            try {
                var curTime = TimeManager.Instance.GetServerTimeSeconds();
                for (int i = 0; i < _roleBriefInfoDic.Count;) {
                    var item = _roleBriefInfoDic.ElementAt(i);
                    if (curTime >= item.Value.NextUpdateTime) {
                        RemoveFromCacheDic(item.Key);
                        continue;
                    }
                    ++i;
                }
            }
            catch (Exception ex) {
                _checkTimer = 0;
                DBug.LogError("【GuildBriefInfoDataManager】CheckCache :" + ex.Message);
            }
        }

        private void SendReq() {
            try {
                if (_reqQueue.Count > 0) {
                    var req = _reqQueue.Dequeue();
                    var dic = req.ElementAt(0);
                    DBug.Log("【GuildBriefInfoDataManager】Send Req eventID : " + (EUIEventID)dic.Value);
                    SendPkgUtility.C2S_ClanBatchInfoReq(dic.Key, dic.Value);
                }
            }
            catch (Exception ex) {
                DBug.LogError("【GuildBriefInfoDataManager】Send Req :" + ex.Message);
            }
        }

        /// <summary>
        /// 通知其他manager
        /// </summary>
        private void NotifyOtherSystems(int refID) {
            GuildDataManager.Instance?.SetClanBriefInfo((EUIEventID)refID);
        }
        #endregion

        #region SendMsg
        /// <summary>
        /// 公会简要信息（批量）
        /// </summary>
        public void SendSocialBatchInfoReq(List<long> uids, int refID) {
            List<long> updateList = new List<long>();
            var curTime = TimeManager.Instance.GetServerTimeSeconds();
            for (int i = 0; i < uids.Count; ++i) {
                if (_roleBriefInfoDic.TryGetValue((ulong)uids[i], out GuildCacheBriefInfoModel briefModel)) {
                    if (curTime + 10 < briefModel.NextUpdateTime && briefModel.ClanBriefInfo != null) //多10秒 保证数据不会被删除
                        continue;
                }
                updateList.Add(uids[i]);
            }
            if (updateList.Count > 0) {
                int maxCount = (int)ProtoMisc.KProtoMiscMaxListLen; // 每个子列表的最大数量
                for (int i = 0; i < updateList.Count; i += maxCount) {
                    var tempList = updateList.GetRange(i, Math.Min(maxCount, updateList.Count - i));
                    var dic = new Dictionary<List<long>, int>();
                    dic.Add(tempList, refID);
                    _reqQueue.Enqueue(dic);
                }
            }

            if (updateList.Count != uids.Count) {
                DBug.Log("【GuildBriefInfoDataManager】BatchInfoReq : Dic has value refID : " + refID);
                NotifyOtherSystems(refID);
            }
        }
        #endregion

        #region Response
        /// <summary>
        /// 公会简要信息（批量）
        /// </summary>
        private void OnClanBriefList(ServerPkg pkg) {
            if (pkg.Head.Ecode == CSErrorCode.KCserrorNone) {
                if (pkg.ClanBriefListS != null) {
                    try {
                        var clanInfoDic = pkg.ClanBriefListS.Infos;
                        int refID = pkg.ClanBriefListS.Reason;

                        foreach (var kv in clanInfoDic) {
                            AddToCacheDic((ulong)kv.Value.Uid, kv.Value);
                            DBug.Log("【GuildBriefInfoDataManager】OnClanBriefList :" + kv.Value.Uid);
                        }

                        NotifyOtherSystems(refID);
                    }
                    catch (Exception ex) {
                        DBug.LogError("【GuildBriefInfoDataManager】BatchInfo :" + ex.Message + " " + ex.StackTrace);
                    }
                }
            }
        }
        #endregion
    }
}

