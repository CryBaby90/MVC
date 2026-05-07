using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildDonateItem : UIScrollElement {
        [SerializeField] Image _icon;
        [SerializeField] Text _name;
        [SerializeField] Text _costCount;
        [SerializeField] Text _donated;
        [SerializeField] Image _costIcon;
        [SerializeField] UIButton _donateBtn;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIRedPointItem _redPoint;

        List<IPropModel> _propModels;
        UnityAction<int, int, int> _action;
        int _donateId;
        int _donatePropId;
        int _donateCount;

        public override void OnStart() {
            base.OnStart();

            _uIScrollRect.Initialize();
            _uIScrollRect.onItemVisiable = OnRewardItemVisiable;

            _donateBtn?.Setup(ClickDonateBtn);
        }

        public void Donated(bool donated) {
            _donated.enabled = donated ? true : false;
            _donateBtn.gameObject.SetActive(donated ? false : true);
        }

        public void SetData(Table.Clan_Donate table, Dictionary<Table.Clan_Donate, List<Model.IPropModel>> rewards, UnityAction<int, int, int> action) {
            _donateId = table.ID;
            _redPoint.SetParam(-1, table.ID);
            this._action = action;
            _icon.SetSprite(table.Icon);
            _name.SetText(LocalizationManager.GetTranslation(table.DonateDesc));
            _donatePropId = table.Cost[0][0];
            var propTable = TableManager.GetInstance().GetTableItem<PropPool_Sheet_Prop>(_donatePropId);
            if(propTable != null) {
                _donateCount = table.Cost[0][1];
                _costIcon.SetSprite(propTable.Icon);
                _costCount.SetText(_donateCount.ToString());

                if (PropDataManager.Instance.GetUserPropCount(_donatePropId) < _donateCount) {
                    _costCount.color = new Color(1, 0, 0, 1);
                }
                else {
                    _costCount.color = new Color(1, 1, 1, 1);
                }
            }
            
            if (!rewards.TryGetValue(table, out _propModels)) {
                DBug.LogError("【UIGuildDonateItem】:  PropModel List is NULL");
                return;
            }
            _uIScrollRect.SetElementAmount(_propModels.Count);
        }

        private void OnRewardItemVisiable(UIScrollElement item) {
            int index = item.m_index;

            (item as ComProp)?.Initialize();
            if (_propModels != null)
                (item as ComProp)?.RefreshData(_propModels[index]);
        }

        private void ClickDonateBtn() {
            if(_action != null) {
                _action.Invoke(_donateId, _donatePropId, _donateCount);
            }
        }
    }
}
