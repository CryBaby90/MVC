using Assets.ILRunTime_Project.Widgets;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossEntryView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickAddBtn();
            void ClickRankBtn();
            void ClickRankBtn(int bossIndex);
            void ClickRewardBtn();
            void ClickStartBtn(int curTimes);
            void ClickRankRewardBtn(IReadOnlyList<(string, List<IPropModel>)> rewardList);
            void ClickOneBossRankBtn(IReadOnlyList<GuildMemberModel> guildMembers);
            void ClickSweepBtn(int curTimes, int maxTimes, long maxDmg, GuildBossModel bossModel);
            void ClickLogBtn();
            void ClickAssembleBtn(int count);
        }

        public struct ViewData {
            public int AssembleCount;
            public bool HasAssembleAuth;
            public long BossMaxDmg;
            public GuildBossModel GuildBossModel;
            public string BgPath;
            public string MonsterPath;
            public float MonsterScale;
            public Vector3 RTCameraPosGap;
            public int MaxTimes;
            public int CurTimes;
            public IReadOnlyList<IPropModel> PropModels;
            public IReadOnlyList<GuildMemberModel> DmgRank;
        }

        public struct RankData {
            public IReadOnlyList<(string, List<IPropModel>)> RewardList;
            public IReadOnlyList<RankModel> RankList;
            public string MyRank;
            public string MyRankScore;
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _addBtn;
        [SerializeField] UIButton _startBtn;
        [SerializeField] UIButton _rankBtn;
        [SerializeField] UIButton _rankBtn2;
        [SerializeField] UIButton _rankRewardBtn;
        [SerializeField] UIButton _rewardBtn;
        [SerializeField] UIButton _sweepBtn;
        [SerializeField] Text _remainTimesText;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] Text _defeatedLabel;
        [SerializeField] GameObject _rewardsPanel;
        [SerializeField] UIButton _assembleBtn;
        [SerializeField] UIButton _logBtn;

        [Header("排名")]
        [SerializeField, VarArray(3)] List<RankPodiumLittleView> _podiums;
        [SerializeField] Text _myRankText;
        [SerializeField] Text _myRankScore;
        [SerializeField] Text _rankName;

        [Header("Boss伤害排名")]
        [SerializeField] UIButton _oneBossRankBtn;
        [SerializeField] Text _oneBossDmgText;
        [SerializeField] Text _oneBossRankPlayerText;
        [SerializeField] Text _oneBossRankEmpty;

        [Header("Boss信息")]
        [SerializeField] Transform _effectBgParent;
        [SerializeField] RawImage _rImageMonster; // 怪物RT
        [SerializeField] UIScrollRect _uIScrollRect_Buff;
        [SerializeField] RectTransform _titleBgRect;

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        ViewData _viewData;
        RankData _rankData;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            UpdateView(param);
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _addBtn?.Dispose();
            _startBtn?.Dispose();
            _rankBtn?.Dispose();
            _rankBtn2?.Dispose();
            _rankRewardBtn?.Dispose();
            _rewardBtn?.Dispose();
            _oneBossRankBtn?.Dispose();
            _sweepBtn?.Dispose();
            _logBtn?.Dispose();
            _assembleBtn?.Dispose();

            UIManager.GetInstance().RtManager?.RemoveRT(_viewData.MonsterPath);
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _addBtn?.Setup(ClickAddBtn);
            _startBtn?.Setup(ClickStartBtn);
            _rankBtn?.Setup(ClickRankBtn);
            _rankBtn2?.Setup(ClickRank2Btn);
            _rankRewardBtn?.Setup(ClickRankRewardBtn);
            _rewardBtn?.Setup(ClickRewardBtn);
            _oneBossRankBtn?.Setup(ClickOneBossRankBtn);
            _sweepBtn?.Setup(ClickSweepBtn);
            _assembleBtn?.Setup(ClickAssembleBtn);
            _logBtn?.Setup(ClickLogBtn);

            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _uIScrollRect_Buff.Initialize(_controller);
            _uIScrollRect_Buff.onItemVisiable = OnBuffItemVisiable;
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickAddBtn() {
            (_clickEvent as IViewEvent)?.ClickAddBtn();
        }

        private void ClickStartBtn() {
            (_clickEvent as IViewEvent)?.ClickStartBtn(_viewData.CurTimes);
        }

        private void ClickRankBtn() {
            (_clickEvent as IViewEvent)?.ClickRankBtn();
        }

        private void ClickRank2Btn() {
            (_clickEvent as IViewEvent)?.ClickRankBtn(_viewData.GuildBossModel.Index);
        }

        private void ClickRankRewardBtn() {
            (_clickEvent as IViewEvent)?.ClickRankRewardBtn(_rankData.RewardList);
        }

        private void ClickRewardBtn() {
            (_clickEvent as IViewEvent)?.ClickRewardBtn();
        }

        private void ClickOneBossRankBtn() {
            (_clickEvent as IViewEvent)?.ClickOneBossRankBtn(_viewData.DmgRank);
        }

        private void ClickSweepBtn() {
            (_clickEvent as IViewEvent)?.ClickSweepBtn(_viewData.CurTimes, _viewData.MaxTimes, _viewData.BossMaxDmg, _viewData.GuildBossModel);
        }

        private void ClickAssembleBtn() {
            (_clickEvent as IViewEvent)?.ClickAssembleBtn(_viewData.AssembleCount);
        }

        private void ClickLogBtn() {
            (_clickEvent as IViewEvent)?.ClickLogBtn();
        }

        public void UpdateView(UIParam param) {
            if (param is UIParam<ViewData, RankData> uiParam) {
                _viewData = uiParam.Value1;
                _rankData = uiParam.Value2;

            }
            SetBossInfo();
            UpdateRankPanel(_rankData);
            if (_viewData.GuildBossModel.Killer == null) {
                UpdateRemainTimes(_viewData.CurTimes);
                _defeatedLabel.enabled = false;
                _rewardsPanel.gameObject.SetActive(true);
                _uIScrollRect.SetElementAmount(_viewData.PropModels.Count);
            }
            else {
                _defeatedLabel.enabled = true;
                _rewardsPanel.gameObject.SetActive(false);
            }
            if (_viewData.BossMaxDmg > 0) {
                _sweepBtn?.EnableButton();
            }
            else {
                _sweepBtn?.DisableButton(LocalizationManager.GetTranslation("ClanBossNoDamage"));
            }
            if (_viewData.HasAssembleAuth) {
                if(_viewData.AssembleCount <= 0) {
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

        public void UpdateRankPanel(RankData rankData) {
            _rankData = rankData;
            _myRankText.SetText(LocalizationManager.GetTranslation("ClanBossMyRank") + _rankData.MyRank);
            _myRankScore.SetText(LocalizationManager.GetTranslation("ClanBossMyDamage") + _rankData.MyRankScore);
            _rankName.SetText(LocalizationManager.GetTranslation("ClanBOSSRankName" + _viewData.GuildBossModel.Index));

            for (int i = 0; i < _podiums.Count; ++i) {
                var podium = _podiums[i];
                if (_rankData.RankList != null && i < _rankData.RankList.Count) {
                    podium.SetData(_rankData.RankList[i].Name, _rankData.RankList[i].Score);
                }
                else {
                    podium.SetData(string.Empty, string.Empty);
                }
            }
        }

        public void UpdateOneBossRank() {
            if(_viewData.DmgRank != null && _viewData.DmgRank.Count > 0) {
                var member = _viewData.DmgRank[0];
                var bossHurtInfo = member.GetOneBossHurt(_viewData.GuildBossModel.Layer, _viewData.GuildBossModel.Index);
                if(bossHurtInfo != null) {
                    _oneBossDmgText.SetText(LocalizationManager.GetTranslation("TotalDmgMax") + bossHurtInfo.Hurt.ToFoldString_MK());
                    _oneBossRankPlayerText.SetText(LocalizationManager.GetTranslation("ClanBossFrom") + member.Name);
                }
                _oneBossRankEmpty.enabled = false;
                _oneBossDmgText.enabled = true;
                _oneBossRankPlayerText.enabled = true;
            }
            else {
                _oneBossRankEmpty.enabled = true;
                _oneBossDmgText.enabled = false;
                _oneBossRankPlayerText.enabled = false;
            }
        }

        public void UpdateRemainTimes(int curTimes) {
            _viewData.CurTimes = curTimes;
            _remainTimesText.SetText($"{LocalizationManager.GetTranslation("ClanBossTodayTimes")}{_viewData.CurTimes}/{_viewData.MaxTimes}");
            _remainTimesText.rectTransform.sizeDelta = new Vector2(_remainTimesText.preferredWidth + 70, _remainTimesText.rectTransform.sizeDelta.y);
        }

        private void SetBossInfo() {
            if (_viewData.GuildBossModel.MaxHP == -1) {
                _processSlider.gameObject.SetActive(false);
                _titleBgRect.sizeDelta = new Vector2(_titleBgRect.sizeDelta.x, 100);
            }
            else {
                _processText.SetText($"{LocalizationManager.GetTranslation("ClanBossRemainHp")}{_viewData.GuildBossModel.CurHP.ToFoldString_MK()}/{_viewData.GuildBossModel.MaxHP.ToFoldString_MK()}");
                _processSlider.value = _viewData.GuildBossModel.MaxHP;
                _processSlider.maxValue = _viewData.GuildBossModel.MaxHP;
                _processSlider.value = _viewData.GuildBossModel.CurHP;
                _processSlider.gameObject.SetActive(true);
            }

            LoadObject<GameObject>(_viewData.BgPath, _effectBgParent, null, OnLoadObjectCompleted);

            UIManager.GetInstance().RtManager.Load(_viewData.MonsterPath, _viewData.MonsterScale, _viewData.RTCameraPosGap, RtPrefabLoadCompleted);
            _uIScrollRect_Buff.SetElementAmount(_viewData.GuildBossModel.GetBuffConfigList().Count);
        }

        private void OnLoadObjectCompleted(UnityEngine.Object instance, object userData) {
            if (instance as GameObject == null) {
                return;
            }

            var rectTransform = ((instance as GameObject).transform as RectTransform);
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private void RtPrefabLoadCompleted(ToRenderTexture toRenderTexture) {
            if (toRenderTexture != null) {
                toRenderTexture.Show();

                if (_rImageMonster == null) {
                    DBug.LogError($"UIGuildBossEntryView.RTPrefabLoadCompleted: uiError _rtImageMonster 为空");
                    return;
                }

                try {
                    _rImageMonster.texture = toRenderTexture.GetRenderTexture();
                    _rImageMonster.color = Color.white;
                }
                catch (Exception e) {
                    DBug.LogError($"UIGuildBossEntryView.RTPrefabLoadCompleted: e.msg = [{e.Message}]; e.trace = [{e.StackTrace}]");
                }
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var comProp = (item as ComProp);
            comProp?.Initialize();
            comProp?.RefreshData(_viewData.PropModels[index]);
        }

        private void OnBuffItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildBossBuffItem = (item as UIGuildBossMainBuffItem);
            var buffList = _viewData.GuildBossModel.GetBuffConfigList();
            guildBossBuffItem?.SetData(buffList[index]);
        }
    }
}