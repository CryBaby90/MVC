using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicTag : UIScrollElement {
        [SerializeField] Image _icon;
        [SerializeField] Button _btn;
        [SerializeField] Text _count;
        [SerializeField] Text _bottomText;
        [SerializeField] CanvasGroup _allGroup;
        [SerializeField] CanvasGroup _select;
        [SerializeField] Image _selectImage;
        [SerializeField] Color _unselectColor;
        [SerializeField] Image _recommendImage;

        AirspaceRelicTagModel _tagModel;
        UnityAction<AirspaceRelicTagModel> _action;

        public override void OnStart() {
            base.OnStart();
            _btn.RemoveAllListeners();
            _btn.AddListener(Click);
            _selectImage.DOFade(0.4f, 1f).SetEase(Ease.Flash, 2, 0).SetLoops(-1);
        }

        private void Click() {
            if (_action != null && _tagModel != null) {
                _action.Invoke(_tagModel);
            }
            SoundManager.Instance.Play("tap_button");
        }

        public void SetData(AirspaceRelicTagModel tag, UnityAction<AirspaceRelicTagModel> action) {
            this._action = action;
            this._tagModel = tag;
            _icon.enabled = false;
            _count.enabled = false;
            _bottomText.enabled = false;
            _allGroup.alpha = 0;
            if (tag.TagType == EAirspaceRelicTagType.All) {
                _allGroup.alpha = 1;
            }
            else {
                _icon.enabled = true;
                _icon.SetSprite(tag.Icon);
                if (tag.ComboCount > 0) {
                    _bottomText.enabled = true;
                    if (tag.ComboCount < tag.ComboRate) {
                        _bottomText.SetText(tag.ComboCount + "/" + tag.ComboRate);
                    }
                    else {
                        _bottomText.SetText("Lv." + Mathf.Floor(tag.ComboCount / tag.ComboRate));
                        _count.SetText(tag.ComboCount.ToString());
                        _count.enabled = true;
                    }
                }
            }
        }

        public void OnlyShowCount() {
            _count.enabled = false;
            _bottomText.SetText(this._tagModel.ComboCount.ToString());
        }

        public void ShowRecommend(bool show) {
            _recommendImage.enabled = show;
        }

        public void Select(AirspaceRelicTagModel curTagModel) {
            if (curTagModel != null) {
                if(curTagModel.TagName == _tagModel.TagName) {
                    _select.alpha = 1;
                    _count.color = Color.white;
                    _bottomText.color = Color.white;
                }
                else {
                    _select.alpha = 0;
                    _count.color = _unselectColor;
                    _bottomText.color = _unselectColor;
                }
            }
        }
    }
}

