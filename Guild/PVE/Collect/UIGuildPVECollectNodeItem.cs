using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;
using UnityEngine.Serialization;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVECollectNodeItem : UIScrollElement
    {
        [SerializeField] GameObject _root;
        [SerializeField] UIButton _clickBtn;
        
        [SerializeField] GameObject _disableObj;
        [SerializeField] GameObject _normalObj;
        
        [SerializeField] Image _baseBackImg;
        [SerializeField] Image _baseIconImg;
        
        [SerializeField] GameObject _workObj;
        [SerializeField] GameObject _doneObj;
        [SerializeField] GameObject _doneBackObj;
        
        [SerializeField] GameObject _playerSelfObj;
        [SerializeField] Text _playerOtherTxt;

        [SerializeField] Slider _progressSld;

        public struct UIGuildPVECollectNodeData
        {
            public string ItemColor;
            public string ItemIcon;
            public bool isHide;

            public ClanPveAreaModel areaModel;
            public int nodeId;
            public Action<int> clickAction;
        }

        public void SetData(UIGuildPVECollectNodeData nodeData)
        {
            var areaModel = nodeData.areaModel;
            if (!areaModel.GetCollectItemTable(nodeData.nodeId, out var itemTable))
            {
                return;
            }
            
            if (nodeData.isHide)
            {
                _root?.SetActive(false);
                return;
            }
            
            _root?.SetActive(true);
            
            var clickIndex = nodeData.nodeId;
            var clickAction = nodeData.clickAction;
            _clickBtn.Setup(() => clickAction?.Invoke(clickIndex));
            
            areaModel.GetCollectPointModel(nodeData.nodeId, out var nodeModel);
            var nodeCollector = nodeModel?.Collector;
            var nodeDone = nodeModel?.Done ?? false;

            if (nodeDone)
            {
                _disableObj?.SetActive(true);
                _normalObj?.SetActive(false);
                return;
            }
            
            _disableObj?.SetActive(false);
            _normalObj?.SetActive(true);

            _baseBackImg.SetColor(nodeData.ItemColor);
            _baseIconImg.SetSprite(nodeData.ItemIcon);

            var workPass = nodeModel?.GetWorkPass() ?? 0;
            _progressSld.minValue = 0;
            _progressSld.maxValue = 1;
            _progressSld.value = (itemTable.Dura - workPass) / (float)itemTable.Dura;

            if (nodeCollector == null)
            {
                _workObj?.SetActive(false);
                _doneObj?.SetActive(false);
                _doneBackObj?.SetActive(false);
                _playerSelfObj?.SetActive(false);
                _playerOtherTxt?.SetText("");
                return;
            }

            if ((long)nodeCollector.Uid != PlayerDataManager.Instance.UID)
            {
                _workObj?.SetActive(true);
                _doneObj?.SetActive(false);
                _doneBackObj?.SetActive(false);
                _playerSelfObj?.SetActive(false);
                _playerOtherTxt?.SetText(nodeCollector.Name);
                return;
            }
            
            _playerSelfObj?.SetActive(true);
            _playerOtherTxt?.SetText("");

            var isWaitCollect = workPass >= itemTable.Dura;
            _workObj?.SetActive(!isWaitCollect);
            _doneObj?.SetActive(isWaitCollect);
            _doneBackObj?.SetActive(isWaitCollect);
        }
    }
}