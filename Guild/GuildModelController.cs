using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using HotFix_Project.UI.Widgets;
using HotFix_Project.Model;
using UnityEngine.UI;

namespace Guild3D{
    public class GuildModelController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Transform _root;
        [SerializeField] private RectTransform _canvas;
        
        [Header("任务")]
        [SerializeField] private Transform _taskTitlePos;
        [SerializeField] private RectTransform _taskTitle;
        [SerializeField] private UIBindScript _taskRedPointbindScript;
        private UIRedPointItem _taskRedPoint;

        [Header("捐献")]
        [SerializeField] private Transform _donateTitlePos;
        [SerializeField] private RectTransform _donateTitle;
        [SerializeField] private UIBindScript _donateRedPointbindScript;
        private UIRedPointItem _donateRedPoint;

        [Header("大厅")]
        [SerializeField] private Transform _hallTitlePos;
        [SerializeField] private RectTransform _hallTitle;
        [SerializeField] private UIBindScript _hallRedPointbindScript;
        private UIRedPointItem _hallRedPoint;

        [Header("商店")]
        [SerializeField] private Transform _shopTitlePos;
        [SerializeField] private RectTransform _shopTitle;

        [Header("Boss")]
        [SerializeField] private Transform _bossTitlePos;
        [SerializeField] private RectTransform _bossTitle;
        [SerializeField] private UIBindScript _bossRedPointbindScript;
        private UIRedPointItem _bossRedPoint;

        [Header("PVE")]
        [SerializeField] private Transform _pveTitlePos;
        [SerializeField] private RectTransform _pveTitle;
        [SerializeField] private UIBindScript _pveRedPointbindScript;
        [SerializeField] private Text _pveTitleText;
        [SerializeField] private GameObject _titleGo;
        private UIRedPointItem _pveRedPoint;

        Vector3 touchStartPos; // 触摸起始位置
        Vector3 touchEndPos; // 触摸结束位置

        Vector3 _initPos;
        float _limitBottomY = 2;
        float _limitTopY = 10;
        Tween _moveTween;

        // Start is called before the first frame update
        void Start() {
            InitCamera();
            InitUI();
        }

        private void InitCamera() {
            var fov = _mainCamera.fieldOfView;
            var size = CamCtrl.GetScreenSize();
            float ratio = 1080 * 1.0f / 1920 / (size.x * 1.0f / size.y);
            _mainCamera.fieldOfView = ratio * fov;
            _limitBottomY /= ratio;
            _limitTopY /= ratio;
            _initPos = _root.position;
            var cameraStartPos = new Vector3(_mainCamera.transform.position.x, _mainCamera.transform.position.y * ratio, _mainCamera.transform.position.z);
            _mainCamera.transform.DOMove(cameraStartPos, 0.2f).OnComplete(() => {
                AdjustUI();
            });
        }

        private void InitUI() {
            _taskRedPoint = new UIRedPointItem();
            _taskRedPoint?.SetBindScript(_taskRedPointbindScript);
            _taskRedPoint?.SetParam(-1, -1);

            _donateRedPoint = new UIRedPointItem();
            _donateRedPoint?.SetBindScript(_donateRedPointbindScript);
            _donateRedPoint?.SetParam(-1, -1);

            _hallRedPoint = new UIRedPointItem();
            _hallRedPoint?.SetBindScript(_hallRedPointbindScript);
            _hallRedPoint?.SetParam(-1, -1);

            _bossRedPoint = new UIRedPointItem();
            _bossRedPoint?.SetBindScript(_bossRedPointbindScript);
            _bossRedPoint?.SetParam(-1, -1);

            _pveRedPoint = new UIRedPointItem();
            _pveRedPoint?.SetBindScript(_pveRedPointbindScript);
            _pveRedPoint?.SetParam(-1, -1);

            _titleGo.SetActive(false);
            _pveRedPoint.gameObject.SetActive(false);
            SetPveTitle();
        }

        public void SetPveTitle() {
            var myGuild = GuildDataManager.Instance.MyGuild;
            if (myGuild != null) {
                var pveModel = myGuild.ClanPveModel;
                if (pveModel != null) {
                    if (pveModel.ActivityUnlocked) {
                        _titleGo.SetActive(true);
                        _pveTitleText.SetText(LocalizationManager.GetTranslation("ClanPveEnterGame"));
                        _pveRedPoint.gameObject.SetActive(true);
                    }
                    else {
                        var history = GuildDataManager.Instance.GetPveHistoryRank();
                        if (history != null && history.Count != 0) {
                            _titleGo.SetActive(true);
                            _pveTitleText.SetText(LocalizationManager.GetTranslation("ClanPveEnterRank"));
                        }
                    }
                }
            }
        }

        private void AdjustUI() {
            AdjustUIPos(_taskTitle, _taskTitlePos.position);
            AdjustUIPos(_donateTitle, _donateTitlePos.position);
            AdjustUIPos(_hallTitle, _hallTitlePos.position);
            AdjustUIPos(_shopTitle, _shopTitlePos.position);
            AdjustUIPos(_bossTitle, _bossTitlePos.position);
            AdjustUIPos(_pveTitle, _pveTitlePos.position);
        }

        private void AdjustUIPos(RectTransform targetRect, Vector3 pos) {
            var screenPos = _mainCamera.WorldToScreenPoint(pos);
            Vector2 targetPos = new Vector2();
            bool isRect = RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, screenPos, _mainCamera, out targetPos);
            if (isRect) {
                targetRect.anchoredPosition = targetPos;
            }
        }

        public void OnBeginDrag(PointerEventData eventData) {
            touchStartPos = eventData.position; 
        }

        public void OnDrag(PointerEventData eventData) {
            touchEndPos = eventData.position; 

            Vector3 moveDirection = (touchEndPos - touchStartPos).normalized;
            if(Mathf.Abs(moveDirection.y) < 0.2f) {
                return;
            }
            var targetY = _root.position.y;
            if (targetY + moveDirection.y >= _initPos.y + _limitBottomY) {
                return;
            }
            if (targetY + moveDirection.y <= _initPos.y - _limitTopY) {
                return;
            }
            if (_moveTween != null) {
                _moveTween.Kill();
            }
            _moveTween = DOTween.To(() => targetY, x => targetY = x, targetY + moveDirection.y, 0.05f).OnUpdate(() => {
                _root.position = new Vector3(_root.position.x, targetY, _root.position.z);
                Physics.SyncTransforms();
                AdjustUI();
            });
            _moveTween?.OnComplete(() => {
                _moveTween = null;
                touchStartPos = eventData.position;
            });
        }

        public void OnEndDrag(PointerEventData eventData) {
            touchStartPos = eventData.position;
        }
    }
}
