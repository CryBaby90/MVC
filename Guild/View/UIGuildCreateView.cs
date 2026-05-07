using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildCreateView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickYesBtn(string guildName);
            void ClickChangeBtn();
        }
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _yesBtn;
        [SerializeField] UIButton _noBtn;
        [SerializeField] UIButton _changeBtn;
        [SerializeField] UIGuildHead _guildHead;

        [SerializeField] InputField _inputField;
        [SerializeField] Text _inputTextCount;

        [SerializeField] Image _currencyIcon;
        [SerializeField] Text _currencyCount;

        bool _enoughProp = true;

        const ushort maxTextLenth = (ushort)ClanMisc.KClanMiscMaxName;
        StringBuilder sb = new StringBuilder();
        bool _textLock;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            if(param is UIParam<bool> uiParam) {
                _textLock = uiParam.Value;
            }
            Init();
            InitCurrency();
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _yesBtn?.Dispose();
            _noBtn?.Dispose();
            _changeBtn?.Dispose();

            _inputField.onValueChanged.RemoveAllListeners();
        }

        private void Init() {
            _closedBtn.Setup(ClickClosedBtn);
            _noBtn.Setup(ClickClosedBtn);
            _yesBtn.Setup(ClickYesBtn);
            _changeBtn.Setup(ClickChangeBtn);

            if (!_textLock) {
                sb.Clear();
                sb.Append("(");
                sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text));
                sb.Append("/");
                sb.Append(maxTextLenth);
                sb.Append(")");
                _inputTextCount.SetText(sb.ToString());

                _inputField.onValueChanged.AddListener(OnInputFieldChanged);
                OnInputFieldChanged(string.Empty);
            }
            else {
                _inputField.gameObject.SetActive(false);
            }
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickYesBtn() {
            if (!ContentCheck()) return;
            if (!_enoughProp) {
                LogPanel.Log(LocalizationManager.GetTranslation("LackOfProps"));
                return;
            }
            (_clickEvent as IViewEvent)?.ClickYesBtn(_inputField.text);
        }

        private void ClickChangeBtn() {
            (_clickEvent as IViewEvent)?.ClickChangeBtn();
        }

        private void OnInputFieldChanged(string content) {
            if (HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text) > HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth)) {
                sb.Clear();
                sb.Append("(<color=#AD0909>");
                sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text));
                sb.Append("</color>/");
                sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth));
                sb.Append(")");
            }
            else {
                sb.Clear();
                sb.Append("(");
                sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text));
                sb.Append("/");
                sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth));
                sb.Append(")");
            }
            _inputTextCount.SetText(sb.ToString());
        }

        private bool ContentCheck() {
            if (_inputField.text.Contains(" ")
                || _inputField.text.Contains("<")
                || _inputField.text.Contains("\n")) {
                LogPanel.Log(LocalizationManager.GetTranslation("NameCannotUse"));
                return false;
            }
            if (!string.IsNullOrEmpty(_inputField.text)) {
                if (HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text) > HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth)) {
                    LogPanel.Log(LocalizationManager.GetTranslation("NameWordLimit"));
                    return false;
                }
            }
            else {
                if(!_textLock) {
                    LogPanel.Log(LocalizationManager.GetTranslation("NameEmpty"));
                    return false;
                }
            }
            return true;
        }

        public void UpdateGuildIcon(string path) {
            _guildHead.SetIcon(path);
        }

        private void InitCurrency() {
            var hardCode = TableManager.GetInstance().GetTableItem<HardCode_CommonHardCode>((int)EHardCodeActionType.HardCodeActionTypeClanCreateCost);
            if (hardCode != null && hardCode.TList != null && hardCode.TList.Length > 0) {
                var propID = hardCode.TList[0][0];
                var count = hardCode.TList[0][1];
                var propTable = TableManager.GetInstance().GetTableItem<PropPool_Sheet_Prop>(propID);
                if(propTable != null) {
                    _currencyIcon.SetSprite(propTable.Icon);
                    if (PropDataManager.Instance.GetUserPropCount(propID) >= count) {
                        _enoughProp = true;
                        _currencyCount.SetText($"<color=#FFFFFF>{count}</color>");
                    }
                    else {
                        _enoughProp = false;
                        _currencyCount.SetText($"<color=#FF0000>{count}</color>");
                    }
                }
            }
        }
    }
}
