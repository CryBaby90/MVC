using Datap;
using HotFix_Project.Model;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveAreaLockTipsView : UIPopWindow {
        [SerializeField] UIButton _closeBtn;
        [SerializeField] RectTransform _bgRect; //699 489
        [SerializeField] Text _titleText;
        [SerializeField] GameObject _condition2;

        [Header("Condition1")]
        [SerializeField] Text _nameCondition1;
        [SerializeField] Text _progressCondition1;
        [SerializeField] GameObject _progressGo1;
        [SerializeField] Transform _nameRect1;

        [Header("Condition2")]
        [SerializeField] Text _nameCondition2;
        [SerializeField] Text _progressCondition2;
        [SerializeField] GameObject _progressGo2;
        [SerializeField] Transform _nameRect2;

        private float _initNameRectPosY1;

        public struct ViewData {
            public string Title;
            public bool PreAreas;
            public IPropModel UnlockItem;
            public long CurItemCount;
        }

        ViewData _viewData;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if(param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                UpdateView();
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closeBtn?.Dispose();
        }

        private void Init() {
            _closeBtn?.Setup(ClickCloseBtn);

            _initNameRectPosY1 = _nameRect1.localPosition.y;
        }

        private void ClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void UpdateView() {
            _titleText.SetText(_viewData.Title);
            _condition2.SetActive(false);
            _bgRect.sizeDelta = new Vector2(_bgRect.sizeDelta.x, 489);
            _nameRect1.localPosition = new Vector3(_nameRect1.localPosition.x, _initNameRectPosY1, _nameRect1.localPosition.z);
            if (_viewData.UnlockItem != null) {
                _nameCondition1.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("AreaOpenCond2"), _viewData.UnlockItem.Num, _viewData.UnlockItem.Name)); 
                _progressCondition1.SetText($"{_viewData.CurItemCount}/{_viewData.UnlockItem.Num}");
                _progressGo1.SetActive(true);
                if (_viewData.PreAreas) {
                    _condition2.SetActive(true);
                    _bgRect.sizeDelta = new Vector2(_bgRect.sizeDelta.x, 699);
                    _nameCondition2.SetText(LocalizationManager.GetTranslation("AreaOpenCond3"));
                }
            }
            else {
                _nameCondition1.SetText(LocalizationManager.GetTranslation("AreaOpenCond3"));
                _nameRect1.localPosition = new Vector3(_nameRect1.localPosition.x, 0, _nameRect1.localPosition.z);
                _progressGo1.SetActive(false);
            }
        }
    }
}

