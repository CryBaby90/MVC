using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRelicEditItem : UIScrollElement, ITutorialNode {
        [SerializeField] Text _typeText;
        [SerializeField] Image _dragonIcon;
        [SerializeField] CanvasGroup _typeGroup;
        [SerializeField] CanvasGroup _tick;
        [SerializeField] LongPressButton _longPressButton;
        [SerializeField] UIElementDragonRelicSkillItem _relicItem;

        EditRelicModel _relicModel;
        Action<EditRelicModel> _selectAction;
        int _curDragonId = 0;
        EAirspaceRelicType _relicType = EAirspaceRelicType.AirspaceRelicTypeNone;

        Action<EditRelicModel> _relicInfoAction;

        public override void OnStart() {
            base.OnStart();

            _longPressButton.onLongPress = OnLongPress;
            _longPressButton.onPointerUp = OnPointerUp;
        }

        public override void Disable() {
            base.Disable();
            _relicModel = default;
        }

        private void OnLongPress() {
            if(_relicInfoAction != null) {
                _relicInfoAction.Invoke(_relicModel);
            }
            SoundManager.Instance.Play("tap_button");
        }

        private void OnPointerUp(bool isLongPress) {
            if (!isLongPress && _selectAction != null) {
                _selectAction.Invoke(_relicModel);
            }
            SoundManager.Instance.Play("tap_button");
        }

        public void SetData(EditRelicModel relicModel, int curDragonId = 0, EAirspaceRelicType relicType = EAirspaceRelicType.AirspaceRelicTypeNone) {
            this._curDragonId = curDragonId;
            this._relicType = relicType;
            UpdateData(relicModel);
        }

        public void SetSelectAction(Action<EditRelicModel> selectAction) {
            this._selectAction = selectAction;
        }

        public void SetRelicInfoAction(Action<EditRelicModel> action) {
            this._relicInfoAction = action;
        }

        public void UpdateData(EditRelicModel relicModel) {
            this._relicModel = relicModel;
            _relicItem.ShowMask(false);
            _typeGroup.alpha = 0;
            _tick.alpha = 0;
            _dragonIcon.enabled = false;
            _relicItem.gameObject.SetActive(false);
            if (relicModel.AirspaceRelicID != 0) {
                _relicItem.gameObject.SetActive(true);
                if (relicModel.RelicData.RelicType == Datap.RelicType.KRelicTypeAirspaceRelic) {
                    _relicItem.SetNormalRelic(relicModel.RelicConfig, relicModel.FramePath);
                }
                else if (relicModel.RelicData.RelicType == Datap.RelicType.KRelicTypeDragonRelic) {
                    _relicItem.SetDragonRelic(relicModel.DragonRelic, false, false);
                }
                else if (relicModel.RelicData.RelicType == Datap.RelicType.KRelicTypeComboRelic) {
                    _relicItem.SetDragonRelic(relicModel.DragonRelic, false, true);
                }
            }

            if (relicModel.DragonID != 0) {
                _relicItem.ShowMask(true, showLock: false);
                if (relicModel.DragonID != _curDragonId) {
                    var dragonTable = TableManager.GetInstance().GetTableItem<ElementDragon_Dragon>(relicModel.DragonID);
                    if (dragonTable != null) {
                        _dragonIcon.enabled = true;
                        _dragonIcon.SetSprite(dragonTable.Bubble);
                    }
                }
                else {
                    if(relicModel.PosType == _relicType) {
                        _tick.alpha = 1;
                    }
                    else {
                        if (relicModel.PosType == EAirspaceRelicType.AirspaceRelicTypeStarting) {
                            _typeGroup.alpha = 1;
                            _typeText.SetText($"<color=#99FF21>{LocalizationManager.GetTranslation("CarriedRelic")}</color>");
                        }
                        else if (relicModel.PosType == EAirspaceRelicType.AirspaceRelicTypeSubstitute) {
                            _typeGroup.alpha = 1;
                            _typeText.SetText($"<color=#1CD7FF>{LocalizationManager.GetTranslation("RandomRelic")}</color>");
                        }
                    }
                }
            }
        }

        public string GetNodeParam() {
            return _relicModel.AirspaceRelicID != default ? _relicModel.AirspaceRelicID.ToString() : string.Empty;
        }
    }
}

