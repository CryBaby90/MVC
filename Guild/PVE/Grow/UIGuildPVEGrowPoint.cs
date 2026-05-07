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
    public partial class UIGuildPVEGrowPoint : UIScrollElement
    {
        [SerializeField] UIButton _selectBtn;
        
        [SerializeField] GameObject _highObj;
        [SerializeField] GameObject _lockObj;

        [SerializeField] Text _lvTxt;
        [SerializeField] Image _backImg;
        
        [SerializeField] Color _normalColor;
        [SerializeField] Color _disableColor;

        public void SetData(ClanPveGrowInfoModel growModel, int _selectIndex, Action<int> action)
        {
            var data = growModel.GetGrowData(ClanPveGrowInfoModel.MainAreaId, ClanPveGrowInfoModel.MainSpotId);
            if (data != null)
            {
                var isLock = m_index + 1 <= data.Lv;
                _lockObj.SetActive(!isLock);
                _lvTxt.color = isLock ? _normalColor : _disableColor;
                _backImg.color = isLock ? _normalColor : _disableColor;
            }

            _lvTxt.text = (m_index + 1).ToString();
            _highObj.SetActive(_selectIndex == m_index);
            _selectBtn?.Setup(() => action?.Invoke(m_index));
        }
    }
}