using System.Collections;
using System.Collections.Generic;
using HotFix_Project.Model;
using HotFix_Project.UI.View;

namespace HotFix_Project.UI {
    public class UIGuildPveMessageController : UIGuildLogController, UIGuildPveMessageView.ISubViewEvent {
        public override string GetPrefabPath() {
            return "Assets/Prefabs/MetaGame/Guild/PVE/Area/UIGuildPveMessage.prefab";
        }

        protected override IView CreateView() {
            return new UIGuildPveMessageView();
        }

        protected override void OnOpen(UIParam userData) {
            base.OnOpen(userData);
            var activityId = PlayerDataManager.Instance.RoleClanData.ClanPveActivityId;
            var clanId = GuildDataManager.GetInstance().MyGuild?.GuildId ?? 0;
            GuildDataManager.Instance.SendClanPveAllMessageReq((long)clanId, activityId);
        }

        protected override void OnAddEventHandlers() {
            base.OnAddEventHandlers();

            AddUIEventHandler(EUIEventID.OnClanPveMessage, RefreshView);
        }

        public void ClickSendBtn(string message) {
            GuildDataManager.Instance.SendClanPveMessageReq(PlayerDataManager.Instance.RoleClanData.ClanId, PlayerDataManager.Instance.RoleClanData.ClanPveActivityId, message);
        }
    }
}
