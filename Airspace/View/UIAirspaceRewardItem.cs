using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIAirspaceRewardItem : UIScrollElement {
        [SerializeField] Text _star;
        [SerializeField] Text _status;
        [SerializeField] Text _levelText;
        [SerializeField] Image _bg;
        [SerializeField] Image _selectBg;
        [SerializeField] CanvasGroup _starGroup;
        [SerializeField] UIScrollRect _uIScrollRect;

        List<IPropModel> _propModels;
        AirspaceReward _starReward;

        public enum AirspaceRewardItemType {
            Star,
            Level,
        }

        public override void OnStart() {
            base.OnStart();

            _uIScrollRect.Initialize();
            _uIScrollRect.onItemVisiable = OnRewardItemVisiable;
        }

        public void SetData(AirspaceReward starReward, AirspaceRewardItemType itemType = AirspaceRewardItemType.Star) {
            _propModels = starReward.Rewards;
            _starReward = starReward;
            if (itemType == AirspaceRewardItemType.Star) {
                _starGroup.alpha = 1;
                _status.enabled = true;
                _levelText.enabled = false;
               
                _star.SetText(starReward.Number.ToString());

                if (starReward.TaskProcessStatus == Datap.TaskProcessStatus.GotAward) {
                    _status.SetText(LocalizationManager.GetTranslation("AlreadyCollect"));
                    _status.color = new Color(0.41f, 1f, 0.39f);
                }
                else if(starReward.TaskProcessStatus == Datap.TaskProcessStatus.Done) {
                    _status.SetText(LocalizationManager.GetTranslation("TaskComplete"));
                    _status.color = new Color(0.41f, 1f, 0.39f);
                }
                else {
                    _status.SetText(LocalizationManager.GetTranslation("UnDone"));
                    _status.color = new Color(0.74f, 0.74f, 0.74f);
                }
            }
            else {
                _starGroup.alpha = 0;
                _status.enabled = false;
                _levelText.enabled = true;
                _levelText.SetText(ExtensionLocalizationString.Format(LocalizationManager.GetTranslation("CL_Team_FloorIndex"), starReward.Number.ToString()));
            }
            
            _uIScrollRect.SetElementAmount(_propModels.Count);
        }

        public void Select(bool select)
        {
            if (_selectBg != null)
            {
                _selectBg.gameObject.SetActive(select);
                return;
            }
            
            if(select) {
                _bg.color = new Color(0.47f, 0.8f, 1, 1);
            }
            else {
                _bg.color = new Color(0.83f, 0.87f, 0.94f, 1);
            }
        }

        private void OnRewardItemVisiable(UIScrollElement item) {
            int index = item.m_index;
;
            if (_propModels != null) {
                (item as UIAirspaceRewardProp)?.SetData(_propModels[index], _starReward);
            } 
        }
    }
}
