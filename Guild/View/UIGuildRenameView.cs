using Datap;
using HotFix_Project.Model;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildRenameView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickButtonConfirm(string content);
        }

        [SerializeField] private InputField _inputField;

        [SerializeField] UIButton _buttonConfirm;
        [SerializeField] Text _InputTextCount;
        [SerializeField] GameObject _btnText;
        [SerializeField] Text _btnNum;
        [SerializeField] Image _btnIcon;
        [SerializeField] UIButton _closedBtn;

        const ushort maxTextLenth = (ushort)ClanMisc.KClanMiscMaxName;
        StringBuilder sb = new StringBuilder();

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if (param is UIParam<int, int> uiParam) {
                var propID = uiParam.Value1;
                var count = uiParam.Value2;
                if (propID != -1 && count != -1) {
                    var table = TableManager.GetInstance().GetTableItem<Table.PropPool_Sheet_Prop>(propID);
                    _btnIcon.SetSprite(table.Icon);
                    if (PropDataManager.Instance.GetUserPropCount(propID) >= count) {
                        _btnNum.SetText($"<color=#FFFFFF>{count}</color>");
                    }
                    else {
                        _btnNum.SetText($"<color=#FF0000>{count}</color>");
                    }
                    _btnText.SetActive(false);
                    _btnNum.gameObject.SetActive(true);
                    _btnIcon.gameObject.SetActive(true);
                }
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _buttonConfirm?.Dispose();
            _closedBtn?.Dispose();
            _inputField.onValueChanged.RemoveListener(OnInputFieldChanged);
        }

        private void Init() {
            _buttonConfirm.Setup(ClickButtonConfirm);
            _closedBtn.Setup(ClickClosedBtn);
            OnInputFieldChanged(string.Empty);
            _inputField.onValueChanged.AddListener(OnInputFieldChanged);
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
                LogPanel.Log(LocalizationManager.GetTranslation("NameEmpty"));
                return false;
            }
            return true;
        }

        private void ClickButtonConfirm() {
            if (!ContentCheck()) return;

            (_clickEvent as IViewEvent)?.ClickButtonConfirm(_inputField.text);
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void OnInputFieldChanged(string content) {
            //if (HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text) > 0) {
                sb.Clear();
                if (HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text) > HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth)) {
                    sb.Append("(<color=#AD0909>");
                    sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text));
                    sb.Append("</color>/");
                    sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth));
                    sb.Append(")");
                }
                else {
                    sb.Append("(");
                    sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text));
                    sb.Append("/");
                    sb.Append(HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth));
                    sb.Append(")");
            }

             _InputTextCount.SetText(sb.ToString());
            }
        //}
    }
}

