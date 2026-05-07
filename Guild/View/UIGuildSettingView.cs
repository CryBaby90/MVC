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
    public partial class UIGuildSettingView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(GuildInfo info);
            void ClickChangeIconBtn(int headId);
            void ClickRenameBtn();
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;
        [Header("基础信息")]
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _name;
        [SerializeField] UIButton _changeIconButton;
        [SerializeField] UIButton _renameButton;

        [Header("入会条件")]
        [SerializeField] UIButton _leftBtn_AuditType;
        [SerializeField] UIButton _rightBtn_AuditType;
        [SerializeField] Text _auditTypeText;

        [Header("入会等级")]
        [SerializeField] UIButton _leftBtn_LevelRequire;
        [SerializeField] UIButton _rightBtn_LevelRequire;
        [SerializeField] Text _levelRequireText;

        [Header("公会宣言")]
        [SerializeField] InputField _inputField;
        [SerializeField] Text _inputTextCount;

        public struct GuildInfo {
            public int HeadID;
            public int LevelRequire;
            public ClanAuditType ClanAuditType;
            public string Introduce;

            public bool Equals(GuildInfo other) {
                bool result = false;
                if (this.HeadID == other.HeadID && this.LevelRequire == other.LevelRequire
                    && this.ClanAuditType == other.ClanAuditType && this.Introduce == other.Introduce) {
                    result = true;
                }
                return result;
            }
        }

        GuildInfo _preInfo;
        GuildInfo _curInfo;

        List<int> _requireLvlList;
        int _requireLvlIndex;
        int RequireLvlIndex {
            get { return _requireLvlIndex; }
            set {
                if (_requireLvlList == null) return;
                if (_requireLvlIndex == value) return;
                _requireLvlIndex = value;
                if (_requireLvlIndex < 0) {
                    _requireLvlIndex = _requireLvlList.Count - 1;
                }
                else if (_requireLvlIndex > _requireLvlList.Count - 1) {
                    _requireLvlIndex = 0;
                }
                var level = _requireLvlList[_requireLvlIndex];
                _curInfo.LevelRequire = level;
                _levelRequireText.SetText(level.ToString());
            }
        }

        int _auditTypeIndex;
        int AuditTypeIndex { 
            get { return _auditTypeIndex; }
            set {
                if (_auditTypeIndex == value) return;
                _auditTypeIndex = value;
                if(_auditTypeIndex <= (int)ClanAuditType.KClanAuditTypeNone) {
                    _auditTypeIndex = (int)ClanAuditType.KClanAuditTypeNotAllowed;
                }
                else if(_auditTypeIndex >(int)ClanAuditType.KClanAuditTypeNotAllowed) {
                    _auditTypeIndex = (int)ClanAuditType.KClanAuditTypeNone + 1;
                }
                _curInfo.ClanAuditType = (ClanAuditType)_auditTypeIndex;
                switch (_curInfo.ClanAuditType) {
                    case ClanAuditType.KClanAuditTypeAll: {
                            _auditTypeText.SetText(LocalizationManager.GetTranslation("AllowJoin"));
                        }
                        break;
                    case ClanAuditType.KClanAuditTypeVerify: {
                            _auditTypeText.SetText(LocalizationManager.GetTranslation("JoinAfterVerification"));
                        }
                        break;
                    case ClanAuditType.KClanAuditTypeNotAllowed: {
                            _auditTypeText.SetText(LocalizationManager.GetTranslation("RejectJoin"));
                        }
                        break;
                }
            }
        }

        const ushort maxTextLenth = (ushort)ClanMisc.KClanMiscMaxIntroduce;
        StringBuilder sb = new StringBuilder();

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<GuildModel> uiParam) {
                var guildModel = uiParam.Value;
                _preInfo = new GuildInfo() {
                    HeadID = guildModel.HeadID,
                    LevelRequire = guildModel.RequireLevel,
                    ClanAuditType = guildModel.AuditType,
                    Introduce = guildModel.Introduce,
                };
                _curInfo = new GuildInfo() {
                    HeadID = guildModel.HeadID,
                    LevelRequire = guildModel.RequireLevel,
                    ClanAuditType = guildModel.AuditType,
                    Introduce = guildModel.Introduce,
                };
                _auditTypeIndex = (int)guildModel.AuditType;
                var hardCode = TableManager.GetInstance().GetTableItem<HardCode_CommonHardCode>((int)EHardCodeActionType.HardCodeActionTypeClanJoinCondition);
                if (hardCode != null && hardCode.List != null && hardCode.List.Count > 0 && hardCode.Action == EHardCodeActionType.HardCodeActionTypeClanJoinCondition) {
                    _requireLvlList = hardCode.List;
                    for (int i = 0; i < _requireLvlList.Count; ++i) {
                        if (_preInfo.LevelRequire == _requireLvlList[i]) {
                            RequireLvlIndex = i;
                            break;
                        }
                    }
                }
                else {
                    DBug.LogError("【UIGuildSettingView】ClanJoinCondition err");
                }
                UpdatePanel(guildModel);
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();

            _changeIconButton?.Dispose();
            _renameButton?.Dispose();
            _leftBtn_AuditType?.Dispose();
            _rightBtn_AuditType?.Dispose();
            _leftBtn_LevelRequire?.Dispose();
            _rightBtn_LevelRequire?.Dispose();

            _inputField.onValidateInput -= OnInput;
            _inputField.onValueChanged.RemoveAllListeners();
        }

        private void Init() {
            _closedBtn?.Setup(ClickClosedBtn);
            _confirmBtn?.Setup(ClickConfirmBtn);

            _changeIconButton?.Setup(ClickChangeIconBtn);
            _renameButton?.Setup(ClickRenameBtn);
            _leftBtn_AuditType?.Setup(ClickLeftAuditBtn);
            _rightBtn_AuditType?.Setup(ClickRightAuditBtn);
            _leftBtn_LevelRequire?.Setup(ClickLeftLvlRequireBtn);
            _rightBtn_LevelRequire?.Setup(ClickRightLvlRequireBtn);

            OnInputFieldChanged(string.Empty);
            _inputField.onValidateInput += OnInput;
            _inputField.onValueChanged.AddListener(OnInputFieldChanged);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            if (!ContentCheck()) return;
            _curInfo.Introduce = _inputField.text;
            if (!_curInfo.Equals(_preInfo)) {
                (_clickEvent as IViewEvent)?.ClickConfirmBtn(_curInfo);
            }
            else {
                ClickClosedBtn();
            }
        }

        private void ClickChangeIconBtn() {
            (_clickEvent as IViewEvent)?.ClickChangeIconBtn(_curInfo.HeadID);
        }

        private void ClickRenameBtn() {
            (_clickEvent as IViewEvent)?.ClickRenameBtn();
        }

        private void ClickLeftAuditBtn() {
            --AuditTypeIndex;
        }

        private void ClickRightAuditBtn() {
            ++AuditTypeIndex;
        }

        private void ClickLeftLvlRequireBtn() {
            --RequireLvlIndex;
        }

        private void ClickRightLvlRequireBtn() {
            ++RequireLvlIndex;
        }

        public void UpdateGuildHead(int headId, string path) {
            _curInfo.HeadID = headId;
            _guildHead.SetIcon(path);
        }

        public void UpdateGuildName(string name) {
            _name.SetText(name);
        }

        private void UpdatePanel(GuildModel guildModel) {
            if (guildModel == null) {
                DBug.LogError("【UIGuildApply】 UpdatePanel GuildModel is NULL");
                return;
            }

            _guildHead.SetIcon(guildModel.HeadIcon);
            UpdateGuildName(guildModel.Name);
            _auditTypeText.SetText(guildModel.AuditName);
            _levelRequireText.SetText(guildModel.RequireLevel.ToString());
            _inputField.text = guildModel.Introduce;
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

        private char OnInput(string text, int charIndex, char addedChar) {
            if (addedChar == '\n' || addedChar == '\r') {
                return '\0';
            }

            return addedChar;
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
