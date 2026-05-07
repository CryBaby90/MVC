using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossRewardDmgTag : UIScrollElement {
        [SerializeField] Toggle _toggle;
        [SerializeField] Text _title;
        [SerializeField] UIRedPointItem _redPoint;

        private int _tagIndex = 0;
        private Action<int, bool> _action;

        public override void OnStart() {
            base.OnStart();

            OnToggle();
        }

        public void SetData(ToggleGroup group, string title, Action<int, bool> action) {
            _tagIndex = m_index + 1;
            _toggle.group = group;
            _title.SetText(title);
            _action = action;
            _redPoint.SetParam((long)_tagIndex, 3); 
        }

        private void OnToggle() {
            _toggle.RemoveAllListeners();
            _toggle.onValueChanged.AddListener((bool isOn) => {
                if (!isOn) {
                    if(_action != null) {
                        _action(_tagIndex, false);
                    }
                }
                else {
                    if (_action != null) {
                        _action(_tagIndex, true);
                    }
                    SoundManager.Instance.Play("tap_button");
                }
            });
        }

        public void OpenToggle() {
            _toggle.isOn = true;
        }

        public bool IsRedPointShow() {
            return _redPoint.GetRedPointState();
        }
    }
}