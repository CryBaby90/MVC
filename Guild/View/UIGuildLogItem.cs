using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildLogItem : UIScrollElement {
        [SerializeField] Text _content;
        [SerializeField] RectTransform _bgRect;

        public void SetData(string content) {
            _content.SetText(content);

            if(_bgRect != null) {
                float height = _content.preferredHeight;

                _bgRect.sizeDelta = new Vector2(_bgRect.rect.width, 10 + height);
            }
        }

        public Vector2 GetItemSize() {
            return _bgRect.sizeDelta;
        }
    }
}
