using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVEEventShowDragon : UIScrollElement
    {
        [SerializeField] Image _imgFrame;
        [SerializeField] Image _imgBack;
        [SerializeField] Image _imgIcon;
        [SerializeField] UIButton _selectBtn;
        
        [SerializeField] GameObject _selectObj;

        public void SetData(ElementDragonModel dragonModel, int selectIndex, Action<int> clickAct)
        {
            if (dragonModel == null)
            {
                return;
            }
            
            _selectBtn?.Setup(() => clickAct?.Invoke(m_index));
            _selectObj?.SetActive(selectIndex == m_index);
            
            _imgFrame.SetSprite(Utility.GameUtility.Item.GetQualityFrame(dragonModel.Quality));
            _imgBack.SetSprite(Utility.GameUtility.Item.GetElementDragonHeadBgImagePath((int)dragonModel.ElementType));
            _imgIcon.SetSprite(dragonModel.Icon);
        }
    }
}