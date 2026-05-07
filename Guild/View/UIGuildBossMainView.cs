using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossMainView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickInfoBtn();
            void ClickAddBtn();
            void ClickRankBtn();
            void ClickRewardBtn();
            void ClickLogBtn();
            void OnItemClick(GuildBossModel guildBossModel);
            void ClickAssembleBtn(int count);
        }

        public struct ViewData {
            public int AssembleCount;
            public bool HasAssembleAuth;
            public string GuildName;
            public string GuildHead;
            public string Rank;
            public int Layer;
            public int MaxTimes;
            public int CurTimes;
            public ulong CloseTime;
            public IReadOnlyList<GuildBossModel> BossModelList;
            public IReadOnlyList<GuildBossRecordModel> RecordModelList;
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] UIButton _addBtn;
        [SerializeField] UIButton _rankBtn;
        [SerializeField] UIButton _rewardBtn;
        [SerializeField] UIButton _logBtn;
        [SerializeField] UIButton _assembleBtn;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] Text _title;
        [SerializeField] Text _time;
        [SerializeField] Text _remainTimes;

        [Header("受到伤害")]
        [SerializeField] UIHeadView _headView;
        [SerializeField] Text _logText;
        [SerializeField] Text _emptyLog;
        [SerializeField] UIButton _logBtn2;

        [Header("公会排名")]
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _guildName;
        [SerializeField] Text _guildProcess;
        [SerializeField] Text _guildRank;
        [SerializeField] UIButton _guildRankBtn;

        ViewData _viewData;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            UpdateData(param);
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _addBtn?.Dispose();
            _rankBtn?.Dispose();
            _rewardBtn?.Dispose();
            _guildRankBtn?.Dispose();
            _logBtn?.Dispose();
            _logBtn2?.Dispose();
            _assembleBtn?.Dispose();
        }

        int _timeUpdateInterval = 60000;
        int _timeUpdateDelta = 60000;
        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);
            _timeUpdateDelta += delta;
            if (_timeUpdateDelta >= _timeUpdateInterval) {
                _timeUpdateDelta -= _timeUpdateInterval;
                UpdateTime();
            }
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _addBtn?.Setup(ClickAddBtn);
            _rankBtn?.Setup(ClickRankBtn);
            _rewardBtn?.Setup(ClickRewardBtn);
            _guildRankBtn?.Setup(ClickRankBtn);
            _logBtn?.Setup(ClickLogBtn);
            _logBtn2?.Setup(ClickLogBtn);
            _assembleBtn?.Setup(ClickAssembleBtn);

            _title.rectTransform.sizeDelta = new Vector2(_title.preferredWidth + 50, _title.rectTransform.sizeDelta.y);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickAddBtn() {
            (_clickEvent as IViewEvent)?.ClickAddBtn();
        }

        private void ClickRankBtn() {
            (_clickEvent as IViewEvent)?.ClickRankBtn();
        }

        private void ClickLogBtn() {
            (_clickEvent as IViewEvent)?.ClickLogBtn();
        }

        private void ClickRewardBtn() {
            (_clickEvent as IViewEvent)?.ClickRewardBtn();
        }

        private void ClickAssembleBtn() {
            (_clickEvent as IViewEvent)?.ClickAssembleBtn(_viewData.AssembleCount);
        }

        public void UpdateData(UIParam param) {
            if (param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                UpdateView();
                UpdateTime();
            } 
        }

        private void UpdateView() {
            _guildName.SetText(_viewData.GuildName);
            _guildHead.SetIcon(_viewData.GuildHead);
            _guildRank.SetText(_viewData.Rank);
            _guildProcess.SetText($"{LocalizationManager.GetTranslation("ClanBossCurrentProgress")}<color=#F7BE31>{ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("CL_Team_FloorIndex"), _viewData.Layer)}</color>");

            RefreshBossRecordPanel();
            RefreshList();
            UpdateRemainTimes(_viewData.CurTimes);

            if (_viewData.HasAssembleAuth) {
                if (_viewData.AssembleCount <= 0) {
                    _assembleBtn?.EnableButton();
                }
                else {
                    _assembleBtn?.DisableButton(LocalizationManager.GetTranslation("ClanBossNoTimes"));
                }
            }
            else {
                _assembleBtn?.DisableButton(LocalizationManager.GetTranslation("ClanBossNoAuthority"));
            }
        }

        public void RefreshBossRecordPanel() {
            if(_viewData.RecordModelList == null || _viewData.RecordModelList.Count <= 0) {
                _emptyLog.enabled = true;
                _logText.enabled = false;
                _headView.gameObject.SetActive(false);
                _logBtn2.gameObject.SetActive(false);
            }
            else {
                var model = _viewData.RecordModelList[0];
                _headView.SetData(model.Operater);
                _logText.SetText(model.GetTimeAgoRecordContent());
                _emptyLog.enabled = false;
                _logText.enabled = true;
                _headView.gameObject.SetActive(true);
                _logBtn2.gameObject.SetActive(true);
            }
        }

        private void RefreshList() {
            _uIScrollRect?.SetElementAmount(0);
            _uIScrollRect?.SetElementAmount(_viewData.BossModelList.Count);
        }

        public void UpdateRemainTimes(int curTimes) {
            _viewData.CurTimes = curTimes;
            _remainTimes.SetText($"{LocalizationManager.GetTranslation("ClanBossTodayTimes")}{_viewData.CurTimes}/{_viewData.MaxTimes}");
            _remainTimes.rectTransform.sizeDelta = new Vector2(_remainTimes.preferredWidth + 70, _remainTimes.rectTransform.sizeDelta.y);
        }

        private void UpdateTime() {
            var serverTime = TimeManager.GetInstance().GetServerTimeSeconds();
            if (_viewData.CloseTime > serverTime) {
                string laterRefresh = string.Empty;
                if (Utility.GameUtility.GlobalUtility.GetLangTypeByLangcode() != Table.ELangType.Leiting_EN) {
                    laterRefresh = LocalizationManager.GetTranslation("LaterRefresh");
                }
                _time.SetText(Utility.GameUtility.Time.GetRemainTimeDesc(_viewData.CloseTime - serverTime, false) + laterRefresh);
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildBossMainItem = (item as UIGuildBossMainItem);
            guildBossMainItem?.SetData(_viewData.BossModelList[index], OnItemClick);
        }
        
        private void OnItemClick(GuildBossModel guildBossModel) {
            (_clickEvent as IViewEvent)?.OnItemClick(guildBossModel);
        }
    }
}
