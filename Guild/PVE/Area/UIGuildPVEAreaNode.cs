using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HotFix_Project.UI.Widgets;
using UnityEngine.UI;
using HotFix_Project.Model;
using System;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPVEAreaNode : UIScrollElement {
        [SerializeField] Image _bg;
        [SerializeField] Image _icon;
        [SerializeField] Image _teamIcon;
        [SerializeField] Slider _processSlider;
        [SerializeField] GameObject _countPanel;
        [SerializeField] Text _countText;
        [SerializeField] Image _mask;
        [SerializeField] Image _maskIcon;
        [SerializeField] UIButton _btn;
        [SerializeField] string _deathIcon;

        ClanPveAreaModel _areaModel;
        Action<ClanPveAreaModel> _action;

        public override void OnStart() {
            base.OnStart();

            _btn?.Setup(OnClick);
        }

        public override void OnDestroy() {
            base.OnDestroy();
            _btn?.Dispose();
        }

        private void OnClick() {
            if(_action != null && _areaModel != null) {
                _action.Invoke(_areaModel);
            }
        }

        public void SetData(ClanPveAreaModel areaModel, Action<ClanPveAreaModel> action) {
            _areaModel = areaModel;
            _action = action;

            _bg.SetSprite(_areaModel.MapStage);
            _mask.SetSprite(_areaModel.MapStage);
            _icon.SetSprite(areaModel.StageIcon);
            _maskIcon.SetSprite(areaModel.StageIcon);

            _mask.gameObject.SetActive(false);
            _countPanel.SetActive(false);
            _processSlider.gameObject.SetActive(false);
            if (areaModel.ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusNone) {
                _mask.gameObject.SetActive(true);
            }

            if(areaModel.ClanPveAreaType == Table.EClanPveAreaType.ClanPveAreaTypeFight) {
                _processSlider.value = areaModel.MonsterMaxHp;
                _processSlider.maxValue = areaModel.MonsterMaxHp;
                _processSlider.value = areaModel.MonsterBossCurHp;
                _processSlider.gameObject.SetActive(areaModel.ClanPveNodeStatus != Datap.ClanPveNodeStatus.KClanPveNodeStatusNone && areaModel.MonsterBossCurHp > 0);

                if(areaModel.MonsterBossCurHp <= 0) {
                    _icon.SetSprite(_deathIcon);
                    _maskIcon.SetSprite(_deathIcon);
                }
            }
            else if(areaModel.ClanPveAreaType == Table.EClanPveAreaType.ClanPveAreaTypeCollect) {
                _countPanel.SetActive(true);
                var max = areaModel.GetCollectPlotMaxCount();
                var cur = max - areaModel.GetCollectPlotDoneCount();
                if(cur <= 0) {
                    cur = 0;
                }
                _countText.SetText($"{cur}/{max}");

                var clanPveModel = GuildDataManager.GetInstance().MyGuild?.ClanPveModel;
                var clanTeamBuff = clanPveModel?.GetMyPveGroupModel()?.OgnData?.BuffPoint;
                var isEnoughTeam = clanTeamBuff?.AreaId == areaModel.AreaId && clanTeamBuff.MapId == areaModel.MapId;
                if(_teamIcon != null) {
                    _teamIcon.enabled = isEnoughTeam;
                }
            }
        }
    }
}
