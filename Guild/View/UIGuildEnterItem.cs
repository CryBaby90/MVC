using Csp;
using Datap;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildEnterItem : UIScrollElement {
        [SerializeField] UIGuildHead _guildHead;
        [SerializeField] Text _name;
        [SerializeField] Text _level;
        [SerializeField] Text _memberCount;
        [SerializeField] Text _power; //活跃度
        [SerializeField] Button _button;

        CSClanBriefData _data;
        UnityAction<CSClanBriefData> _action;

        public void SetData(CSClanBriefData data, UnityAction<CSClanBriefData> action) {
            if (data.Info == null) return;
            this._action = action;
            this._data = data;
            _button.RemoveAllListeners();
            _button.AddListener(OnClick);
            int level = 0;
            int maxMember = 0;
            if(_data.Info.Dress != null) {
                var table = TableManager.GetInstance().GetTableItem<Clan_Head>(_data.Info.Dress.Head);
                if(table != null) {
                    _guildHead.SetIcon(table.Icon);
                }
            }
            if(_data.Info.Base != null) {
                _name.SetText(_data.Info.Base.Name);
            }
            if(_data.Info.Attrs != null) {
                if(_data.Info.Attrs.TryGetValue((int)ClanAttrType.KClanAttrTypeLevel, out level)) {
                    var clanTable = TableManager.GetInstance().GetTableItem<Clan_Level>(level);
                    if(clanTable != null) {
                        maxMember = clanTable.Capacity;
                    }
                }
            }
            _level.SetText("Lv." + level);
            _memberCount.SetText($"{LocalizationManager.GetTranslation("Members")}{ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space)}{_data.Members}/{maxMember}");
            _power.SetText(_data.LatestLiveness.ToFoldString());
        }

        public void OnClick() {
            if(_action != null) {
                _action.Invoke(this._data);
            }
            SoundManager.Instance.Play("tap_button");
        }
    }
}
