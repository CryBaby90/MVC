using Datap;
using DG.Tweening;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UICultivateEditView : UIViewBase, ICultivateView {
        public interface IViewEvent : IViewEventBase {
            void OnOpenSlot(EEquipPart part, EquipSlotModel slotModel, ElementDragonModel selectDragon);
            void OnSkillClick();
            void SelectDragon(ElementDragonModel selectDragon);
            void ClickInfoBtn();
            void OnClickSwitch();
            void OnClickTakeOffAll(ElementDragonModel selectDragon);
            void OnClickWearAll(ElementDragonModel selectDragon);
        }

        [SerializeField] UIButton _takeOffAll;
        [SerializeField] UIButton _wearAll;
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _infoBtn;
        [SerializeField] [VarArray(7)] List<EquipSlotView> _equipSlotViews;
        [SerializeField] UILockButton _skillButton;
        [SerializeField] Image _skillImage;
        [SerializeField] Text _dragonNameText;
        [SerializeField] SpineUIDragonAndRole _dragonAndRole;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] CanvasGroup _selectDragonItemCanvasGroup;
        [SerializeField] UIRedPointItem _skillRedPoint;
        [SerializeField] RectTransform _roleMes;

        [Header("切换方案按钮")]
        [SerializeField] UIButton _buttonSwitch;
        [SerializeField] RectTransform _switchCirRect;
        [SerializeField] Image _switchCirIcon;
        [SerializeField] Text _switchSquadText;
        [SerializeField] Text _switchNormalText;

        [Header("切换方案样式2按钮")]
        [SerializeField] UIButton _buttonSwitch2;
        [SerializeField] Transform _switchButtonStyle2;
        [SerializeField] CanvasGroup _dragonTextCG;
        [SerializeField] CanvasGroup _normalTextCG;
        [SerializeField] RectTransform _switchBarRectT;
        [SerializeField] Text _switchText;
        [SerializeField] CanvasGroup _switchTextCG;

        [Header("附魔Bar")]
        [SerializeField] EnchantBar _enchantBar;
        [SerializeField] float _hasEnchantBgH;
        float _barLeftPos = 0f;
        float _barRightPos = 216f;

        bool _isShowButtonSwitch;
        IReadOnlyList<ElementDragonModel> _dragonList;
        IReadOnlyDictionary<int, int> _dragonDic;
        EDragonSquadUIType _viewType = EDragonSquadUIType.None;
        ElementDragonModel _selectDragon;
        Vector2 _roleMesInitAnchoredPos;
        const float _dragonScrollInitH = 200;
        RectTransform _dragonScrollRectT;
        Vector2 _dragonScrollRectTInitAnchoredPos;
        float _defaultMesBgH;
        bool _squadShowEquipedImage = false;

        // 切换用
        RoleBattleEquipType _curDisplayEquipType;
        Dictionary<int, EquipSlotModel> _slotModelDictCauseNone;
        float _openPos;
        float _closePos = -7;
        float _offestY = 10f;
        Tween _skillBtnTween1;
        Tween _skillBtnTween2;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            Init();

            if (param is UIParam<bool, EDragonSquadUIType, IReadOnlyDictionary<int, int>, IReadOnlyList<ElementDragonModel>, bool> uiParam) {
                _isShowButtonSwitch = uiParam.Value1;
                _viewType = uiParam.Value2;
                _dragonDic = uiParam.Value3;
                _dragonList = uiParam.Value4;
                _squadShowEquipedImage = uiParam.Value5;

                _uIScrollRect.SetElementAmount(_dragonList.Count);
                if (_dragonList.Count > 0) {
                    UpdatePanelCauseDragon(_dragonList[0], true);
                }
                else {
                    UpdatePanelCauseDragon(null, true);
                    DBug.Log("【CultivateEdit】 dragonList is NULL !!!!!!");
                }
            }
            else if(param is UIParam<bool, EDragonSquadUIType, IReadOnlyDictionary<int, int>, IReadOnlyList<ElementDragonModel>, IReadOnlyDictionary<int, EquipSlotModel>, string, bool> uiParam2) {
                _isShowButtonSwitch = uiParam2.Value1;
                _viewType = uiParam2.Value2;
                _dragonDic = uiParam2.Value3;
                _dragonList = uiParam2.Value4;
                _squadShowEquipedImage = uiParam2.Value7;
                _uIScrollRect.SetElementAmount(_dragonList.Count);
                UpdatePanelCauseNone(uiParam2.Value5, uiParam2.Value6, true);
            }

            // 切换按钮(弃用老样式)
            _buttonSwitch.gameObject.SetActive(false);
            _buttonSwitch2.gameObject.SetActive(_isShowButtonSwitch);
            _takeOffAll.Setup(OnTakeOffAllEquipment);
            _wearAll.Setup(OnClickWearAll);
            CalTweenPosition();
            RefreshSwitchButtonChange(true);
        }

        protected override void OnClose() {
            _closedBtn?.Dispose();
            _infoBtn?.Dispose();
            _skillButton?.Dispose();
            foreach (var slotView in _equipSlotViews)
                slotView.Clear();
            base.OnClose();
        }

        private void Init() {
            _dragonAndRole.Init(this, _controller.WindowCanvas, SpineUIDragonPlayMode.ProbabilityOfSwitching, false);
            _dragonAndRole.SetLoadCompleteAction(UpdateDragonAndRoleWeapon);

            _closedBtn?.Setup(ClickClosedBtn);
            _infoBtn?.Setup(ClickInfoBtn);
            _skillButton?.Setup(OnClickSkill);
            _buttonSwitch?.Setup(OnClickSwitch);
            _buttonSwitch2?.Setup(OnClickSwitch);

            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;
            _uIScrollRect.OnCreateItemsComplete = OnCreateItemsComplete;

            _roleMesInitAnchoredPos = _roleMes.anchoredPosition;
            _dragonScrollRectT = _uIScrollRect.gameObject.transform as RectTransform;
            _dragonScrollRectTInitAnchoredPos = _dragonScrollRectT.anchoredPosition;

            for (int i = 0; i < _equipSlotViews.Count; i++) {
                _equipSlotViews[i].Init(this);
            }
        }

        /// <summary>
        /// 记录当前装配类型: 公用 / 专属元素龙 
        /// </summary>
        /// <param name="type"></param>
        public void SetCurDisplayEquipType(RoleBattleEquipType type) {
            _curDisplayEquipType = type;
            RefreshSwitchButtonChange();
        }

        private bool IsDragonEquip() {
            return _curDisplayEquipType.Equals(RoleBattleEquipType.KRoleBattleEquipTypeDragon);
        }

        /// <summary>
        /// 刷新附魔相关
        /// </summary>
        public void RefreshEnchantBar() {
            var show = _enchantBar.SetEnchantbar(_selectDragon != null ? _selectDragon.Id : 0,null);
            if (_defaultMesBgH == 0)
                _defaultMesBgH = _roleMes.sizeDelta.y;
            _roleMes.SetSizeDeltaY(show ? _hasEnchantBgH : _defaultMesBgH);
        }

        /// <summary>
        /// 刷新装备槽位
        /// </summary>
        /// <param name="slotModelDic"></param>
        public void RefreshSlots(IReadOnlyDictionary<int, EquipSlotModel> slotModel, bool rotateSlot) {
            foreach (var item in _equipSlotViews) {
                item.RefreshSlot(slotModel);
                if (rotateSlot) {
                    item.HideCompropLightParticles();
                    item.RotateTween();
                }
            }
        }

        public void OnClickSlot(EEquipPart part, EquipSlotModel slotModel) {
            if (IsDragonEquip()) {
                (_controller as IViewEvent)?.OnOpenSlot(part, slotModel, _selectDragon);
            }
            else {
                (_controller as IViewEvent)?.OnOpenSlot(part, null, null);
            }
        }

        /// <summary>
        /// 其它按钮注册
        /// </summary>
        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }


        void OnClickSkill() {
            (_clickEvent as IViewEvent)?.OnSkillClick();
        }

        private void OnClickSwitch() {
            (_clickEvent as IViewEvent)?.OnClickSwitch();
        }

        /// <summary>
        /// 选择元素龙的滑动列表
        /// </summary>
        private void OnCreateItemsComplete() {
            if (_uIScrollRect.GetElementAmount() > 0) {
                SetBorderPos(_uIScrollRect.GetElemenet(0));
            }
        }

        private void SetBorderPos(UIScrollElement item) {
            if (item != null) {
                _selectDragonItemCanvasGroup.transform.localPosition = item.gameObject.transform.localPosition;
                _selectDragonItemCanvasGroup.alpha = 1;
                _selectDragonItemCanvasGroup.gameObject.transform.SetAsLastSibling();
            }
            else {
                _selectDragonItemCanvasGroup.alpha = 0;
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var dragonModel = _dragonList[index];
            var dragonItem = (item as UIAirspaceDragonSmallItem);
            dragonItem?.SetData(dragonModel);
            if (_dragonDic.TryGetValue(dragonModel.Id, out int selectIndex)) {
                if (_viewType == EDragonSquadUIType.Squad) {
                    if(_squadShowEquipedImage) {
                        dragonItem?.ShowEquipedImage();
                    }
                    else {
                        dragonItem?.ShowOrderImage(selectIndex);
                    }
                }
                else if (_viewType == EDragonSquadUIType.Normal) {
                    dragonItem?.ShowEquipedImage();
                }
            }
            else {
                dragonItem?.HideEquipedImage();
            }

            dragonItem?.SetClickAction(OnClickDragonItem);
        }

        private void OnClickDragonItem(UIScrollElement item, ElementDragonModel model) {
            SetBorderPos(item);
            UpdatePanelCauseDragon(model, false);
        }

        /// <summary>
        /// 元素龙方案 - 刷新面板
        /// </summary>
        /// <param name="dragonModel"></param>
        public void UpdatePanelCauseDragon(ElementDragonModel dragonModel, bool isInitSet = false, bool isRotate = false) {
            if (dragonModel == null) {
                return;
            }

            for (int i = 0; i < _equipSlotViews.Count; i++) {
                _equipSlotViews[i].SetRedPointParam((long)dragonModel.Id);
            }
            _skillRedPoint.SetParam((long)EEquipPart.MaxCount, dragonModel.Id);
            _selectDragon = dragonModel;
            _slotModelDictCauseNone = null;
            _dragonAndRole.SetDragonSpineAsset(dragonModel);
            UpdateDragonAndRoleWeapon();
            (_clickEvent as IViewEvent)?.SelectDragon(dragonModel);
            _dragonNameText.SetText(LocalizationManager.GetTranslation(dragonModel.Name));
            RefreshSlots(_selectDragon.SquadModel.GetEquipSlots(), isRotate);
            RefreshSkill(isRotate: isRotate);
            RefreshAdaptionUI(isInitSet);
            RefreshEnchantBar();
            SetSwitchIcon();
            RefreshWearUI();
        }

        /// <summary>
        /// 公用方案 - 刷新面板
        /// </summary>
        /// <param name="slotModel"></param>
        /// <param name="skillIcon"></param>
        public void UpdatePanelCauseNone(IReadOnlyDictionary<int, EquipSlotModel> slotModel, string skillIcon, bool isInitSet = false, bool isRotate = false) {
            for (int i = 0; i < _equipSlotViews.Count; i++) {
                _equipSlotViews[i].SetRedPointParam((long)-1);
            }
            _skillRedPoint.SetParam((long)EEquipPart.MaxCount, -1);
            _selectDragon = null;
            _slotModelDictCauseNone = slotModel as Dictionary<int, EquipSlotModel>;
            _dragonAndRole.SetDragonSpineAsset(ElementDragonDataManager.GetInstance().GetUseDragon());
            UpdateDragonAndRoleWeapon();
            _dragonNameText.SetText(LocalizationManager.GetTranslation("NormalPlan"));
            RefreshSlots(slotModel, isRotate);
            RefreshSkill(skillIcon, isRotate);
            RefreshAdaptionUI(isInitSet);
            RefreshEnchantBar();
            SetSwitchIcon();
            RefreshWearUI();
        }

        private void RefreshWearUI() {
            _takeOffAll.gameObject.SetActive(_selectDragon != null);
            _wearAll.gameObject.SetActive(_selectDragon != null);
        }

        private void RefreshAdaptionUI(bool isInitSet) {
            _dragonScrollRectT.DOKill();
            _roleMes.DOKill();
            var defaultDuration = isInitSet ? 0f : 0.25f;

            if (_curDisplayEquipType.Equals(RoleBattleEquipType.KRoleBattleEquipTypeNone)) {
                _dragonScrollRectT.DOScaleY(0f, defaultDuration);
                _dragonScrollRectT.DOAnchorPosY(_dragonScrollRectTInitAnchoredPos.y - _dragonScrollInitH, defaultDuration);
                _roleMes.DOAnchorPosY(_roleMesInitAnchoredPos.y - _dragonScrollInitH, defaultDuration);
            }
            else if (_curDisplayEquipType.Equals(RoleBattleEquipType.KRoleBattleEquipTypeDragon)) { 
                _dragonScrollRectT.DOScaleY(1f, defaultDuration);
                _dragonScrollRectT.DOAnchorPosY(_dragonScrollRectTInitAnchoredPos.y, defaultDuration);
                _roleMes.DOAnchorPosY(_roleMesInitAnchoredPos.y, defaultDuration);
            }
        }

        // 刷新 背景页
        private void UpdateDragonAndRoleWeapon() {
            IReadOnlyDictionary<int, EquipSlotModel> slotModelDic = null;
            if (IsDragonEquip()) {
                slotModelDic = _selectDragon.SquadModel.GetEquipSlots();
            }
            else {
                slotModelDic = _slotModelDictCauseNone;
            }

            if (slotModelDic != null) {
                if (slotModelDic.TryGetValue((int)EEquipPart.Weapon, out var weapon)) {
                    if (weapon.Equip != null && weapon.Equip.Id != 0) {
                        _dragonAndRole.SetEquipment(weapon.Equip.GetCom<EquipComponent>());
                        return;
                    }
                }
            }
            _dragonAndRole.SetEquipment(null);
        }

        // 刷新终结技
        public void RefreshSkill(string skillIcon = null, bool isRotate = false) {
            if (IsDragonEquip()) {
                if (_selectDragon.SquadModel.SkillId != 0) {
                    var config = TableManager.GetInstance().GetTableItem<ElementDragon_UltimateSkillCfg>(_selectDragon.SquadModel.SkillId);
                    if (config != null) {
                        _skillImage.enabled = true;
                        _skillImage.SetSprite(config.Icon);
                    }
                }
                else {
                    _skillImage.enabled = false;
                }
            }
            else {
                if (string.IsNullOrEmpty(skillIcon)) {
                    _skillImage.enabled = false;
                }
                else {
                    _skillImage.enabled = true;
                    _skillImage.SetSprite(skillIcon);
                }
            }

            if (_skillImage.enabled) {
                if (isRotate) {
                    if (_skillBtnTween1 != null) {
                        _skillBtnTween1.Kill();
                    }
                    if (_skillBtnTween2 != null) {
                        _skillBtnTween2.Kill();
                    }
                    _skillButton.DisableButton();
                    _skillBtnTween1 = _skillButton.gameObject.transform.DORotate(new Vector3(0, 90f, 0), 0.2f).OnComplete(() => {
                        _skillBtnTween1 = null;

                        _skillBtnTween2 = _skillButton.gameObject.transform.DORotate(new Vector3(0, 0, 0), 0.2f).OnComplete(() => {
                            _skillBtnTween2 = null;

                            _skillButton.EnableButton();
                        });
                    });
                }
            }
        }

        /// <summary>
        /// 切换方案按钮
        /// </summary>
        /// <param name="iconPath"></param>
        public void RefreshSwitchButtonChange(bool isInitSet = false) {
            var defaultDuration = isInitSet ? 0f : 0.25f;
            if (IsDragonEquip()) {
                CloseWithTween(_switchCirRect, defaultDuration);
            }
            else {
                OpenWithTween(_switchCirRect, defaultDuration);
            }
        }

        void OpenWithTween(RectTransform cir, float duration) {
            cir.DOKill();
            cir.DOAnchorPosX(_openPos + _offestY, duration).OnComplete(() => {
                _switchSquadText.enabled = false;
                _switchNormalText.enabled = true;
            });

            _switchText.SetText(LocalizationManager.GetTranslation("NormalPlan"));
            _dragonTextCG.DOKill();
            _normalTextCG.DOKill();
            _switchBarRectT.DOKill();
            _switchBarRectT.DOAnchorPosX(_barRightPos, duration).OnComplete(() => {
                //_dragonTextCG.GetComponent<Text>()?.SetColor("3e8baf");
                //_normalTextCG.GetComponent<Text>()?.SetColor(Color.white);
            });
        }

        void CloseWithTween(RectTransform cir, float duration) {
            cir.DOKill();
            cir.DOAnchorPosX(_closePos, duration).OnComplete(() => {
                _switchSquadText.enabled = true;
                _switchNormalText.enabled = false;
            });

            _switchText.SetText(LocalizationManager.GetTranslation("ElementdragonPlan"));
            _dragonTextCG.DOKill();
            _normalTextCG.DOKill();
            _switchBarRectT.DOKill();
            _switchBarRectT.DOAnchorPosX(_barLeftPos, duration).OnComplete(() => {
                //_dragonTextCG.GetComponent<Text>()?.SetColor(Color.white);
                //_normalTextCG.GetComponent<Text>()?.SetColor("3e8baf");
            });
        }

        void CalTweenPosition() {
            var barWidth = (_buttonSwitch.gameObject.transform as RectTransform).rect.width;
            var cirWidth = _switchCirRect.rect.width;
            _openPos = barWidth - cirWidth;
        }

        public void SetSwitchIcon() {
            string iconPath = Utility.GameUtility.DefaultDragonBubbleIconPath;
            if (IsDragonEquip()) {
                iconPath = Utility.GameUtility.GetElementDragonCircleTipIconPath(_selectDragon);
            }

            _switchCirIcon.SetSprite(iconPath);
        }

        private void OnTakeOffAllEquipment() {
            (_clickEvent as IViewEvent)?.OnClickTakeOffAll(_selectDragon);
        }

        private void OnClickWearAll() {
            (_clickEvent as IViewEvent)?.OnClickWearAll(_selectDragon);
        }
        public void UpdateUIDragonSort() {
            if (_dragonAndRole != null)
                _dragonAndRole.UpdateCanvasSort();
        }
        public void UpdateTierUpEquipment(long equipId) {
            if (_equipSlotViews != null) {
                foreach (var item in _equipSlotViews) {
                    if (item.EquipId == equipId) {
                        item.RefreshTier();
                        break;
                    }
                }
            }
        }
    }
}

