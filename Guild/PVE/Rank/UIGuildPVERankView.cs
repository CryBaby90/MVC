using HotFix_Project.Model;
using HotFix_Project.Table;
using HotFix_Project.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View
{
    public partial class UIGuildPVERankView : UIViewBase
    {
        public interface IViewEvent : IViewEventBase
        {
            void OnChangePage(PageTypeIndex pageType);
            void PullClanBriefInfo(PageTypeIndex pageType);
            void OnRewardClick(PageTypeIndex pageType);
            void OnGuildHeadAction(ulong uid);
        }

        public struct ViewData
        {
            public IReadOnlyDictionary<int, IReadOnlyList<IRankModel>> RankDic;
            public IReadOnlyDictionary<int, IReadOnlyList<IRoleBriefInfo>> RoleBriefDic;
            public IReadOnlyDictionary<int, IRankModel> SelfRankDic;
            public IReadOnlyDictionary<int, (string, string, string)> TitleDic;
            public IReadOnlyList<string> TagNames;
        }

        public enum PageTypeIndex
        {
            None = -1,
            Progress,
            Personal,
            World,
        }

        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _rewardBtn;
        [SerializeField] Text _titleText;
        [SerializeField] Text _nameType;
        [SerializeField] Text _rankTypeText;
        [SerializeField] Text _noTipText;
        [SerializeField, VarArray(3)] List<RankSubPanelPodiumView> _podims;
        [SerializeField] RankSubPanelItem _selfItem;
        [SerializeField] GameObject _topBg;
        [SerializeField] GameObject _rankPanel;
        [SerializeField] CanvasGroup _noTips;
        [SerializeField] UIScrollRect _uIScrollRect;
        [SerializeField] UIScrollRect _tagScrollRect;
        [SerializeField] ToggleGroup _toggleGroup;

        PageTypeIndex _pageType = PageTypeIndex.None;

        PageTypeIndex PageType
        {
            get { return _pageType; }
            set
            {
                if (_pageType == value) return;
                _pageType = value;
                if ((int)_pageType < _viewData.TagNames.Count)
                {
                    _titleText.SetText(_viewData.TagNames[(int)_pageType]);
                }

                _pullBriefInfo = false;
                (_clickEvent as IViewEvent)?.OnChangePage(_pageType);
                UpdateView(_viewData.RankDic, _viewData.RoleBriefDic, _viewData.SelfRankDic);
            }
        }

        ViewData _viewData;
        IReadOnlyList<IRankModel> _curRankList;
        IReadOnlyList<IRoleBriefInfo> _curRoleBriefList;

        private bool _pullBriefInfo = false;

        protected override void OnOpen(UIParam param)
        {
            base.OnOpen(param);

            Init();

            if (param is UIParam<ViewData, int> uiParam)
            {
                _viewData = uiParam.Value1;
                PageType = (PageTypeIndex)uiParam.Value2;
                _tagScrollRect.SetElementAmount(_viewData.TagNames.Count);
            }
        }

        protected override void OnClose()
        {
            base.OnClose();
            _closedBtn?.Dispose();
        }

        private void Init()
        {
            _closedBtn?.Setup(ClickClosedBtn);
            _rewardBtn?.Setup(ClickRewardBtn);
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            _tagScrollRect.Initialize(_controller);
            _tagScrollRect.onItemVisiable = OnTagVisiable;
            _tagScrollRect.OnCreateItemsComplete = OnTagCreateItemsComplete;
        }

        private void OnItemVisiable(UIScrollElement element)
        {
            var index = element.m_index + 3; //前三个不显示
            var item = (element as RankSubPanelItem);
            item?.SetData(_curRankList[index], _curRoleBriefList[index], _uIScrollRect);
            item?.ClearHeadEvent();
            if (PageType == PageTypeIndex.Progress)
            {
                item?.SetHeadAction(OnGuildHeadAction);
            }

            if (index >= 35 && _pullBriefInfo == false)
            {
                (_clickEvent as IViewEvent)?.PullClanBriefInfo(PageType);
                _pullBriefInfo = true;
            }
        }

        private void OnTagVisiable(UIScrollElement element)
        {
            var index = element.m_index;
            var item = (element as UIGuildRankTag);
            item?.SetData(_toggleGroup, _viewData.TagNames[index], OnTagClick);
        }

        private void OnTagCreateItemsComplete()
        {
            _tagScrollRect.ScrollToItem((int)PageType);
            var element = _tagScrollRect.GetElemenet((int)PageType) as UIGuildRankTag;
            element?.Select();
        }

        private void OnTagClick(int index)
        {
            PageType = (PageTypeIndex)index;
        }

        public void ClickClosedBtn()
        {
            _clickEvent?.OnCloseHandler();
        }

        private void ClickRewardBtn()
        {
            (_clickEvent as IViewEvent)?.OnRewardClick(PageType);
        }

        public void UpdateView(IReadOnlyDictionary<int, IReadOnlyList<IRankModel>> rankDic,
            IReadOnlyDictionary<int, IReadOnlyList<IRoleBriefInfo>> infoDic,
            IReadOnlyDictionary<int, IRankModel> selfRankDic)
        {
            _viewData.RankDic = rankDic;
            _viewData.RoleBriefDic = infoDic;
            _viewData.SelfRankDic = selfRankDic;
            (string, string, string) titles;

            void SetData(int rankType)
            {
                _viewData.RankDic.TryGetValue(rankType, out _curRankList);
                _viewData.RoleBriefDic.TryGetValue(rankType, out _curRoleBriefList);
                _viewData.TitleDic.TryGetValue(rankType, out titles);
                _viewData.SelfRankDic.TryGetValue(rankType, out var rankModel);
                _selfItem.SetSelfItem(rankModel, (ERankType)rankType);
            }

            if (PageType == PageTypeIndex.Progress)
            {
                SetData((int)ERankType.RankTypeClanPveProgress);
            }
            else if (PageType == PageTypeIndex.Personal)
            {
                SetData((int)ERankType.RankTypeClanPvePersonal);
            }
            else
            {
                SetData((int)ERankType.RankTypeClanPveWorldPersonal);
            }

            _rewardBtn.gameObject.SetActive(PageType == PageTypeIndex.World);

            _nameType.SetText(titles.Item1);
            _rankTypeText.SetText(titles.Item2);
            _noTipText.SetText(titles.Item3);
            if (_curRankList.Count <= 0)
            {
                _noTips.alpha = 1;
                _topBg.SetActive(false);
                _rankPanel.SetActive(false);
                foreach (var podim in _podims)
                {
                    podim.gameObject.SetActive(false);
                }
            }
            else
            {
                _noTips.alpha = 0;
                _topBg.SetActive(true);
                _rankPanel.SetActive(true);
                if (_curRankList.Count == _curRoleBriefList.Count)
                {
                    var count = _curRankList.Count - 3 > 0 ? _curRankList.Count - 3 : 0;
                    _uIScrollRect.SetElementAmount(count);
                }

                for (var i = 0; i < _podims.Count; ++i)
                {
                    var podim = _podims[i];
                    podim.gameObject.SetActive(true);
                    podim.ClearHeadAction();
                    if (i < _curRankList.Count && i < _curRoleBriefList.Count)
                    {
                        podim.SetData(_curRankList[i], _curRoleBriefList[i]);
                        if (PageType == PageTypeIndex.Progress)
                        {
                            podim.SetHeadAction(OnGuildHeadAction);
                        }
                    }
                    else
                    {
                        if (PageType == PageTypeIndex.Progress)
                        {
                            podim.SetEmptyGuild();
                        }
                        else
                        {
                            podim.SetEmptyPlayer();
                        }

                        podim.SetData(null, null);
                    }
                }
            }
        }

        private void OnGuildHeadAction(ulong uid)
        {
            (_clickEvent as IViewEvent)?.OnGuildHeadAction(uid);
        }
    }
}