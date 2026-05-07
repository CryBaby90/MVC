using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public class UIGuildPVEGrowNode : MonoBehaviour
    {
        [SerializeField] Toggle _confirmTge;
        [SerializeField] Text _levelTxt;
        [SerializeField] [VarArray(3)] List<Image> _levelImg;
        [SerializeField] GameObject _upstarEffect;

        private Action<int, int> _callAction;
        private int _areaId;
        private int _spotId;
        private Color _levelHighColor;
        private Color _levelNormalColor;

        private void Awake()
        {
            _confirmTge.onValueChanged.AddListener(x =>
            {
                if (!x)
                {
                    return;
                }

                _callAction?.Invoke(_areaId, _spotId);
            });
        }

        public void SetBase(Color highColor, Color normalColor)
        {
            _levelHighColor = highColor;
            _levelNormalColor = normalColor;
        }

        public void SetData(ClanPveGrowInfoModel model, int areaId, int spotId, Action<int, int> action)
        {
            _callAction = action;
            _areaId = areaId;
            _spotId = spotId;
            
            var level = model?.GetGrowData(_areaId, _spotId)?.Lv ?? 0;
            for (var i = 0; i < _levelImg.Count; i++)
            {
                var item = _levelImg[i];
                if (item != null)
                {
                    item.color = i >= level ? _levelNormalColor : _levelHighColor;
                }
            }

            _levelTxt?.SetText(level.ToString());
        }
        
        public void SetUpstarEffect(bool isActive)
        {
            _upstarEffect?.SetActive(isActive);
        }
    }
}