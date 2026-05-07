using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using Datap;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public class UIGuildPVEGrowArea : MonoBehaviour
    {
        [SerializeField] Button _lockBtn;

        [SerializeField] GameObject _lockRoot;
        [SerializeField] GameObject _normalRoot;
        [SerializeField] [VarArray(3)] List<UIGuildPVEGrowNode> _growNode;

        [SerializeField] Image _backImg;
        [SerializeField] Color _levelHighColor;
        [SerializeField] Color _levelGrayColor;

        private void Awake()
        {
            _lockBtn.onClick.AddListener(() =>
            {
                LogPanel.Log(LocalizationManager.GetTranslation("ClanPveAreaLocked"));
            });
        }

        public void SetData(ClanPveGrowInfoModel model, int areaId, List<int> spotIds, Action<int, int> action)
        {
            var mapModels = model?.ClanModel?.GetPveMapDic();
            if (mapModels == null)
            {
                return;
            }
            
            mapModels.TryGetValue(areaId, out var mapModel);
            var mapStatus = mapModel?.ClanPveNodeStatus ?? ClanPveNodeStatus.KClanPveNodeStatusOpen;
            _lockRoot?.SetActive(mapStatus == ClanPveNodeStatus.KClanPveNodeStatusNone);
            _normalRoot?.SetActive(mapStatus != ClanPveNodeStatus.KClanPveNodeStatusNone);

            if (_backImg != null)
            {
                _backImg.color = mapStatus == ClanPveNodeStatus.KClanPveNodeStatusNone
                    ? _levelGrayColor
                    : _levelHighColor;
            }

            for (var i = 0; i < spotIds.Count; i++)
            {
                if (i >= _growNode.Count)
                {
                    continue;
                }
                
                var spotId = spotIds[i];
                var node = _growNode[i];
                node.SetBase(_levelHighColor, _levelGrayColor);
                node.SetData(model, areaId, spotId, action);
            }
        }

        public void SetUpstarEffect(int spotId, bool isActive)
        {
            var spotIndex = spotId - 1;
            if (spotIndex < 0 || spotIndex >= _growNode.Count)
            {
                return;
            }
            
            _growNode[spotIndex].SetUpstarEffect(isActive);
        }
    }
}