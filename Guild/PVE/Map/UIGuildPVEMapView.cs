using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPVEMapView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickAreaBtn(ClanPveMapModel mapModel);
        }

        [SerializeField] UIButton _closeBtn;

        #region Area
        [Header("Area1")]
        [SerializeField] Image _areaSelect1;
        [SerializeField] Image _areaIcon1;
        [SerializeField] Text _areaName1;
        [SerializeField] Image _areaBossIcon1;
        [SerializeField] GameObject _areaBossKilled1;
        [SerializeField] GameObject _areaUnlock1;
        [SerializeField] Image _areaMask1;
        [SerializeField] UIButton _areaBtn1;
        [SerializeField] UIRedPointItem _redPoint1;

        [Header("Area2")]
        [SerializeField] Image _areaSelect2;
        [SerializeField] Image _areaIcon2;
        [SerializeField] Text _areaName2;
        [SerializeField] Image _areaBossIcon2;
        [SerializeField] GameObject _areaBossKilled2;
        [SerializeField] GameObject _areaUnlock2;
        [SerializeField] Image _areaMask2;
        [SerializeField] UIButton _areaBtn2;
        [SerializeField] UIRedPointItem _redPoint2;

        [Header("Area3")]
        [SerializeField] Image _areaSelect3;
        [SerializeField] Image _areaIcon3;
        [SerializeField] Text _areaName3;
        [SerializeField] Image _areaBossIcon3;
        [SerializeField] GameObject _areaBossKilled3;
        [SerializeField] GameObject _areaUnlock3;
        [SerializeField] Image _areaMask3;
        [SerializeField] UIButton _areaBtn3;
        [SerializeField] UIRedPointItem _redPoint3;

        [Header("Area4")]
        [SerializeField] Image _areaSelect4;
        [SerializeField] Image _areaIcon4;
        [SerializeField] Text _areaName4;
        [SerializeField] Image _areaBossIcon4;
        [SerializeField] GameObject _areaBossKilled4;
        [SerializeField] GameObject _areaUnlock4;
        [SerializeField] Image _areaMask4;
        [SerializeField] UIButton _areaBtn4;
        [SerializeField] UIRedPointItem _redPoint4;

        [Header("Area5")]
        [SerializeField] Image _areaSelect5;
        [SerializeField] Image _areaIcon5;
        [SerializeField] Text _areaName5;
        [SerializeField] Image _areaBossIcon5;
        [SerializeField] GameObject _areaBossKilled5;
        [SerializeField] GameObject _areaUnlock5;
        [SerializeField] Image _areaMask5;
        [SerializeField] UIButton _areaBtn5;
        [SerializeField] UIRedPointItem _redPoint5;

        [Header("Area6")]
        [SerializeField] Image _areaSelect6;
        [SerializeField] Image _areaIcon6;
        [SerializeField] Text _areaName6;
        [SerializeField] Image _areaBossIcon6;
        [SerializeField] GameObject _areaBossKilled6;
        [SerializeField] GameObject _areaUnlock6;
        [SerializeField] Image _areaMask6;
        [SerializeField] UIButton _areaBtn6;
        [SerializeField] UIRedPointItem _redPoint6;
        #endregion

        private IReadOnlyList<ClanPveMapModel> _mapList;
        private List<Image> _areaSelectLs = new List<Image>(6);
        private List<Image> _areaIconLs = new List<Image>(6);
        private List<Text> _areaNameLs = new List<Text>(6);
        private List<Image> _areaBossIconLs = new List<Image>(6);
        private List<GameObject> _areaBossKilledLs = new List<GameObject>(6);
        private List<GameObject> _areaUnlockLs = new List<GameObject>(6);
        private List<Image> _areaMaskLs = new List<Image>(6);
        private List<UIButton> _areaBtns = new List<UIButton>(6);
        private List<UIRedPointItem> _redPointList = new List<UIRedPointItem>(6);

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<IReadOnlyList<ClanPveMapModel>> uiParam) {
                _mapList = uiParam.Value;
                UpdateView();
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.Dispose();

            foreach (var btn in _areaBtns) {
                btn?.Dispose();
            }
        }

        private void Init() {
            _closeBtn?.Setup(ClickCloseBtn);

            #region InitList
            _areaSelectLs.Add(_areaSelect1);
            _areaSelectLs.Add(_areaSelect2);
            _areaSelectLs.Add(_areaSelect3);
            _areaSelectLs.Add(_areaSelect4);
            _areaSelectLs.Add(_areaSelect5);
            _areaSelectLs.Add(_areaSelect6);

            _areaIconLs.Add(_areaIcon1);
            _areaIconLs.Add(_areaIcon2);
            _areaIconLs.Add(_areaIcon3);
            _areaIconLs.Add(_areaIcon4);
            _areaIconLs.Add(_areaIcon5);
            _areaIconLs.Add(_areaIcon6);

            _areaNameLs.Add(_areaName1);
            _areaNameLs.Add(_areaName2);
            _areaNameLs.Add(_areaName3);
            _areaNameLs.Add(_areaName4);
            _areaNameLs.Add(_areaName5);
            _areaNameLs.Add(_areaName6);

            _areaBossIconLs.Add(_areaBossIcon1);
            _areaBossIconLs.Add(_areaBossIcon2);
            _areaBossIconLs.Add(_areaBossIcon3);
            _areaBossIconLs.Add(_areaBossIcon4);
            _areaBossIconLs.Add(_areaBossIcon5);
            _areaBossIconLs.Add(_areaBossIcon6);

            _areaBossKilledLs.Add(_areaBossKilled1);
            _areaBossKilledLs.Add(_areaBossKilled2);
            _areaBossKilledLs.Add(_areaBossKilled3);
            _areaBossKilledLs.Add(_areaBossKilled4);
            _areaBossKilledLs.Add(_areaBossKilled5);
            _areaBossKilledLs.Add(_areaBossKilled6);

            _areaUnlockLs.Add(_areaUnlock1);
            _areaUnlockLs.Add(_areaUnlock2);
            _areaUnlockLs.Add(_areaUnlock3);
            _areaUnlockLs.Add(_areaUnlock4);
            _areaUnlockLs.Add(_areaUnlock5);
            _areaUnlockLs.Add(_areaUnlock6);

            _areaMaskLs.Add(_areaMask1);
            _areaMaskLs.Add(_areaMask2);
            _areaMaskLs.Add(_areaMask3);
            _areaMaskLs.Add(_areaMask4);
            _areaMaskLs.Add(_areaMask5);
            _areaMaskLs.Add(_areaMask6);

            _areaBtns.Add(_areaBtn1);
            _areaBtns.Add(_areaBtn2);
            _areaBtns.Add(_areaBtn3);
            _areaBtns.Add(_areaBtn4);
            _areaBtns.Add(_areaBtn5);
            _areaBtns.Add(_areaBtn6);

            _redPointList.Add(_redPoint1);
            _redPointList.Add(_redPoint2);
            _redPointList.Add(_redPoint3);
            _redPointList.Add(_redPoint4);
            _redPointList.Add(_redPoint5);
            _redPointList.Add(_redPoint6);
            #endregion

            for (int i = 0; i < _areaBtns.Count; ++i) {
                int areaIndex = i;
                _areaBtns[i]?.Setup(() => {
                    if(_mapList != null && areaIndex < _mapList.Count) {
                        (_clickEvent as IViewEvent)?.ClickAreaBtn(_mapList[areaIndex]);
                    }
                });
            }
        }

        public void UpdateView() {
            if (_mapList == null) return;

            for (int i = 0; i < _mapList.Count; ++i) {
                var mapModel = _mapList[i];
                if(i < _areaNameLs.Count) {
                    _areaNameLs[i].SetText(mapModel.MapName);
                }
                if(i < _areaBossIconLs.Count) {
                    _areaBossIconLs[i].SetSprite(mapModel.MapBossIcon);
                    _areaBossIconLs[i].gameObject.SetActive(mapModel.ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusNone ? false : true);
                }
                if(i < _areaBossKilledLs.Count) {
                    _areaBossKilledLs[i].SetActive(mapModel.BossKilled());
                }
                if(i < _areaMaskLs.Count) {
                    _areaMaskLs[i].enabled = mapModel.ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusNone ? true : false;
                }
                if(i < _areaUnlockLs.Count) {
                    _areaUnlockLs[i].SetActive(mapModel.ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusNone ? true : false);
                }
                if(i < _areaSelectLs.Count) {
                    _areaSelectLs[i].enabled = mapModel.ClanPveNodeStatus == Datap.ClanPveNodeStatus.KClanPveNodeStatusDone ? true : false;
                }
                if(i < _redPointList.Count) {
                    _redPointList[i].SetParam(-1, mapModel.MapId);
                }
            }
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
