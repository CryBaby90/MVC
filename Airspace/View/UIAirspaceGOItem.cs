using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceGOItem : UIScrollElement {
        [SerializeField] private UIAirspaceDragonSmallItem _dragonItem;
        [SerializeField] private Text _LevelName;
        [SerializeField] private Text _loseText;
        [SerializeField] private Text _lockText;
        [SerializeField] private Text _timeText;
        [SerializeField] private CanvasGroup _timerGroup;
        [SerializeField, VarArray(2)] List<Image> _stars;
        [SerializeField] Sprite _unlockStar;
        [SerializeField] Sprite _lockStar;

        public void SetData(AirspaceGameOverModel model) {
            _dragonItem.SetData(model.DragonModel);
            _LevelName.SetText(model.LevelName);

            for (int i = 0; i < _stars.Count; ++i) {
                if(i + 1 <= model.Stars) {
                    _stars[i].SetSprite(_unlockStar);
                }
                else {
                    _stars[i].SetSprite(_lockStar);
                }
            }

            if(model.Status == EAirspaceOneLayerStatus.Passed) {
                _timerGroup.alpha = 1;
                _timeText.SetText(TimeUtility.GetTimeMS((ulong)model.CostTime));
            }
            else if(model.Status == EAirspaceOneLayerStatus.Unlock) {
                _loseText.enabled = true;
            }
            else if(model.Status == EAirspaceOneLayerStatus.Lock) {
                _lockText.enabled = true;
            }
        }
    }
}

