using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.UI.Widgets;
using HotFix_Project.Model;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPVEAreaView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickNodeBtn(ClanPveAreaModel clanPveAreaModel);

            void ClickBroadcastBtn();
            void ClickInspireBtn();
            void ClickRankBtn();
            void ClickTaskBtn();
            void ClickShopBtn();
            void ClickSwitchBtn();
            void ClickGiftBtn();
            void ClickGuildBtn();
        }

        [SerializeField] UIButton _closeBtn;
        [SerializeField] UIInfoTime _infoTime;
        [SerializeField] Text _broadcastText;
        [SerializeField] Text _areaName;
        [SerializeField] UIInfoTime _inspireInfoTime;
        [SerializeField] Text _inspireBtnText;
        [SerializeField] Animator _ani;
        [SerializeField] UIRedPointItem _taskRedpoint;
        [SerializeField] UIRedPointItem _giftRedpoint;

        [SerializeField] GameObject _areaPanel;
        [SerializeField] GameObject _finalPanel;
        [SerializeField] UIInfoButton _uiInfoBtn;

        [Header("普通节点")]
        [SerializeField, VarArray(9)] List<UIGuildPVEAreaNode> _nodes;
        [Header("Boss节点")]
        [SerializeField, VarArray(2)] List<UIGuildPVEAreaNode> _bossNodes;

        [Header("主题图片")]
        [SerializeField] Image _bgImage;

        [Header("Button")]
        [SerializeField] UIButton _broadcastBtn;
        [SerializeField] UIButton _inspireBtn;
        [SerializeField] UIButton _rankBtn;
        [SerializeField] UIButton _taskBtn;
        [SerializeField] UIButton _shopBtn;
        [SerializeField] UIButton _switchBtn;
        [SerializeField] UIButton _giftBtn;
        [SerializeField] UIButton _guideBtn;

        ClanPveMapModel _mapModel;
        IReadOnlyList<ClanPveAreaModel> _areaModels;
        private Vector3 _bossNode1_StartPos = Vector3.zero;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if(param is UIParam<ClanPveMapModel, IReadOnlyList<ClanPveAreaModel>> uiParam) {
                UpdateView(uiParam.Value1, uiParam.Value2);
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.Dispose();
            _broadcastBtn?.Dispose();
            _inspireBtn?.Dispose();
            _rankBtn?.Dispose();
            _taskBtn?.Dispose();
            _shopBtn?.Dispose();
            _switchBtn?.Dispose();
            _giftBtn?.Dispose();
            _guideBtn?.Dispose();
        }

        protected override void OnVisible() {
            base.OnInVisible();
            _ani.SetTrigger("Show");
        }

        public void OnClanPveMessage(string message) {
            Utility.GameUtility.ControlText(message, _broadcastText);
        }

        public void UpdateView(ClanPveMapModel mapModel, IReadOnlyList<ClanPveAreaModel> areaModels) {
            _mapModel = mapModel;
            _areaModels = areaModels;

            if(_mapModel != null) {
                _uiInfoBtn?.SetData(_mapModel.ActivityModel?.IntroductionTitle ?? string.Empty, _mapModel.ActivityModel?.IntroductionContent ?? string.Empty);
                _taskRedpoint?.SetParam(-1, mapModel.ActivityId);
                _giftRedpoint?.SetParam(-1, mapModel.ActivityId);

                _areaName.SetText(LocalizationManager.GetTranslation("ClanPveFirstMapTitle") + _mapModel.MapName);
                _bgImage.SetSprite(_mapModel.MapBg);
                if(_mapModel.ActivityModel != null) {
                    _infoTime.Init(_mapModel.ActivityModel.FrozenTime);
                }
                if (_mapModel.ClanPveNodeType == Table.EClanPveNodeType.ClanPveNodeTypeEnded) {
                    _finalPanel.SetActive(true);
                    _areaPanel.SetActive(false);
                    _ani.SetBool("Final", true);

                    if (0 < areaModels.Count) {
                        var model = _areaModels[0];
                        var node = _bossNodes[0];
                        if (model.ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusDone) {
                            node.gameObject.SetActive(false);
                        }
                        else {
                            node.gameObject.SetActive(true);
                            _bossNodes[0].SetData(model, OnAreaClick);
                        }
                    }
                    if (1 < areaModels.Count) {
                        var model = _areaModels[1];
                        var node = _bossNodes[1];
                        if (_areaModels[0].ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusDone) {
                            node.gameObject.transform.localPosition = new Vector3(_bossNode1_StartPos.x, _bossNode1_StartPos.y - 365, _bossNode1_StartPos.z);
                        }
                        else {
                            node.gameObject.transform.localPosition = _bossNode1_StartPos;
                        }
                        _bossNodes[1].SetData(_areaModels[1], OnAreaClick);
                    }
                }
                else {
                    _finalPanel.SetActive(false);
                    _areaPanel.SetActive(true);
                    _ani.SetBool("Final", false);

                    for (int i = 0; i < _nodes.Count; ++i) {
                        if(i < areaModels.Count) {
                            _nodes[i].SetData(_areaModels[i], OnAreaClick);
                        }
                    }
                }

                if(areaModels.Count > 0 && _nodes.Count > 0 && areaModels[0].ClanPveAreaType == Table.EClanPveAreaType.ClanPveAreaTypeTransfer) {
                    _nodes[0].gameObject.SetActive(false); //第一个传送节点暂时先关闭，没什么用
                }
            }
        }

        public void UpdateInspireTimeInfo(ulong timeStamp) {
            _inspireInfoTime?.gameObject?.SetActive(false);
            if (timeStamp > 0) {
                var curTime = TimeManager.Instance.GetServerTimeSeconds();
                if(curTime < timeStamp) {
                    _inspireInfoTime?.Init(timeStamp);
                    _inspireInfoTime?.gameObject?.SetActive(true);
                    _inspireBtnText?.SetText(LocalizationManager.GetTranslation("ClanPveInspiring"));
                    return;
                }
            }
            _inspireBtnText?.SetText(LocalizationManager.GetTranslation("ClanPveInspire"));
        }

        private void OnAreaClick(ClanPveAreaModel areaModel) {
            (_clickEvent as IViewEvent)?.ClickNodeBtn(areaModel);
        }

        private void Init() {
            _closeBtn?.Setup(ClickCloseBtn);
            _broadcastBtn?.Setup(ClickBroadcastBtn);
            _inspireBtn?.Setup(ClickInspireBtn);
            _rankBtn?.Setup(ClickRankBtn);
            _taskBtn?.Setup(ClickTaskBtn);
            _shopBtn?.Setup(ClickShopBtn);
            _switchBtn?.Setup(ClickSwitchBtn);
            _giftBtn?.Setup(ClickGiftBtn);
            _guideBtn?.Setup(ClickGuildBtn);

            if (_bossNodes.Count >= 2) {
                _bossNode1_StartPos = _bossNodes[1].gameObject.transform.localPosition;
            }

            _inspireInfoTime?.SetEndAction(OnTimeOut);
        }

        private void OnTimeOut() {
            _inspireInfoTime?.gameObject?.SetActive(false);
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickBroadcastBtn() {
            (_clickEvent as IViewEvent)?.ClickBroadcastBtn();
        }

        private void ClickInspireBtn() {
            (_clickEvent as IViewEvent)?.ClickInspireBtn();
        }

        private void ClickRankBtn() {
            (_clickEvent as IViewEvent)?.ClickRankBtn();
        }

        private void ClickTaskBtn() {
            (_clickEvent as IViewEvent)?.ClickTaskBtn();
        }

        private void ClickShopBtn() {
            (_clickEvent as IViewEvent)?.ClickShopBtn();
        }

        private void ClickSwitchBtn() {
            (_clickEvent as IViewEvent)?.ClickSwitchBtn();
        }

        private void ClickGiftBtn() {
            (_clickEvent as IViewEvent)?.ClickGiftBtn();
        }

        private void ClickGuildBtn() {
            (_clickEvent as IViewEvent)?.ClickGuildBtn();
        }
    }
}

