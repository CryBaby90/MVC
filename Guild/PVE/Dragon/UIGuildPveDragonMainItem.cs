using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HotFix_Project.UI.Widgets;
using UnityEngine.UI;
using HotFix_Project.Model;
using Datap;
using System;

namespace HotFix_Project.UI.View {
    public partial class UIGuildPveDragonMainItem : UIScrollElement {
        [SerializeField] GameObject _dragonRoot;
        [SerializeField] UIElementDragonItem _dragonItem;
        [SerializeField] Text _energyText;
        [SerializeField] Image _working;
        [SerializeField] Button _btn;
        [SerializeField] UIRedPointItem _redPoint;

        Action<UIScrollElement> _onClick;
        (RoleClanPveDragonSlot, IElementDragonModel) _data;

        public override void OnStart() {
            base.OnStart();

            _btn?.AddListener(OnClick);
        }

        public override void OnDestroy() {
            base.OnDestroy();
            _btn?.RemoveAllListeners();
        }

        private void OnClick() {
            if(_onClick != null) {
                _onClick.Invoke(this);
            }
        }

        public void SetData(int slotIndex, (RoleClanPveDragonSlot, IElementDragonModel) data, int dragonEnergyLimit, Sprite activeStar, Sprite emptyStar, Action<UIScrollElement> onClick) {
            _data = data;
            _onClick = onClick;
            _redPoint?.SetParam(-1, slotIndex);
            if (data.Item2 != null) {
                _dragonItem?.Init(data.Item2, activeStar, emptyStar, null);
                _energyText.SetText(data.Item1.Energy + "/" + dragonEnergyLimit);
                _working.enabled = (data.Item1.Working != null && data.Item1.Working.PointId != 0) ? true : false;
                _dragonRoot?.SetActive(true);
                
            }
            else {
                _dragonRoot?.SetActive(false);
            }
        }
    }
}
