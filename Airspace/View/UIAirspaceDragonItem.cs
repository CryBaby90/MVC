using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceDragonItem : UIScrollElement {
        [SerializeField] private Image _imgFrame;
        [SerializeField] private Image _imgBgIcon;
        [SerializeField] private Image _imgIcon;
        [SerializeField] private Image _imgRec;
        [SerializeField] private Text _textLv;
        [SerializeField] private Image _attrIcon;
        [SerializeField] private Button _button;
        [SerializeField] private UIButton _unselectBtn;
        [SerializeField] private Image _order;
        [SerializeField] private CanvasGroup _orderCanvansGroup;
        [SerializeField, VarArray(3)] List<Sprite> _orderSprite;
        [SerializeField][VarArray(6)] private List<Image> _imageStarList;
        [SerializeField] private Sprite _activeStar;
        [SerializeField] private Sprite _emptyStar;
        [SerializeField] private CanvasGroup _selectGroup;
        [SerializeField] private Image _assistTag;
        IElementDragonModel _model;

        int _selectOrder = -1;
        bool _active = false;

        public override void OnStart()
        {
            base.OnStart();
            ShowRec(false);
        }

        public void SetData(IElementDragonModel model) {
            _model = model;
            _imgFrame.SetSprite(Utility.GameUtility.Item.GetQualityFrame(model.Quality));
            _imgIcon.SetSprite(Utility.GameUtility.GetElementDragonIcon(model.Id));
            _textLv.SetText("Lv." + model.Level);
            _imgBgIcon.SetSprite(Utility.GameUtility.Item.GetElementDragonHeadBgImagePath((int)model.ElementType));
            _button.onClick.RemoveAllListeners();
            _unselectBtn.gameObject.SetActive(false);
            for (int i = 0; i < _imageStarList.Count; ++i) {
                if (i < model.Star) {
                    _imageStarList[i].SetSprite(_activeStar);
                }
                else {
                    _imageStarList[i].SetSprite(_emptyStar);
                }
            }
        }

        public void SetAttrInfo(string icon, long value) {
            _textLv?.SetText(value.ToFoldString());
            if(_attrIcon != null) {
                _attrIcon.SetSprite(icon);
                _attrIcon.enabled = true;
            }
        }

        public void SetClickAction(UnityAction<UIScrollElement> action, bool canInactive = true) {
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => {
                if (action != null) {
                    if (canInactive) {
                        action(this);
                    }
                    else {
                        if (!_active) {
                            action(this);
                        }
                    }
                }
                SoundManager.Instance.Play("tap_button");
            });
        }

        public bool ActiveSelf() {
            _active = !_active;
            return _active;
        }

        public void Select(bool select, int order = -1, bool showSelectIcon = true) {
            _active = select;
            _selectOrder = order;
            if (select) {
                if(showSelectIcon) {
                    SetSeletedIcon();
                    _orderCanvansGroup.alpha = 1;
                }
                _selectGroup.alpha = 1;
            }
            else {
                _orderCanvansGroup.alpha = 0;
                _selectGroup.alpha = 0;
            }
        }

        private void SetSeletedIcon() {
            if (_selectOrder >= 1 && _selectOrder - 1 < _orderSprite.Count)
                _order.SetSprite(_orderSprite[_selectOrder - 1]);
        }

        public IElementDragonModel GetModel() {
            return _model;
        }

        public int GetSelectOrder() {
            return _selectOrder;
        }

        public void ShowRec(bool showRec) {
            _imgRec.gameObject.SetActive(showRec);
        }

        public void ShowAssist(bool showAssist) {
            _assistTag?.gameObject.SetActive(showAssist);
        }
    }
}
