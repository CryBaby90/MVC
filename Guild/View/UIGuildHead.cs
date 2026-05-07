using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildHead : UIScrollElement {
        [SerializeField] Image _icon;
        [SerializeField] CanvasGroup _lockImage;
        [SerializeField] CanvasGroup _maskImage;
        [SerializeField] Button _button;
        [SerializeField] UIRedPointItem _redPoint;

        GuildHeadModel _guildHeadModel;
        UnityAction<UIScrollElement, GuildHeadModel> _action;

        public void SetIcon(string path) {
            _icon.SetSprite(path);
            _redPoint.gameObject.SetActive(false);
        }

        public void SetData(GuildHeadModel guildHeadModel, UnityAction<UIScrollElement, GuildHeadModel> action) {
            this._guildHeadModel = guildHeadModel;
            _redPoint.SetParam(-1, guildHeadModel.ID);
            _icon.SetSprite(guildHeadModel.Icon);
            _lockImage.alpha = guildHeadModel.Unlock ? 0 : 1;
            _maskImage.alpha = guildHeadModel.Unlock ? 0 : 1;
            this._action = action;
            _button.RemoveAllListeners();
            if (action != null)
                _button.AddListener(OnClick);
        }

        public void OnClick() {
            if (_action != null) {
                _action.Invoke(this, _guildHeadModel);
            }
            SoundManager.Instance.Play("tap_button");
        }

        public int GetHeadID() {
            return this._guildHeadModel.ID;
        }
    }
}
