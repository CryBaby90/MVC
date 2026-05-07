using HotFix_Project.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossReporView : UIPopWindow {
        [SerializeField] Button _closeBtn;
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _guildName;
        [SerializeField] Text _content;

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<GuildBossLastSeasonData> uiParam) {
                InitPanel(uiParam.Value);
            }
        }

        protected override void OnClose() {
            base.OnClose();

            _closeBtn?.RemoveAllListeners();
        }

        private void Init() {
            _closeBtn?.AddListener(OnClickCloseBtn);
        }

        private void InitPanel(GuildBossLastSeasonData data) {
            if (data == null) return;

            _guildHead.SetIcon(data.GuildHead);
            _guildName.SetText(data.GuildName);
            string raning = data.Raning.ToString();
            if(data.Raning < 0) {
                raning = "1000+";
            }
            _content.SetText(string.Format(LocalizationManager.GetTranslation("ClanBossReportContent"), data.Attendence, data.ReachLayer, raning, data.HitBoss, data.AccumDmg.ToFoldString_MK(), data.SelfDmg.ToFoldString_MK()));
        }

        private void OnClickCloseBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
