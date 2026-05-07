using System;
using HotFix_Project.Model;

namespace HotFix_Project.UI.View {
    public partial class UIGuildTeamSlotItem : UIBindMonoBehaviour {
        private Action _emptyAciton;

        private UIHeadView _headView = new UIHeadView();
        private Action<GuildMemberModel> _occupiedAction;

        public long Uid {
            get {
                if (Data == null) {
                    //DBug.LogError("【组队】数据错误");
                    return 0;
                }

                return (long)Data.Uid;
            }
        }

        public GuildMemberModel Data { get; private set; }

        private void Awake() {
            _headView.SetBindScript(_scriptUIHead);
        }

        private void OnDestroy() {
            if (_headView != null) {
                _headView.ClearBinds();
                _headView = null;
            }
        }

        public void SetupOccupied(
            GuildMemberModel data,
            bool isLeader,
            bool isInRoom = false,
            FriendBubbleView.FriendBubblePivot bubblePivot = FriendBubbleView.FriendBubblePivot.Left) {
            Data = data;

            _goOccupied.gameObject.SetActive(true);
            _goEmpty.gameObject.SetActive(false);
            _goLeader.gameObject.SetActive(isLeader);
            _goInRoom.gameObject.SetActive(isInRoom);

            _headView.SetData(Data,bubblePivot: bubblePivot);
            SetName(Data.Name);
            SetLevel(Data.Level.ToString());
        }

        public void SetupEmpty(Action emptyAction) {
            _emptyAciton = emptyAction;

            _goOccupied.gameObject.SetActive(false);
            _goEmpty.gameObject.SetActive(true);

            _btnEmpty?.RemoveAllListeners();
            _btnEmpty?.AddListener(OnEmptyClick);
        }

        public void SetEmptyButtonEnabled(bool isEnabled) {
            if (_btnEmpty == null) {
                return;
            }

            _btnEmpty.enabled = isEnabled;
        }

        private void SetName(string title) {
            _textName?.SetText(title);
        }

        private void SetLevel(string level) {
            _textLevel?.SetText(level);
        }

        private void OnEmptyClick() {
            _emptyAciton?.Invoke();
        }
    }
}