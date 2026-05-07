using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildTeamBuffAttrItem : UIScrollElement
    {      
        const string _inactive = "Assets/Sprites/MetaUI/Common/img_inactive.png";
        const string _activation = "Assets/Sprites/MetaUI/Common/img_activation.png";

        public void SetItem(string attr, bool activation = false)
        {
            _textDesc.SetText(attr);
            if (activation)
            {
                _imageActivation.SetSprite(_activation);
                ColorUtility.TryParseHtmlString("#58E007", out var color);
                _textDesc.color = color;
            }
            else
            {
                _imageActivation.SetSprite(_inactive);
                ColorUtility.TryParseHtmlString("#88919F", out var color);
                _textDesc.color = color;
            }               
        }

        public void SetItem(string attr) //无特殊效果
        {
            _textDesc.SetText(attr);
        }
    }
}