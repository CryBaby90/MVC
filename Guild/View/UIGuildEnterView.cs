using Csp;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildEnterView : UIViewBase {
        public interface IViewEvent : IViewEventBase {
            void ClickRefreshBtn();
            void ClickCreateBtn();
            void ClickSerachBtn(string content);
            void OnGuildItemClick(CSClanBriefData clanBriefData);
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _serachBtn;
        [SerializeField] UIButton _clearBtn;
        [SerializeField] UIButton _refreshBtn;
        [SerializeField] UIButton _createBtn;
        [SerializeField] Text _refreshBtnCDText;
        [SerializeField] Image _refreshBtnMask;

        [SerializeField] InputField _inputField;
        [SerializeField] UIScrollRect _uIScrollRect;

        List<CSClanBriefData> _curList;
        List<CSClanBriefData> _recommendList;

        bool _canRefresh = false;
        float _refreshCDTimer = 0;
        float _timer = 0;
        int _cd = (int)RoleSocialMisc.KRoleSocialMiscRecommandCd;
        int _refreshCD = (int)RoleSocialMisc.KRoleSocialMiscRecommandCd;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _refreshBtn?.Dispose();
            _serachBtn?.Dispose();
            _createBtn?.Dispose();
            _clearBtn?.Dispose();

            _inputField.onValueChanged.RemoveAllListeners();
        }

        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);

            if (!_canRefresh) {
                _refreshCDTimer += Time.deltaTime;
                _timer += Time.deltaTime;
                if (_timer >= 1) {
                    _timer = 0;
                    --_cd;
                    _refreshBtnCDText.SetText(_cd.ToString());
                }
                if (_refreshCDTimer > _refreshCD) {
                    _refreshCDTimer = 0;
                    _timer = 0;
                    _cd = (int)RoleSocialMisc.KRoleSocialMiscRecommandCd;
                    _canRefresh = true;
                    _refreshBtnMask.enabled = false;
                    _refreshBtnCDText.gameObject.SetActive(false);
                    _refreshBtnCDText.SetText(_cd.ToString());
                }
            }
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn?.Setup(ClickClosedBtn);
            _refreshBtn?.Setup(ClickRefreshBtn);
            _serachBtn?.Setup(ClickSerachBtn);
            _createBtn?.Setup(ClickCreateBtn);
            _clearBtn?.Setup(ClickClearBtn);

            _inputField.onValueChanged.AddListener(OnInputFieldChanged);

            _createBtn.gameObject.SetActive(PlayerDataManager.Instance.RoleClanData.ClanId == 0 ? true : false);
        }

        private void OnInputFieldChanged(string content) {
            _clearBtn.gameObject.SetActive(content.Length > 0 ? true : false);
            if (string.IsNullOrEmpty(_inputField.text)) {
                UpdateList(_recommendList);
            }
        }

        public void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickRefreshBtn() {
            if (!_canRefresh) {
                var errCode = (int)CSErrorCode.KCserrorSystemCdlimit;
                LogPanel.Log(LocalizationManager.GetTranslation("ErrorCode" + errCode.ToString()));
                return;
            }
            _canRefresh = false;
            _refreshBtnMask.enabled = true;
            _refreshBtnCDText.gameObject.SetActive(true);
            _inputField.text = "";
            (_clickEvent as IViewEvent)?.ClickRefreshBtn();
        }

        private void ClickSerachBtn() {
            if (!string.IsNullOrEmpty(_inputField.text)) {
                (_clickEvent as IViewEvent)?.ClickSerachBtn(_inputField.text);
            }
            else {
                LogPanel.Log(LocalizationManager.GetTranslation("ContentNotEmpty"));
            }
        }

        private void ClickCreateBtn() {
            (_clickEvent as IViewEvent)?.ClickCreateBtn();
        }

        private void ClickClearBtn() {
            _inputField.text = String.Empty;
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildEnterItem = (item as UIGuildEnterItem);
            guildEnterItem?.SetData(_curList[index], OnGuildItemClick);
        }

        private void OnGuildItemClick(CSClanBriefData clanBriefData) {
            if (clanBriefData == null) return;
            (_clickEvent as IViewEvent)?.OnGuildItemClick(clanBriefData);
        }

        public void UpdateRecommendList(List<CSClanBriefData> list) {
            _recommendList = list;
            UpdateList(_recommendList);
        }

        public void UpdateList(List<CSClanBriefData> list) {
            if (list == null) {
                DBug.LogError("【UIGuildEnterView】UpdateList list is NULL");
                return;
            }
            _curList = list;
            _uIScrollRect.SetElementAmount(_curList.Count);
        }
    }
}
