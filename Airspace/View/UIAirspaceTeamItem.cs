using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


namespace HotFix_Project.UI.View {
    public partial class UIAirspaceTeamItem : UIScrollElement {
        [SerializeField] UIButton _addBtn;
        [SerializeField] Text _name;
        [SerializeField] UIAirspaceDragonItem _dragonItem;
        [SerializeField] Image _arrow;
        [SerializeField] UIButton _unselectBtn;
        [SerializeField] UIRedPointItem _uIRedPoint;

        UnityAction _action;
        int _order;
        IElementDragonModel _dragonModel;

        public void SetData(IElementDragonModel dragonModel) {
            this._dragonModel = dragonModel;
            if(_arrow != null) {
                _arrow.enabled = true;
            }
            _dragonItem?.gameObject?.SetActive(false);
            if (_dragonModel != null) {
                _dragonItem?.gameObject?.SetActive(true);
                _dragonItem?.SetData(_dragonModel);
            }
            else {
                HideDragonItem();
            }
        }

        public void SetAttrInfo(string icon, long value) {
            _dragonItem?.SetAttrInfo(icon, value);
        }

        public void SetOrder(int order, bool showRedDot = false) {
            this._order = order;
            if (showRedDot) {
                _uIRedPoint?.gameObject?.SetActive(true);
                _uIRedPoint?.SetParam(-1, order);
            }
            else
                _uIRedPoint?.gameObject?.SetActive(false);
            _name?.SetText(LocalizationManager.GetTranslation($"Room{order}Name"));
        }

        public void HideDragonItem() {
            _dragonItem?.gameObject?.SetActive(false);
        }

        public void UseAddBtn(UnityAction action) {
            this._action = action;
            _addBtn?.Setup(ClickAddBtn);
        }

        public void UseUnselectBtn(UnityAction<int> action) {
            _unselectBtn?.Setup(() => {
                if (action != null) {
                    action(_order);
                }
            });
        }

        public void ShowUnselectBtn(bool show) {
            show = show && _dragonModel != null;
            _unselectBtn?.gameObject?.SetActive(show);
        }

        public void ClickAddBtn() {
            if (_action != null) {
                _action.Invoke();
            }
        }

        public void HideArrow() {
            if(_arrow != null) {
                _arrow.enabled = false;
            }
        }

        public void ShowRec(bool isShow) {
            _dragonItem?.ShowRec(isShow);
        }

        public void ShowAssist(bool isShow) {
            _dragonItem?.ShowAssist(isShow);
        }

        public void Select(bool select) {
            _dragonItem?.Select(select, showSelectIcon: false);
        }

        public IElementDragonModel GetDragonModel() {
            return _dragonModel;
        }
    }
}
