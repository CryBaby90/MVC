using System.Collections.Generic;
using System.Linq;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using HotFix_Project.Utility;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTeamAdditionSelectItem : UIScrollElement {
        private UnityAction<ClanPveCollectBuffPoint> _action;
        private ClanPveCollectBuffPoint _buffPoint;
        private List<ClanPveAreaModel> _collectList;
        private readonly List<Image> _imageList = new List<Image>();
        private readonly List<Image> _imageTickList = new List<Image>();
        private readonly List<UIButton> _lockBtnList = new List<UIButton>();

        private int _mapId;
        private readonly List<Toggle> _toggleSelect = new List<Toggle>();

        public Dictionary<int, ClanPveAreaModel> DataDict;

        public override void Initialize() {
            base.Initialize();

            _imageList.Clear();
            _toggleSelect.Clear();
            _imageList.Add(_image0);
            _imageList.Add(_image1);
            _imageList.Add(_image2);
            _imageTickList.Add(_imageTick0);
            _imageTickList.Add(_imageTick1);
            _imageTickList.Add(_imageTick2);
            _toggleSelect.Add(_toggle0);
            _toggleSelect.Add(_toggle1);
            _toggleSelect.Add(_toggle2);

            _lockBtnList.Add(_btnLock0);
            _lockBtnList.Add(_btnLock1);
            _lockBtnList.Add(_btnLock2);
        }

        public void SetData(ToggleGroup toggleGroup, int mapId, Dictionary<int, ClanPveAreaModel> model,
            ClanPveCollectBuffPoint buffPoint, UnityAction<ClanPveCollectBuffPoint> action) {
            _action = action;
            _mapId = mapId;
            DataDict = model;
            _buffPoint = buffPoint;
            _collectList = DataDict.Values.ToList();
            _collectList.Sort((a, b) => a.ContentId.CompareTo(b.ContentId));
            SetupView(toggleGroup);
        }

        public void SetupView(ToggleGroup toggleGroup) {
            if (_collectList.Count <= 0) {
                return;
            }

            var isMapUnlock = false;
            var mapModel = GuildDataManager.Instance.MyGuild.ClanPveModel.GetPveMapModel(_mapId);
            if (mapModel != null) {
                _textName.SetText(mapModel.MapName);
                isMapUnlock = mapModel.ClanPveNodeStatus != ClanPveNodeStatus.KClanPveNodeStatusNone;

                if (_collectList.Count != 1) {
                    for (var i = 0; i < _collectList.Count; i++) {
                        var image = _imageList[i];
                        if (image != null) {
                            image.SetSprite(_collectList[i].StageIcon);
                        }
                    }
                }
            }

            var isOnlyOne = _collectList.Count == 1;
            _toggleOne.onValueChanged.RemoveAllListeners();
            _toggleOne.group = null;
            _toggleOne.isOn = false;
            _toggleOne.group = toggleGroup;
            for (var i = 0; i < _toggleSelect.Count; i++) {
                _toggleSelect[i].onValueChanged.RemoveAllListeners();
                _toggleSelect[i].group = null;
                _toggleSelect[i].isOn = false;
                _toggleSelect[i].group = toggleGroup;
            }

            for (var i = 0; i < _collectList.Count; i++) {
                var isAreaUnlock = _collectList[i].ClanPveNodeStatus != ClanPveNodeStatus.KClanPveNodeStatusNone;
                isAreaUnlock = isAreaUnlock && isMapUnlock;
                if (isOnlyOne) {
                    _imageTickOne.gameObject.SetActive(false);
                    _btnLockOne.gameObject.SetActive(!isAreaUnlock);
                }
                else {
                    _imageTickList[i].gameObject.SetActive(false);
                    _lockBtnList[i].gameObject
                        .SetActive(!isAreaUnlock);
                }

                if (_mapId == _buffPoint.MapId && _collectList[i].AreaId == _buffPoint.AreaId) {
                    if (isOnlyOne) {
                        _imageTickOne.gameObject.SetActive(true);
                        _toggleOne.isOn = true;
                    }
                    else {
                        _imageTickList[i].gameObject.SetActive(true);
                        _toggleSelect[i].isOn = true;
                    }
                }
            }

            _canvasOne.CustomActive(isOnlyOne);
            _canvasThree.CustomActive(!isOnlyOne);
            _goBgOne.gameObject.SetActive(isOnlyOne);

            if (_collectList.Count > 1) {
                for (var i = 0; i < _toggleSelect.Count; i++) {
                    var collectModel = _collectList[i];
                    if (collectModel != null) {
                        var areaId = collectModel.AreaId;
                        var index = i;
                        _toggleSelect[i].onValueChanged.AddListener(result => {
                            if (result) {
                                _imageTickList[index].gameObject.SetActive(true);
                                ClickSelect(areaId);
                            }
                        });

                        _lockBtnList[i].Setup(delegate { ClickLock(areaId); });
                    }
                }
            }
            else {
                _toggleOne.onValueChanged.AddListener(result => {
                    if (result) {
                        _imageTickOne.gameObject.SetActive(true);
                        ClickSelect(_collectList[0].AreaId);
                    }
                });

                _btnLockOne.Setup(delegate { ClickLock(_collectList[0].AreaId); });
            }
        }

        private void ClickSelect(int areaId) {
            if (_action != null) {
                var buffPoint = new ClanPveCollectBuffPoint {
                    MapId = _mapId,
                    AreaId = areaId
                };
                _action.Invoke(buffPoint);
            }
        }

        private void ClickLock(int areaId) {
            LogPanel.Log(LocalizationManager.GetTranslation("ClanPveAreaUnlock"));
        }
    }
}