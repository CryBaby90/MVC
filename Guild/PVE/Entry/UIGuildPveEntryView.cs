using Assets.ILRunTime_Project.Widgets;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveEntryView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickStartBtn();
            void ClickQuickBtn();
            void ClickTeamBtn();
        }

        [SerializeField] UIButton _closeBtn;
        [SerializeField] UIButton _startBtn;
        [SerializeField] UIButton _quickBtn;
        [SerializeField] UIButton _teamBtn;
        [SerializeField] Text _titleText;
        [SerializeField] Text _myDmgAccum;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIScrollRect _uIScrollRect_Talent;
        [SerializeField] UIScrollRect _uIScrollRect_Debuff;
        [SerializeField] Button _talentInfoBtn;
        [SerializeField] GameObject _startBtnGroup;
        [SerializeField] Text _defeatedLabel;

        [Header("天赋详情")]
        [SerializeField] GameObject _talentInfoGo;
        [SerializeField] Text _talentName;
        [SerializeField] Text _talentLvl;
        [SerializeField] ShrinkText _talentDesc;

        [Header("Boss信息")]
        [SerializeField] Transform _effectBgParent;
        [SerializeField] RawImage _rImageMonster; // 怪物RT

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;

        ClanPveAreaModel _clanPveAreaModel;
        IReadOnlyList<IPropModel> _fightAwards;
        IReadOnlyList<string> _awardDmgList;
        IReadOnlyList<ClanPveMonsterTalentData> _talentList;
        IReadOnlyList<ClanPve_BossBuff> _debuffList;
        bool _displayTalentInfo = false;
        bool DisplayTalentInfo {
            get { return _displayTalentInfo; }
            set {
                _displayTalentInfo = value;
                _talentInfoGo.SetActive(_displayTalentInfo);
                _talentInfoBtn.gameObject.SetActive(_displayTalentInfo);
            }
        }

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if(param is UIParam<ClanPveAreaModel> uiParam) {
                _clanPveAreaModel = uiParam.Value;
                UpdataView();
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.Dispose();
            _startBtn?.Dispose();
            _quickBtn?.Dispose();
            _teamBtn?.Dispose();

            _talentInfoBtn?.RemoveAllListeners();

            UIManager.GetInstance().RtManager?.RemoveRT(_clanPveAreaModel.MonsterPath);
        }

        public void UpdataView() {
            if (_clanPveAreaModel == null) return;

            _fightAwards = _clanPveAreaModel.GetFightAwards();
            _awardDmgList = _clanPveAreaModel.GetAwardDmgList();
            _talentList = _clanPveAreaModel.GetMonsterTalentList();
            _debuffList = _clanPveAreaModel.GetBossDebuffList();

            _titleText.SetText(_clanPveAreaModel.FightChapterName);
            _myDmgAccum.SetText(LocalizationManager.GetTranslation("ClanPveYourBestDamage") + _clanPveAreaModel.MyMaxDmg.ToFoldString_MK());
            _processText.SetText($"{LocalizationManager.GetTranslation("ClanPveLeftDurable")}{_clanPveAreaModel.MonsterBossCurHp.ToFoldString_MK()}/{_clanPveAreaModel.MonsterMaxHp.ToFoldString_MK()}");
            _processSlider.value = _clanPveAreaModel.MonsterMaxHp;
            _processSlider.maxValue = _clanPveAreaModel.MonsterMaxHp;
            _processSlider.value = _clanPveAreaModel.MonsterBossCurHp;

            if(_clanPveAreaModel.MyMaxDmg <= 0) {
                _quickBtn.DisableButton(LocalizationManager.GetTranslation("ClanPveNodamageYet"));
            }
            else {
                _quickBtn.EnableButton();
            }

            _teamBtn.SetActive(_clanPveAreaModel.IsTeamArea() ? true : false);
            _startBtnGroup.SetActive(_clanPveAreaModel.MonsterBossCurHp > 0 ? true : false);
            _defeatedLabel.enabled = _clanPveAreaModel.MonsterBossCurHp <= 0 ? true : false;

            _uIScrollRect.SetElementAmount(_fightAwards.Count);
            _uIScrollRect_Talent.SetElementAmount(_talentList.Count);
            _uIScrollRect_Debuff.SetElementAmount(_debuffList.Count);

            LoadObject<GameObject>(_clanPveAreaModel.FightBgPath, _effectBgParent, null, OnLoadObjectCompleted);
            UIManager.GetInstance().RtManager.Load(_clanPveAreaModel.MonsterPath, _clanPveAreaModel.MonsterScale, _clanPveAreaModel.FightRTCameraPosGap, RtPrefabLoadCompleted);
        }

        private void Init() {
            _closeBtn?.Setup(ClickCloseBtn);
            _startBtn?.Setup(ClickStartBtn);
            _quickBtn?.Setup(ClickQuickBtn);
            _teamBtn?.Setup(ClickTeamBtn);

            _talentInfoBtn?.onClick?.AddListener(ClickTalentInfoBtn);

            DisplayTalentInfo = false;
            
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _uIScrollRect_Talent.Initialize(_controller);
            _uIScrollRect_Talent.onItemVisiable = OnTalentItemVisiable;

            _uIScrollRect_Debuff.Initialize(_controller);
            _uIScrollRect_Debuff.onItemVisiable = OnDebuffItemVisiable;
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
                    DBug.LogError($"UIGuildPveEntryView.RTPrefabLoadCompleted: uiError _rtImageMonster 为空");
                    return;
                }

                try {
                    _rImageMonster.texture = toRenderTexture.GetRenderTexture();
                    _rImageMonster.color = Color.white;
                }
                catch (Exception e) {
                    DBug.LogError($"UIGuildPveEntryView.RTPrefabLoadCompleted: e.msg = [{e.Message}]; e.trace = [{e.StackTrace}]");
                }
            }
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickStartBtn() {
            (_clickEvent as IViewEvent)?.ClickStartBtn();
        }

        private void ClickQuickBtn() {
            (_clickEvent as IViewEvent)?.ClickQuickBtn();
        }

        private void ClickTeamBtn() {
            (_clickEvent as IViewEvent)?.ClickTeamBtn();
        }

        private void ClickTalentInfoBtn() {
            if(DisplayTalentInfo == true) {
                DisplayTalentInfo = false;
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var comProp = (item as ComProp);
            comProp?.Initialize();
            comProp?.RefreshData(_fightAwards[index]);
            if(index < _awardDmgList.Count) {
                comProp?.SetNameAndNum(_awardDmgList[index], string.Empty);
            }
        }

        private void OnTalentItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            if(index < _talentList.Count) {
                var talent = _talentList[index];
                var talentItem = (item as UIGuildPveTalentItem);
                talentItem.SetData(talent, OnTalenItemClick);
            }
        }

        private void OnTalenItemClick(ClanPveMonsterTalentData talent) {
            _talentName.SetText(talent.Name);
            _talentDesc.SetText(talent.Desc);
            var lvlDesc = "Lv." + talent.Level;
            if(talent.IsGrowTreePress) {
                lvlDesc += LocalizationManager.GetTranslation("ClanPveInTreePressing");
            }
            _talentLvl.SetText(lvlDesc);
            DisplayTalentInfo = true;
        }

        private void OnDebuffItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            if(index < _debuffList.Count) {
                var debuff = _debuffList[index];
                var guildBossBuffItem = (item as UIGuildBossMainBuffItem);
                guildBossBuffItem?.SetData(LocalizationManager.GetTranslation(debuff.Desc), debuff.Arrow);
            }
        }
    }
}
