using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveDragonItem : UIScrollElement {
        [SerializeField] UIAirspaceTeamItem _teamItem;
        [SerializeField] Text _energyText;
        [SerializeField] Image _working;
        [SerializeField] Button _btn;
        [SerializeField] Image _mask;

        Action<RoleClanPveDragonSlot, UIGuildPveDragonItem> _dragonSlotActon;
        RoleClanPveDragonSlot _dragonSlot;

        public override void OnStart() {
            base.OnStart();
            _working.enabled = false;

            _btn.AddListener(OnClick);
            _btn.gameObject.SetActive(false);
        }

        private void OnClick() {
            if(_dragonSlotActon != null) {
                _dragonSlotActon.Invoke(_dragonSlot, this);
            }
        }

        public void SetData(IElementDragonModel dragonModel) {
            _teamItem?.SetData(dragonModel);
        }

        public void SetData(RoleClanPveDragonSlot dragonSlot, IElementDragonModel dragonModel) {
            SetData(dragonModel);
            _dragonSlot = dragonSlot;
            if (dragonSlot != null) {
                _working.enabled = dragonSlot.Working != null && dragonSlot.Working.PointId != 0 ? true : false;
            }
        }
        
        public void SetData(RoleClanPveDragonSlot dragonSlot) {
            SetData(dragonSlot, ElementDragonDataManager.Instance.GetDragon(dragonSlot?.DragonId ?? default));
        }

        public void SetAction(Action<RoleClanPveDragonSlot, UIGuildPveDragonItem> dragonSlotActon) {
            this._dragonSlotActon = dragonSlotActon;
            _btn.gameObject.SetActive(true);
        }

        public void Select(bool select) {
            _teamItem?.Select(select);
        }
        
        public void ShowRec(bool isShow) {
            _teamItem?.ShowRec(isShow);
        }

        public void UpdateEnergy(int energy, int limit) {
            var color = energy <= 0 ? "#FF8686" : "#FFFFFF";
            _energyText.SetText($"<color={color}>" + energy + "/" + limit + "</color>");
        }
        
        public void UpdateEnergy(string energyString) {
            _energyText.SetText(energyString);
        }

        public void Mask(bool mask) {
            _mask.enabled = mask;
        }
    }
}
