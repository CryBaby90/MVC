using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Datap;
using UnityEngine;
using UnityEngine.UI;
using HotFix_Project.Table;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVEGrowView : UIViewBase
    {
        public interface IViewEvent : IViewEventBase
        {
            void OnUpstarClick(int areaId, int spotId);
        }

        [SerializeField] UIButton _returnBtn;
        [SerializeField] UIButton _upstarBtn;

        [SerializeField] [VarArray(6)] List<UIGuildPVEGrowArea> _areaObj;

        [SerializeField] Text _descTitleTxt;

        [SerializeField] GameObject _descMainRoot;
        [SerializeField] UIScrollRect _descPointRect;
        [SerializeField] Slider _descPointSld;
        [SerializeField] Text _descMainDescTxt;

        [SerializeField] GameObject _descAreaRoot;
        [SerializeField] Text _descCurrLvTxt;
        [SerializeField] Text _descCurrDescTxt;
        [SerializeField] Text _descNextLvTxt;
        [SerializeField] Text _descNextDescTxt;

        [SerializeField] GameObject _upstarMax;
        [SerializeField] ExpendPropTab _upstarProp;
        [SerializeField] GameObject _upstarCond;
        [SerializeField] Image _upstarCondImg;
        [SerializeField] Text _upstarCondTxt;
        [SerializeField] Color _upstarNormalColor;
        [SerializeField] Color _upstarDisableColor;

        private ClanPveGrowInfoModel _growModel;

        private int _areaId = 0;
        private int _spotId = 1;
        private int _lvIndex = 0;
        private readonly List<int> _tempSpot = new List<int>();

        protected override void OnInit()
        {
            base.OnInit();

            _returnBtn?.Setup(_controller.OnCloseHandler);
            _upstarBtn?.Setup(() => { (_controller as IViewEvent)?.OnUpstarClick(_areaId, _spotId); });

            if (_descPointRect != null)
            {
                _descPointRect.Initialize(_controller);
                _descPointRect.onItemVisiable = OnMainPointVisiable;
            }
        }

        protected override void OnOpen(UIParam param)
        {
            base.OnOpen(param);

            if (param is UIParam<ClanPveGrowInfoModel> data && data.Value != null)
            {
                _growModel = data.Value;
            }
            
            var mainData = _growModel.GetGrowData(ClanPveGrowInfoModel.MainAreaId, ClanPveGrowInfoModel.MainSpotId);
            var mainMax = _growModel.GetGrowLvCount(ClanPveGrowInfoModel.MainAreaId, ClanPveGrowInfoModel.MainSpotId);
            if (mainData != null)
            {
                if (mainData.Lv == mainMax)
                {
                    _lvIndex = mainMax - 1;
                }
                else
                {
                    _lvIndex = mainData.Lv;
                }
            }
            
            RefreshPanel();
        }

        public void RefreshPanel()
        {
            if (_growModel == null)
            {
                return;
            }

            var tables = TableManager.GetInstance().GetTable(typeof(ClanPve_Grow));
            if (tables == null)
            {
                return;
            }

            for (var i = 0; i < _areaObj.Count; i++)
            {
                foreach (var item in tables)
                {
                    if (!(item is ClanPve_Grow table))
                    {
                        continue;
                    }

                    if (table.Area == i && !_tempSpot.Contains(table.AreaSpot))
                    {
                        _tempSpot.Add(table.AreaSpot);
                    }
                }

                _tempSpot.Sort();
                _areaObj[i]?.SetData(_growModel, i, _tempSpot, OnNodeClick);
                _tempSpot.Clear();
            }

            OnNodeClick(_areaId, _spotId);
        }

        private void OnNodeClick(int areaId, int spotId)
        {
            _areaId = areaId;
            _spotId = spotId;

            OnMainRefresh(areaId);
            OnAreaRefresh(areaId, spotId);
        }

        private void OnMainRefresh(int areaId)
        {
            if (_growModel == null)
            {
                return;
            }

            if (areaId != ClanPveGrowInfoModel.MainAreaId)
            {
                _descMainRoot.SetActive(false);
                return;
            }

            _descMainRoot.SetActive(true);

            var data = _growModel.GetGrowData(ClanPveGrowInfoModel.MainAreaId, ClanPveGrowInfoModel.MainSpotId);
            var max = _growModel.GetGrowLvCount(ClanPveGrowInfoModel.MainAreaId, ClanPveGrowInfoModel.MainSpotId);
            _descPointSld.minValue = 0;
            _descPointSld.maxValue = max;
            _descPointSld.value = data?.Lv ?? 0;
            _descPointRect.SetElementAmount(max);

            OnMainPointClick(_lvIndex);
            OnUpStarRefresh(ClanPveGrowInfoModel.MainAreaId, ClanPveGrowInfoModel.MainSpotId, data?.Lv ?? 0);
        }

        private void OnAreaRefresh(int areaId, int spotId)
        {
            if (_growModel == null)
            {
                return;
            }

            if (areaId == ClanPveGrowInfoModel.MainAreaId)
            {
                _descAreaRoot.SetActive(false);
                return;
            }

            _descAreaRoot.SetActive(true);

            var data = _growModel.GetGrowData(areaId, spotId);
            var currTable = _growModel.GetGrowTable(areaId, spotId, data?.Lv ?? 0);
            var nextTable = _growModel.GetGrowTable(areaId, spotId, data?.Lv + 1 ?? 1);

            var descKey = currTable != null ? currTable.Name : nextTable?.Name;
            _descTitleTxt.SetText(LocalizationManager.GetTranslation(descKey));

            _descCurrLvTxt.transform.parent.gameObject.SetActive(currTable != null);
            _descCurrDescTxt.transform.parent.gameObject.SetActive(currTable != null);
            if (currTable != null)
            {
                _descCurrLvTxt.SetText(ExtensionLocalizationString.FormatKey("CommonLevel", currTable.Level));
                _descCurrDescTxt.SetText(LocalizationManager.GetTranslation(currTable.Desc));
            }

            _descNextLvTxt.transform.parent.gameObject.SetActive(nextTable != null);
            _descNextDescTxt.transform.parent.gameObject.SetActive(nextTable != null);
            if (nextTable != null)
            {
                _descNextLvTxt.SetText(LocalizationManager.GetTranslation("NextLevel"));
                _descNextDescTxt.SetText(LocalizationManager.GetTranslation(nextTable.Desc));
            }

            var areaScroll = _descAreaRoot.GetComponent<ScrollRect>();
            if (areaScroll != null)
            {
                var nodeY = (areaScroll.transform as RectTransform).rect.height;
                var contY = (areaScroll.content.transform as RectTransform).rect.height;
                if (contY <= nodeY)
                {
                    areaScroll.movementType = ScrollRect.MovementType.Clamped;
                }
                else
                {
                    areaScroll.movementType = ScrollRect.MovementType.Elastic;
                    areaScroll.verticalNormalizedPosition = 1;
                }
            }

            OnUpStarRefresh(areaId, spotId, data?.Lv ?? 0);
        }

        private void OnMainPointVisiable(UIScrollElement item)
        {
            if (!(item is UIGuildPVEGrowPoint pointItem))
            {
                return;
            }

            pointItem.SetData(_growModel, _lvIndex, OnMainPointClick);
        }

        private void OnMainPointClick(int selectIndex)
        {
            _lvIndex = selectIndex;

            if (_growModel == null)
            {
                return;
            }

            var lv = selectIndex + 1;
            var areaId = ClanPveGrowInfoModel.MainAreaId;
            var spotId = ClanPveGrowInfoModel.MainSpotId;
            var max = _growModel.GetGrowLvCount(areaId, spotId);
            var table = _growModel.GetGrowTable(areaId, spotId, lv);

            _descTitleTxt.SetText(LocalizationManager.GetTranslation(table?.Name));
            _descMainDescTxt.SetText(LocalizationManager.GetTranslation(table?.Desc));
            _descPointRect.SetElementAmount(max);
        }

        private void OnUpStarRefresh(int areaId, int spotId, int lv)
        {
            var nextTable = _growModel.GetGrowTable(areaId, spotId, lv + 1);
            if (nextTable == null)
            {
                _upstarMax.SetActive(true);
                _upstarBtn.gameObject.SetActive(false);
                _upstarCond.SetActive(false);
                _upstarProp.gameObject.SetActive(false);
            }
            else
            {
                _upstarMax.SetActive(false);
                _upstarBtn.gameObject.SetActive(true);

                if (nextTable.PreArea.Count != 0)
                {
                    var isEnough = false;
                    foreach (var item in nextTable.PreArea)
                    {
                        if (_growModel.GetAreaStatusDown(item))
                        {
                            isEnough = true;
                            break;
                        }
                    }

                    if (!isEnough)
                    {
                        _upstarProp.gameObject.SetActive(false);
                        
                        _upstarCond.SetActive(true);
                        _upstarCondTxt.SetText(LocalizationManager.GetTranslation(nextTable.PreAreaDesc));
                        return;
                    }
                }

                if (nextTable.Cost.Length != 0)
                {
                    _upstarCond.SetActive(false);
                    _upstarProp.gameObject.SetActive(true);
                    _upstarProp.SetCosts(PropDataManager.ParseCost(nextTable.Cost));
                }
            }
        }

        public void OnUpstarCallBack(int areaId, int spotId)
        {
            if (areaId < 0 || areaId >= _areaObj.Count)
            {
                return;
            }

            _areaObj[areaId].SetUpstarEffect(spotId, true);
            _upstarBtn.DisableButton(isSetGray: false);
            
            Invoke(() =>
            {
                _areaObj[areaId].SetUpstarEffect(spotId, false);
                _upstarBtn.EnableButton();
            }, 1f);
            
        }
    }
}