using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossDmgRankDetailItem : UIScrollElement {
        [SerializeField] Text _rank;
        [SerializeField] Text _name;
        [SerializeField] Text _times;
        [SerializeField] Text _dmg;

        public void SetData(Model.GuildMemberModel member, Datap.ClanMemberBossHurt clanMemberBossHurt) {
            _rank.SetText((m_index + 1).ToString());
            _name.SetText(member.Name);
            _times.SetText(clanMemberBossHurt.Times.ToString());
            _dmg.SetText(clanMemberBossHurt.Hurt.ToFoldString_MK());
        }
    }
}