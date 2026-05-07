using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossDmgRankDetailView : UIPopWindow {
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIButton _closedBtn;

        IReadOnlyList<GuildMemberModel> _guildMembers;
        int _layer;
        int _bossIndex;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();

            if(param is UIParam<IReadOnlyList<GuildMemberModel>, int, int> uiParam) {
                _guildMembers = uiParam.Value1;
                _layer = uiParam.Value2;
                _bossIndex = uiParam.Value3; 
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closedBtn?.Dispose();
        }

        private void Init() {
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _closedBtn.Setup(ClickClosedBtn);
        }

        private void OnItemVisiable(UIScrollElement element) {
            int index = element.m_index;
            var item = (element as UIGuildBossDmgRankDetailItem);
            var member = _guildMembers[index];
            item?.SetData(member, member.GetOneBossHurt(_layer, _bossIndex));
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        public void Refresh() {
            if(_guildMembers != null) {
                _uIScrollRect.SetElementAmount(_guildMembers.Count);
            }
        }
    }
}
