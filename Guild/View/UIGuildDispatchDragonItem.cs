using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildDispatchDragonItem : UIScrollElement {
        [SerializeField] private Image _imgFrame;
        [SerializeField] private Image _imgBgIcon;
        [SerializeField] private Image _imgIcon;
        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _mask;
        [SerializeField] private CanvasGroup _tick;
        [SerializeField] private CanvasGroup _tips;

        ElementDragonModel _dragonModel;
        UnityAction<int> _action;

        public void SetData(ElementDragonModel model) {
            _dragonModel = model;

            _imgFrame.SetSprite(Utility.GameUtility.Item.GetQualityFrame(model.Quality));
            _imgIcon.SetSprite(model.Icon);
            _imgBgIcon.SetSprite(Utility.GameUtility.Item.GetElementDragonHeadBgImagePath((int)model.ElementType));
        }

        public void SetClickAction(UnityAction<int> action) {
            _action = action;
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(OnClick);
        }

        private void OnClick() {
            if (_action != null) {
                _action(_dragonModel.Id);
            }
            SoundManager.Instance.Play("tap_button");
        }

        public void Select(int dragonId) {
            if(this._dragonModel != null && dragonId == this._dragonModel.Id) {
                _mask.alpha = 1;
                _tick.alpha = 1;
            }
            else {
                _mask.alpha = 0;
                _tick.alpha = 0;
            }
        }

        public void Used(bool isUsed) {
            if(isUsed) {
                _mask.alpha = 1;
                _tips.alpha = 1;
            }
            else {
                _mask.alpha = 0;
                _tips.alpha = 0;
            }
        }
    }
}

