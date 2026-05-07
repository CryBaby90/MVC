using Datap;
using HotFix_Project.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveMessageView : UIGuildLogView {
        public interface ISubViewEvent : IViewEvent {
            void ClickSendBtn(string message);
        }

        [SerializeField] CanvasGroup _noTips;
        [SerializeField] InputField _inputField;
        [SerializeField] Text _inputTextCount;
        [SerializeField] UIButton _sendBtn;

        const ushort maxTextLenth = (ushort)ClanPveMisc.KClanPveMiscMaxMessageCont;
        StringBuilder sb = new StringBuilder();

        protected override void Init() {
            base.Init();

            _sendBtn?.Setup(ClickSendBtn);
            _inputField.onValueChanged.AddListener(OnInputFieldChanged);
            _inputTextCount.SetText($"0/{HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth)}");
        }

        protected override void OnClose() {
            base.OnClose();

            _sendBtn?.Dispose();
            _inputField.onValueChanged.RemoveAllListeners();
        }

        public override void UpdateView(IReadOnlyList<IGuildRecord> recordList) {
            base.UpdateView(recordList);
            _uIScrollVarietyRect.ScrollToItem(recordList.Count - 1);
            _noTips.alpha = recordList.Count > 0 ? 0 : 1;
        }

        private void ClickSendBtn() {
            if (ContentCheck()) {
                (_clickEvent as ISubViewEvent)?.ClickSendBtn(_inputField.text);
                _inputField.text = string.Empty;
            }
        }

        private bool ContentCheck() {
            if (!string.IsNullOrEmpty(_inputField.text)) {
                if (HotFix_Project.Utility.GameUtility.GlobalUtility.NewGetBytesCustomRuleCount(_inputField.text) > HotFix_Project.Utility.GameUtility.GlobalUtility.GetFixMaxTextLength(maxTextLenth)) {
                    LogPanel.Log(LocalizationManager.GetTranslation("TextLimit"));
                    return false;
                }
            }
            else {
                LogPanel.Log(LocalizationManager.GetTranslation("NoContent"));
                return false;
            }
            return true;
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
    }
}

