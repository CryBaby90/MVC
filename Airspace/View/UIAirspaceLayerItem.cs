using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static HotFix_Project.UI.View.TaskAwardButton;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceLayerItem : UIScrollElement, ITutorialNode {
        [SerializeField] Image _icon;
        [SerializeField] Text _lvl;
        [SerializeField] TaskDailyAwardButton _taskDailyAwardButton;
        [SerializeField] Text _star;
        [SerializeField] Image _starImage;
        [SerializeField] Text _lockText;
        [SerializeField] Image _lockImage;
        [SerializeField] CanvasGroup _bgLightGroup;
        [SerializeField] CanvasGroup _lvlGroup;
        [SerializeField] CanvasGroup _rewardGroup;

        [SerializeField] CanvasGroup _bgMask;
        [SerializeField] Text _comingSoon;
        [SerializeField] Button _button;
        [SerializeField] UIRedPointItem _redPoint;

        [SerializeField] string _defultIcon;

        UnityAction<AirSpaceOneLayerModel> _taskAction;
        UnityAction<AirSpaceOneLayerModel> _clickAction;
        UnityAction _emptyAction;
        AirSpaceOneLayerModel _layerModel;

        public override void OnStart() {
            base.OnStart();

            _taskDailyAwardButton.SetClickEvent(OnClickTaskAwardButton);
            _button.AddListener(OnClick);
        }

        public void SetData(AirSpaceOneLayerModel layerModel, UnityAction<AirSpaceOneLayerModel> clickAction, UnityAction<AirSpaceOneLayerModel> taskAction) {
            ClearAction();
            this._clickAction = clickAction;
            this._taskAction = taskAction;
            this._layerModel = layerModel;

            _redPoint.SetParam(-1, (long)layerModel.ID);

            _lvlGroup.alpha = 1;
            _rewardGroup.alpha = 1;
            _comingSoon.enabled = false;

            _bgMask.alpha = layerModel.LayerStatus == EAirspaceOneLayerStatus.Lock ? 1 : 0;
            _lvl.SetText(layerModel.Layer.ToString());
            _icon.SetSprite(layerModel.LayerConfig.Entrance_path);
            if (layerModel.LayerStatus != EAirspaceOneLayerStatus.Lock) {
                _star.SetText($"{layerModel.Star}/{layerModel.MaxStar}");
                _star.enabled = true;
                _starImage.enabled = true;
                _lockText.enabled = false;
                _lockImage.enabled = false;
            }
            else {
                _star.enabled = false;
                _starImage.enabled = false;
                _lockText.enabled = true;
                _lockImage.enabled = true;
            }

            ChestState chestState = ChestState.Idle;
            if (layerModel.TotalTaskStatus == ETaskStatus.Unlock) {
                chestState = ChestState.Idle;
            }
            else if (layerModel.TotalTaskStatus == ETaskStatus.InProgress) {
                chestState = ChestState.Idle;
            }
            else if (layerModel.TotalTaskStatus == ETaskStatus.Done) {
                chestState = ChestState.Ready;
            }
            else if (layerModel.TotalTaskStatus == ETaskStatus.GotAward) {
                chestState = ChestState.Over;
            }
            _taskDailyAwardButton.RefreshState(chestState, 0);
        }

        public void SetComingSoon(UnityAction action) {
            ClearAction();
            this._layerModel = null;
            this._emptyAction = action;
            _lvlGroup.alpha = 0;
            _rewardGroup.alpha = 0;
            _bgMask.alpha = 0;
            _comingSoon.enabled = true;
            _icon.SetSprite(_defultIcon);
        }

        private void ClearAction() {
            this._clickAction = null;
            this._taskAction = null;
            this._emptyAction = null;
        }

        private void OnClickTaskAwardButton() {
            if(_taskAction != null && _layerModel != null) {
                _taskAction.Invoke(_layerModel); 
            }
        }

        private void OnClick() {
            if (_clickAction != null && _layerModel != null) {
                _clickAction.Invoke(_layerModel);
                SoundManager.Instance.Play("tap_button");
            }
            if (_emptyAction != null) {
                _emptyAction.Invoke();
                SoundManager.Instance.Play("tap_button");
            }
        }

        public void Select(bool select) {
            _bgLightGroup.alpha = select ? 1 : 0;
        }

        string ITutorialNode.GetNodeParam(){
            return _layerModel == null ? string.Empty : _layerModel.Layer.ToString();
        }
    }
}
