using Assets.ILRunTime_Project.Widgets;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    public enum UIGuildLogViewType {
        None,
        GuildLog,
        GuildBossLog,
        GuildPveMessage,
    }

    public partial class UIGuildLogView : UIPopWindow {
        public interface IViewEvent : IViewEventBase {
            
        }

        [SerializeField] protected UIButton _closedBtn;
        [SerializeField] protected UIBindScript _uIScrollAutoBind;
        [SerializeField][VarArray(2)] protected List<string> _itemPrefabPaths;
        [SerializeField] protected Vector2 _tileUISize;
        [SerializeField] protected UIGuildLogItem _guildLogItem;

        protected UIScrollVarietyRect _uIScrollVarietyRect = new UIScrollVarietyRect();

        protected List<string> _contentList = new List<string>();

        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);

            Init();
            if (param is UIParam<IReadOnlyList<IGuildRecord>> uiParam) {
                var recordList = uiParam.Value;
                UpdateView(recordList);
            }
        }

        public virtual void UpdateView(IReadOnlyList<IGuildRecord> recordList) {
            _contentList.Clear();
            var listVec = new List<Vector2>();
            var sortList = new List<int>();

            DateTime lastDate = DateTime.MinValue;
            for (int i = 0; i < recordList.Count; ++i) {
                var record = recordList[i];

                var startTime = TimeUtility.StartTime;
                var time = startTime.AddSeconds(record.Time);
                if (time.Year != lastDate.Year || time.Month != lastDate.Month || time.Day != lastDate.Day) {
                    lastDate = time;
                    listVec.Add(_tileUISize);
                    sortList.Add(0);
                    if (HotFix_Project.Utility.GameUtility.GlobalUtility.GetIsCurLangNeedSwapDateAndMonth())
                        _contentList.Add(time.ToString("dd-MM") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space));
                    else
                        _contentList.Add(time.ToString("MM-dd") + ExtensionLocalizationString.GetSpecialLansignStr(ExtensionLocalizationString.SpecialLansign.Space));
                }

                var content = record.GetRecordContent();
                _guildLogItem.SetData(content);
                var vec = _guildLogItem.GetItemSize();
                listVec.Add(vec);
                sortList.Add(1);
                _contentList.Add(content);
            }
            _uIScrollVarietyRect.SetElementAmount(listVec, sortList);
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
        }

        protected virtual void Init() {
            _closedBtn.Setup(ClickClosedBtn);

            _uIScrollVarietyRect.SetBindScript(_uIScrollAutoBind);
            _uIScrollVarietyRect.onItemVisiable = OnItemVisiable;
            _uIScrollVarietyRect.InitialLizeWithExternalElement(_itemPrefabPaths, _controller);
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }

        private void OnItemVisiable(UIScrollElement item) {
            int index = item.m_index;
            var logItem = (item as UIGuildLogItem);
            logItem?.SetData(_contentList[index]);
        }
    }
}

