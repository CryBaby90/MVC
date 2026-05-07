using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildMemberItem : UIScrollElement {
        [SerializeField] RectTransform _rect;
        [SerializeField] UIHeadView _headView;
        [SerializeField] Text _name;
        [SerializeField] Text _post;
        [SerializeField] Text _time;
        [SerializeField] Image _postIcon;
        [SerializeField] UIButton _postTipsBtn;
        [SerializeField] RectTransform _postTipsRect;
        [SerializeField] Text _liveness;
        [SerializeField] UIButton _livenessTipsBtn;
        [SerializeField] RectTransform _livenessTipsRect;

        [SerializeField] float minWidth; 
        [SerializeField] float maxWidth; //925

        StringBuilder sb = new StringBuilder();
        GuildMemberModel _memberModel;

        Action<GuildMemberModel, RectTransform> _livenessClickAction;

        public override void OnStart() {
            base.OnStart();
            _postTipsBtn?.Setup(ClickPost);
            _livenessTipsBtn?.Setup(ClickLiveness);
        }

        private void ClickLiveness() {
            if(_livenessClickAction != null && _memberModel != null) {
                _livenessClickAction.Invoke(_memberModel, _livenessTipsRect);
            }
        }

        private void ClickPost() {
            if (_memberModel == null) return;
            UIManager.Instance.OpenUI<UIBubbleTextController>(new UIParam<string, string, RectTransform>(_memberModel.PostDesc, _memberModel.PostName, _postTipsRect));
        }

        public void SetLivenessClickAction(Action<GuildMemberModel, RectTransform> action) {
            _livenessClickAction = action;
        }

        public void SetData(GuildMemberModel memberModel, UIScrollRect scrollRect, bool larger = false) {
            this._memberModel = memberModel;
            if(larger) {
                _rect.sizeDelta = new Vector2(maxWidth, _rect.rect.height);
            }
            else {
                _rect.sizeDelta = new Vector2(minWidth, _rect.rect.height);
            }
            sb.Clear();
            _headView.SetData(memberModel, uIScrollRect: scrollRect, index: m_index);
            _name.SetText(memberModel.Name);
            _post.SetText(LocalizationManager.GetTranslation("Position") + memberModel.PostName);
            sb.Clear();
            if (memberModel.AfkTime == 0 || memberModel.Uid == (ulong)PlayerDataManager.Instance.UID) {
                sb.Append("<color=#208A2A>");
                sb.Append(LocalizationManager.GetTranslation("Online"));
                sb.Append("</color>");
            }
            else {
                sb.Append("<color=#67768D>");
                float timeGap = TimeManager.Instance.GetServerTimeSeconds() - memberModel.AfkTime;
                if (timeGap < 3600) { //分钟
                    timeGap = (float)Math.Ceiling(timeGap / 60);
                    sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("MinuteAgo"), timeGap));
                }
                else if (timeGap >= 3600 && timeGap < 86400) { //小时
                    timeGap = (float)Math.Floor(timeGap / 3600);
                    sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("HourAgo"), timeGap));
                }
                else if (timeGap >= 86400) { //天
                    timeGap = (float)Math.Floor(timeGap / 86400);
                    if (timeGap > 7)
                        timeGap = 7;
                    sb.Append(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("DayAgo"), timeGap));
                }
                sb.Append("</color>");
            }
            _time.SetText(sb.ToString());
            _liveness.SetText(memberModel.PeriodLiveness.ToFoldString());
            _postIcon.SetSprite(memberModel.PostIcon);
            _postIcon.gameObject.SetActive(!string.IsNullOrEmpty(memberModel.PostIcon) ? true : false);
        }
    }
}
