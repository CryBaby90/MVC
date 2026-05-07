using Csp;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildLevelUpView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn();
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] Text _lvlText;
        [SerializeField] Text _curLvl;
        [SerializeField] Text _curAtt;
        [SerializeField] Text _curAtt2;
        [SerializeField] Text _nextLvl;
        [SerializeField] Text _nextAtt;
        [SerializeField] Text _nextAtt2;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIButton _confirmBtn;
        [SerializeField] GameObject _effect1;
        [SerializeField] GameObject _effect2;
        [SerializeField] GameObject _effect3;

        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        RoleClanTask _roleClanTask;
        int _maxExp;
        int _curLevel;
        int _maxLevel = int.MaxValue;
        bool _enoughProp = true;

        public struct LvlUpItem {
            public IPropModel PropModel;
            public int Count;
            public long CurCount;
        }

        List<LvlUpItem> _lvlUpItems = new List<LvlUpItem>();

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if (param is UIParam<RoleClanTask> uiParam) {
                UpdatePanel(uiParam.Value);
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();

            _processSlider.onValueChanged.RemoveAllListeners();
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);

            _processSlider.onValueChanged.AddListener((float value) => {
                _processImage.enabled = value == 0 ? false : true;
            });
        }

        public void UpdatePanel(RoleClanTask roleClanTask) {
            this._roleClanTask = roleClanTask;

            _lvlText.SetText("Lv." + _roleClanTask.Level.ToString());
            _maxExp = 0;
            var clanLvlTable = TableManager.GetInstance().GetTableItem<ClanTask_Level>(_roleClanTask.Level);
            if(clanLvlTable != null) {
                _curLevel = clanLvlTable.Level;
                _maxLevel = clanLvlTable.Level;
                _maxExp = clanLvlTable.Exp;
                _curLvl.SetText("Lv." + clanLvlTable.Level);
                var desc = clanLvlTable.AdditionDesc.Split(',');
                var param = clanLvlTable.Param.Split(',');
                if(desc != null && desc.Length >= 2 && param != null && param.Length >= 2) {
                    _curAtt.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation(desc[0]), param[0]));
                    _curAtt2.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation(desc[1]), param[1]));
                }
            }
            clanLvlTable = TableManager.GetInstance().GetTableItem<ClanTask_Level>(_roleClanTask.Level + 1);
            if(clanLvlTable != null) {
                _maxLevel = clanLvlTable.Level;
                _maxExp = clanLvlTable.Exp;
                _nextLvl.SetText("Lv." + clanLvlTable.Level);
                var desc = clanLvlTable.AdditionDesc.Split(',');
                var param = clanLvlTable.Param.Split(',');
                if (desc != null && desc.Length >= 2 && param != null && param.Length >= 2) {
                    _nextAtt.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation(desc[0]), param[0]));
                    _nextAtt2.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation(desc[1]), param[1]));
                }

                _lvlUpItems.Clear();
                _lvlUpItems.Capacity = clanLvlTable.Cost.Length;
                foreach (var item in clanLvlTable.Cost) {
                    LvlUpItem lvlUpItem = new LvlUpItem() {
                        PropModel = new PropModel(item[0], 0),
                        Count = item[1],
                        CurCount = PropDataManager.Instance.GetUserPropCount(item[0])
                    };
                    if(lvlUpItem.CurCount < lvlUpItem.Count) {
                        _enoughProp = false;
                    }
                    _lvlUpItems.Add(lvlUpItem);
                }
                _uIScrollRect.SetElementAmount(_lvlUpItems.Count);
            }
            _processText.SetText($"{_roleClanTask.Exp}/{_maxExp}");
            _processSlider.value = _maxExp;
            _processSlider.maxValue = _maxExp;
            _processSlider.value = _roleClanTask.Exp;
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            if(_curLevel >= _maxLevel) {
                LogPanel.Log(LocalizationManager.GetTranslation("ReachedMaxLevel"));
                return;
            }
            if (!_enoughProp) {
                LogPanel.Log(LocalizationManager.GetTranslation("LackOfProps"));
                return;
            }
            if (_roleClanTask.Exp < _maxExp) {
                var errCode = (int)CSErrorCode.KCserrorClanTaskLevelExpNotEnough;
                LogPanel.Log(LocalizationManager.GetTranslation("ErrorCode" + errCode.ToString()));
                return;
            }
            _effect1.SetActive(false);
            _effect2.SetActive(false);
            _effect3.SetActive(false);
            _effect1.SetActive(true);
            _effect2.SetActive(true);
            _effect3.SetActive(true);
            (_clickEvent as IViewEvent)?.ClickConfirmBtn();
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var costItem = (item as UIGuildLevelUpCostItem);
            costItem?.SetData(_lvlUpItems[index]);
        }
    }
}
