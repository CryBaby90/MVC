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
    public partial class UIGuildPVEEventShowTreasure : UIScrollElement
    {
        [SerializeField] Image _imgQuality;
        [SerializeField] Image _imgFrame;
        [SerializeField] Image _imgIcon;
        [SerializeField] UIButton _selectBtn;
        
        [SerializeField] GameObject _selectObj;

        public void SetData(CardModel cardModel, int selectIndex, Action<int> clickAct)
        {
            if (cardModel == null)
            {
                return;
            }
            
            _selectBtn?.Setup(() => clickAct?.Invoke(m_index));
            _selectObj?.SetActive(selectIndex == m_index);
            
            _imgQuality.color = Utility.GameUtility.Item.GetQualityColor(cardModel.QualityType);
            _imgFrame.SetSprite(PropDataManager.Instance.GetCardQualityFrame(cardModel.QualityType));
            _imgIcon.SetSprite(cardModel.Icon);
        }
    }
}