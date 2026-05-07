using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildRankTag : UIScrollElement {
        [SerializeField] Toggle _toggle;
        [SerializeField] Text _name;

        Action<int> _action;

        public override void OnDestroy() {
            base.OnDestroy();
            _toggle.onValueChanged.RemoveAllListeners();
        }

        public void SetData(ToggleGroup group, string tagName, Action<int> acton) {
            _toggle.group = group;
            _name.SetText(tagName);
            _action = acton;
            _toggle.onValueChanged.AddListener(OnToggle);
        }

        private void OnToggle(bool isOn) {
            if(isOn) {
                if(_action != null) {
                    _action.Invoke(m_index);
                }
            }
        }

        public void Select() {
            _toggle.isOn = true;
        }
    }
}