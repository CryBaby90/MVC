using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicItem : UIScrollElement {
        [SerializeField] Image _emptyImage;
        [SerializeField] Image _addImage;
        [SerializeField] Text _lockCondition;
        [SerializeField] Image _lockImage;
        [SerializeField] LongPressButton _longPressButton;
        [SerializeField] UIRedPointItem _redPoint;
        [SerializeField] UIElementDragonRelicSkillItem _relicItem;

        RelicPosModel _model;
        Action<UIScrollElement, RelicPosModel> _action;
        Action<RelicPosModel> _pointerUpAction;
        bool _isLongPress = false;

        public override void OnStart() {
            base.OnStart();

            _longPressButton.onLongPress = OnLongPress;
            _longPressButton.onPointerDown = OnPointerDown;
            _longPressButton.onPointerUp = OnPointerUp;
        }

        public void SetData(RelicPosModel posModel, Action<UIScrollElement, RelicPosModel> action) {
            _action = action;
            _redPoint.SetParam(-2, -2);

            UpdateData(posModel);
        }

        public void SetRedpoint(int posId, int squadId) {
            _redPoint.SetParam(posId, squadId);
        }

        public void SetPointUpAction(Action<RelicPosModel> action) {
            _pointerUpAction = action;
        }

        private void OnLongPress() {
            if (_model.Unlock && _model.RealRelicID != 0) {
                if(_action != null) {
                    _action.Invoke(this, _model);
                }
                _isLongPress = true;
                SoundManager.Instance.Play("tap_button");
            }   
        }

        private void OnPointerDown() {
            _isLongPress = false;
        }

        private void OnPointerUp(bool isLongPress) {
            if(!_isLongPress || !_model.Unlock || _model.RealRelicID == 0) {
                if(_pointerUpAction != null) {
                    _pointerUpAction.Invoke(_model);
                }
                SoundManager.Instance.Play("tap_button");
            }
            _isLongPress = false;
        }

        private void UpdateData(RelicPosModel posModel) {
            _model = posModel;
            _lockCondition.enabled = !posModel.Unlock;
            _lockImage.enabled = !posModel.Unlock;
            _emptyImage.enabled = false;
            _addImage.enabled = false;
            _relicItem.gameObject.SetActive(false);
            if (posModel.Unlock) {
                if (posModel.RealRelicID == 0) {
                    _emptyImage.enabled = true;
                    _addImage.enabled = true;
                }
                else {
                    _relicItem.gameObject.SetActive(true);
                    if (posModel.RelicData.RelicType == Datap.RelicType.KRelicTypeAirspaceRelic) {
                        _relicItem.SetNormalRelic(posModel.RelicConfig, posModel.FramePath);
                    }
                    else if(posModel.RelicData.RelicType == Datap.RelicType.KRelicTypeDragonRelic) {
                        _relicItem.SetDragonRelic(posModel.DragonRelic, false, false);
                    }
                    else if(posModel.RelicData.RelicType == Datap.RelicType.KRelicTypeComboRelic) {
                        _relicItem.SetDragonRelic(posModel.DragonRelic, false, true);
                    }
                }
            }
            else {
                _lockCondition.SetText(posModel.LockTip);
                _emptyImage.enabled = true;
            }   
        }
    }
}
