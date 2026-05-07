using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossStartItem : UIScrollElement {
        [SerializeField] private PersonalPanelDragonItem _dragonItem;
        [SerializeField] private CanvasGroup _maskRoot;
        [SerializeField] private CanvasGroup _limitRoot;
        [SerializeField] private Text _limit;

        bool _available = true;
        UnityAction<bool, UIScrollElement> _action;

        public void SetData(ElementDragonModel model, int curTime, int maxTime, UnityAction<bool, UIScrollElement> action) {
            _action = action;
            _dragonItem?.SetData(model);
            _dragonItem?.SetClickAction(OnClickDragonItem);
            _available = curTime >= maxTime ? false : true;
            _maskRoot.alpha = _available ? 0 : 1;
            if(maxTime != int.MaxValue) {
                _limitRoot.alpha = _available ? 1 : 0;
                _limit.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("ClanBossDragonTimes"), maxTime - curTime));
            }
            else {
                _limitRoot.alpha = 0;
            }
        }

        private void OnClickDragonItem(UIScrollElement element) {
            if(_action != null) {
                _action(_available, element);
            }
        }

        public void Select(bool select) {
            _dragonItem?.Select(select);
        }
    }
}
