using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using HotFix_Project.Model;
using HotFix_Project.UI;

namespace Guild3D {
    public class GuildModelClick : MonoBehaviour, IPointerClickHandler {
        [SerializeField] GuildClickType _guildClickType;

        public void OnPointerClick(PointerEventData eventData) {
            SoundManager.Instance.Play("tap_button");
            UIEventSystem.GetInstance().SendUIEvent((int)EUIEventID.OnClickGuildType, _guildClickType);
        }
    }
}

