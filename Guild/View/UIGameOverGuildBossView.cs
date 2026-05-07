using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace HotFix_Project.UI.View {
    public partial class UIGameOverGuildBossView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickClosedBtn();
        }

        public struct ViewData {
            public long HPOnBegin;
            public long DmgOther;
            public long Dmg;
            public long MaxHP;
            public long CurHP;
            public bool Killed;
            public IReadOnlyList<IPropModel> PropList;
        }

        [SerializeField] Button _closedBtn;
        [SerializeField] Text _titleText;
        [SerializeField] Text _dmgText;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] GameObject _hpInfoPanel;

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        ViewData _viewData;
        Tween _tween;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if(param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                UpdataView();
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.RemoveAllListeners();
            if(_tween != null) {
                _tween.Kill();
                _tween = null;
            }
        }

        private void Init() {
            _closedBtn?.AddListener(ClickClosedBtn);

            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;
        }

        private void UpdataView() {
            if(_viewData.Killed && _viewData.MaxHP != -1) {
                _titleText.SetText(LocalizationManager.GetTranslation("ClanBossKillBoss"));
            }
            else {
                _titleText.SetText(LocalizationManager.GetTranslation("ClanBossChallengeOver"));
            }
            if(_viewData.MaxHP != -1) {
                _processText.SetText($"{_viewData.CurHP.ToFoldString_MK()}/{_viewData.MaxHP.ToFoldString_MK()}");
                _processSlider.value = _viewData.MaxHP;
                _processSlider.maxValue = _viewData.MaxHP;
                _processSlider.value = _viewData.HPOnBegin - _viewData.DmgOther;
                _tween = _processSlider.DOValue(_viewData.CurHP, 1f).SetDelay(1f).SetUpdate(true).OnComplete(()=> {
                    _tween = null;
                });
                _hpInfoPanel.SetActive(true);
            }
            else {
                _hpInfoPanel.SetActive(false);
            }
            _dmgText.SetText(_viewData.Dmg.ToFoldString_MK());
            _uIScrollRect.SetElementAmount(_viewData.PropList.Count);
        }

        public void ClickClosedBtn() {
            (_clickEvent as IViewEvent)?.ClickClosedBtn();
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var comProp = (item as ComProp);
            comProp?.Initialize();
            comProp?.RefreshData(_viewData.PropList[index]);
        }
    }
}
