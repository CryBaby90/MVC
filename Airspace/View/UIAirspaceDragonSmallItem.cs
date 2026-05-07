using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceDragonSmallItem : UIScrollElement {
        [SerializeField] private Image _imgFrame;
        [SerializeField] private Image _imgBgIcon;
        [SerializeField] private Image _imgIcon;
        [SerializeField] private Button _button;
        [SerializeField] private Image _order;
        [SerializeField] private CanvasGroup _orderCanvansGroup;
        [SerializeField] private CanvasGroup _equipedCanvansGroup;
        [SerializeField, VarArray(3)] List<Sprite> _orderSprite;
        [SerializeField] private UIRedPointItem _uIRedPoint;

        ElementDragonModel _dragonModel;
        UnityAction<UIScrollElement, ElementDragonModel> _action;

        public void SetData(ElementDragonModel model) {
            _dragonModel = model;

            _imgFrame.SetSprite(Utility.GameUtility.Item.GetQualityFrame(model.Quality));
            _imgIcon.SetSprite(model.Icon);
            _imgBgIcon.SetSprite(Utility.GameUtility.Item.GetElementDragonHeadBgImagePath((int)model.ElementType));
            _orderCanvansGroup.alpha = 0;
            _uIRedPoint.SetData(ERedPointId.AirspaceEmptyEquip, -2, -2);
        }

        public void ShowOrderImage(int selectIndex) {
            if (_dragonModel == null) return;
            if (m_index <= 2) {
                _order.SetSprite(_orderSprite[selectIndex - 1]);
                _orderCanvansGroup.alpha = 1;
                _uIRedPoint.SetData(ERedPointId.AirspaceEmptyEquip, -1, _dragonModel.Id);
            }
            else {
                _orderCanvansGroup.alpha = 0;
                _uIRedPoint.SetData(ERedPointId.AirspaceEmptyEquip, -1, -1);
            } 
        }

        public void ShowEquipedImage() {
            _equipedCanvansGroup.alpha = 1;
        }

        public void HideEquipedImage() {
            _equipedCanvansGroup.alpha = 0;
        }

        public void SetClickAction(UnityAction<UIScrollElement, ElementDragonModel> action) {
            _action = action;
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(OnClick);
        }

        private void OnClick() {
            if (_action != null) {
                _action(this, _dragonModel);
            }
            SoundManager.Instance.Play("tap_button");
        }

        public int GetDragonID() {
            return _dragonModel != null ? _dragonModel.Id : 0;
        }

        public void Show(bool show) {
            m_canvasGroup.alpha = show ? 1 : 0;
        }
    }
}
