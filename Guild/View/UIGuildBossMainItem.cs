using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public partial class UIGuildBossMainItem : UIScrollElement {
        [SerializeField] RectTransform _leftPos;
        [SerializeField] RectTransform _rightPos;
        [SerializeField] RectTransform _root;
        [SerializeField] UIButton _btn;
        [SerializeField] Image _bossIcon;
        [SerializeField] Image _bossIconMask;
        [SerializeField] GameObject _donePanel;
        [SerializeField] GameObject _killPanel;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIHeadView _headView;
        [SerializeField] Text _indexName;
        [SerializeField] Text _killerName;
        [SerializeField] Text _killerLvl;
        [SerializeField] Text _infiniteHP;
        [Header("滑动组件")]
        [SerializeField] Slider _processSlider;
        [SerializeField] Text _processText;
        [SerializeField] Image _processImage;

        GuildBossModel _guildBossModel;
        Action<GuildBossModel> _action;

        public override void OnStart() {
            base.OnStart();

            _btn.Setup(OnClick);

            _processSlider.onValueChanged.AddListener((float value) => {
                _processImage.enabled = value == 0 ? false : true;
            });

            _uIScrollRect.Initialize();
            _uIScrollRect.onItemVisiable = OnItemVisiable;
        }

        public override void OnDestroy() {
            base.OnDestroy();

            _processSlider.onValueChanged.RemoveAllListeners();
        }

        public void SetData(GuildBossModel guildBossModel, Action<GuildBossModel> action) {
            _guildBossModel = guildBossModel;
            _indexName.SetText(guildBossModel.IndexName);
            this._action = action;
            FriendBubbleView.FriendBubblePivot bubblePivot = FriendBubbleView.FriendBubblePivot.Left;
            if (!IsOdd(m_index)) {
                _root.position = _rightPos.position;
                bubblePivot = FriendBubbleView.FriendBubblePivot.Right;
                _headView.SetLeftBubbleAnchor();
            }
            else {
                _root.position = _leftPos.position;
                bubblePivot = FriendBubbleView.FriendBubblePivot.Left;
                _headView.SetRightBubbleAnchor();
            }

            _bossIcon.SetSprite(guildBossModel.Icon);
            if (guildBossModel.Killer == null) {
                _killPanel.SetActive(false);
                _donePanel.SetActive(false);
                _bossIconMask.enabled = false;
                _uIScrollRect.SetElementAmount(guildBossModel.GetBuffConfigList().Count);
            }
            else {
                _killPanel.SetActive(true);
                _donePanel.SetActive(true);
                _bossIconMask.enabled = true;
                
                _headView.SetData(guildBossModel.Killer, bubblePivot: bubblePivot);
                _killerName.SetText(guildBossModel.Killer.Name);
                _killerLvl.SetText(guildBossModel.Killer.Level.ToString());
                _uIScrollRect.SetElementAmount(0);
            }

            if(guildBossModel.MaxHP == -1) {
                _processSlider.gameObject.SetActive(false);
                _infiniteHP.enabled = true;
            }
            else {
                var precent = Math.Round(((double)guildBossModel.CurHP / (double)guildBossModel.MaxHP), 3);
                if(precent > 0) {
                    _processText.SetText($"{precent * 100}%");
                }
                else {
                    _processText.SetText(string.Empty);
                }
                _processSlider.value = guildBossModel.MaxHP;
                _processSlider.maxValue = guildBossModel.MaxHP;
                _processSlider.value = guildBossModel.CurHP;
                _processSlider.gameObject.SetActive(true);
                _infiniteHP.enabled = false;
            }        
        }

        private bool IsOdd(int num) {
            return num % 2 == 1;
        }

        private void OnClick() {
            if(_action != null && _guildBossModel != null) {
                _action.Invoke(_guildBossModel);
            }
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var guildBossBuffItem = (item as UIGuildBossMainBuffItem);
            var buffList = _guildBossModel.GetBuffConfigList();
            guildBossBuffItem?.SetData(buffList[index]);
        }
    }
}
