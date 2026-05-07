using HotFix_Project.Table;
using System.Collections;
using System.Collections.Generic;

namespace HotFix_Project.Model {
    public class ClanPveRelicPosModel : IRelicPosModel {
        private int _dragonSlotIndex;

        private int _position;
        public int Position => _position;

        private IRelicModel _relicModel;
        public IRelicModel RelicModel {
            get {
                ClearRelic();
                var roleClanPveData = GuildDataManager.Instance.RoleActivityClanPveData;
                if (roleClanPveData != null && roleClanPveData.DragonSlots != null && _dragonSlotIndex < roleClanPveData.DragonSlots.Count) {
                    var slotData = roleClanPveData.DragonSlots[_dragonSlotIndex];
                    var listIndex = _position - 1;
                    if (slotData != null && slotData.DragonId != 0 && slotData.Relics != null && listIndex >= 0 && listIndex < slotData.Relics.Count) {
                        var relicId = slotData.Relics[listIndex];
                        var relicTable = TableManager.GetInstance().GetTableItem<ClanPve_Relic>(relicId);
                        if (relicTable != null) {
                            UpdateRelicInfo(new ClanPveRelicModel(relicId, relicTable.RelicID, relicTable.Quality, slotData.DragonId, _pveModel));
                        }
                    }
                }
                return _relicModel;
            }
        }

        public string LockTip {
            get {
                string lockTips = string.Empty;
                if (_table != null) {
                    lockTips = LocalizationManager.GetTranslation(_table.Desc);
                }

                return lockTips;
            }
        }

        public string FramePath {
            get {
                string framePath = string.Empty;
                if (RelicModel != null) {
                    framePath = RelicModel.FramePath;
                }
                return framePath;
            }
        }

        public RelicPool_RelicData RelicConfig {
            get {
                RelicPool_RelicData config = null;
                if (RelicModel != null) {
                    config = this.RelicModel.RelicConfig;
                }

                return config;
            }
        }

        public bool Unlock {
            get {
                bool unlock = false;
                if (_table != null) {
                    if (_table.GrowID == 0) {
                        unlock = true;
                    }
                    else {
                        if (_pveModel != null) {
                            var growModel = _pveModel.GetPveGrowModel();
                            if (growModel != null) {
                                var growInfo = growModel.GetGrowData(_table.GrowID);
                                if (_table.UnlockLevel <= 0) {
                                    unlock = true;
                                }
                                else {
                                    if (growInfo != null && growInfo.Lv >= _table.UnlockLevel) {
                                        unlock = true;
                                    }
                                }
                            }
                        }
                    }
                }
                return unlock;
            }
        }

        private ClanPve_RelicItem _table;
        private ClanPveModel _pveModel;

        public void ClearRelic() {
            _relicModel = null;
        }

        public void UpdateRelicInfo(IRelicModel relicModel) {
            _relicModel = relicModel;
        }

        public ClanPveRelicPosModel(int dragonSlotIndex, ClanPve_RelicItem table, ClanPveModel pveModel) {
            _dragonSlotIndex = dragonSlotIndex;
            _table = table;
            this._position = table.ID;
            this._pveModel = pveModel;
        }
    }

    public struct ClanPveRelicModel : IRelicModel {
        private int _id;
        public int ID => _id;

        private int _relicId;
        public int RelicID => _relicId;

        private int _quality;
        public int Quality => _quality;

        public int Level => 0;

        public int _viewDragonID;
        public int ViewDragonID => _viewDragonID;

        int _dragonId;
        public int DragonID {
            get {
                if(_dragonId != -1) {
                    return _dragonId;
                }
                _dragonId = 0;
                var roleClanPveData = GuildDataManager.Instance.RoleActivityClanPveData;
                if (roleClanPveData != null && roleClanPveData.DragonSlots != null) {
                    foreach (var slot in roleClanPveData.DragonSlots) {
                        if (slot.Relics == null) continue;
                        if (_viewDragonID != 0 && slot.DragonId == _viewDragonID) {
                            foreach (var relicId in slot.Relics) {
                                if (relicId == ID) {
                                    _dragonId = slot.DragonId;
                                    return slot.DragonId;
                                }
                            }
                        }
                    }
                }
                return _dragonId;
            }
        }

        public string FramePath {
            get {
                string framePath = Utility.GameUtility.Relic.GetRelicQualityFrame((EQualityType)Quality);
                return framePath;
            }
        }

        public RelicPool_RelicData RelicConfig {
            get {
                RelicPool_RelicData config = TableManager.GetInstance().GetTableItem<RelicPool_RelicData>(this.RelicID);
                return config;
            }
        }

        public bool Unlock {
            get {
                bool unlock = false;
                if (_table != null) {
                    if (_table.GrowID == 0) {
                        unlock = true;
                    }
                    else {
                        if (_pveModel != null) {
                            var growModel = _pveModel.GetPveGrowModel();
                            if (growModel != null) {
                                var growInfo = growModel.GetGrowData(_table.GrowID);
                                if (_table.UnlockLevel <= 0) {
                                    unlock = true;
                                }
                                else {
                                    if (growInfo != null && growInfo.Lv >= _table.UnlockLevel) {
                                        unlock = true;
                                    }
                                }
                            }
                        }
                    }
                }
                return unlock;
            }
        }

        public string LockTip {
            get {
                string lockTips = string.Empty;
                if (_table != null) {
                    lockTips = LocalizationManager.GetTranslation(_table.Desc);
                }

                return lockTips;
            }
        }

        private ClanPveModel _pveModel;
        private ClanPve_Relic _table;

        public ClanPveRelicModel(int id, int relicId, int quality, int viewDragonID, ClanPveModel pveModel) {
            this._id = id;
            this._relicId = relicId;
            this._quality = quality;
            this._pveModel = pveModel;
            this._viewDragonID = viewDragonID;
            this._table = TableManager.GetInstance().GetTableItem<ClanPve_Relic>(id);

            _dragonId = -1;
        }
    }
}

