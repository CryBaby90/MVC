using Csp;
using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildHeadListView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            void ClickConfirmBtn(int headId);
            void OnClickHeadItem(GuildHeadModel headModel);
        }
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _confirmBtn;
        [SerializeField] Text _conditionText;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] CanvasGroup _selectCanvasGroup;
        [SerializeField] CanvasGroup _beEquipedCanvasGroup;

        public struct ViewData {
            public int SelectHeadID;
            public IReadOnlyList<GuildHeadModel> GuildHeadModels;
        }

        private ViewData _viewData;
        private GuildHeadModel HeadModel {
            get {
                var list = _viewData.GuildHeadModels;
                if (list != null) {
                    foreach (var model in list) {
                        if (model.ID == _viewData.SelectHeadID) {
                            return model;
                        }
                    }
                }
                return default;
            }
        }

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if(param is UIParam<ViewData> uiParam) {
                _viewData = uiParam.Value;
                _uIScrollRect.SetElementAmount(_viewData.GuildHeadModels != null ? _viewData.GuildHeadModels.Count : 0);
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
            _confirmBtn?.Dispose();
        }

        private void Init() {
            _closedBtn.Setup(ClickClosedBtn);
            _confirmBtn.Setup(ClickConfirmBtn);

            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;
            _uIScrollRect.OnCreateItemsComplete = OnScrollComplete;
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickConfirmBtn() {
            if(!HeadModel.Unlock) {
                LogPanel.Log(HeadModel.LockDesc); 
                return;
            }

            (_clickEvent as IViewEvent)?.ClickConfirmBtn(_viewData.SelectHeadID);
            ClickClosedBtn();
        }

        private void OnScrollComplete() {
            for (int i = 0; i < _uIScrollRect.GetElementAmount(); ++i) {
                var item = _uIScrollRect.GetElemenet(i) as UIGuildHead;
                if (item != null) {
                    if (item.GetHeadID() == _viewData.SelectHeadID) {
                        SetBorderPos(item);
                    }
                }
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildHeadItem = (item as UIGuildHead);
            guildHeadItem?.SetData(_viewData.GuildHeadModels[index], OnClickItem);
            if (_viewData.SelectHeadID == guildHeadItem.GetHeadID()) {
                SetBorderPos(item);
            }
        }

        private void OnClickItem(UIScrollElement item, GuildHeadModel headModel) {
            if (!headModel.Unlock) {
                LogPanel.Log(headModel.LockDesc);
                return;
            }
            _viewData.SelectHeadID = headModel.ID;
            SetBorderPos(item);
            (_clickEvent as IViewEvent)?.OnClickHeadItem(headModel);
        }

        private void SetBorderPos(UIScrollElement item) {
            if (item != null) {
                _selectCanvasGroup.transform.localPosition = item.gameObject.transform.localPosition;
                _selectCanvasGroup.alpha = 1;
                _selectCanvasGroup.gameObject.transform.SetAsLastSibling();
            }
            else {
                _selectCanvasGroup.alpha = 0;
            }
        }

        private void SetEquipedPos(UIScrollElement item) {
            if (item != null) {
                _beEquipedCanvasGroup.transform.localPosition = item.gameObject.transform.localPosition;
                _beEquipedCanvasGroup.alpha = 1;
                _beEquipedCanvasGroup.gameObject.transform.SetAsLastSibling();
            }
            else {
                _beEquipedCanvasGroup.alpha = 0;
            }
        }
    }
}
