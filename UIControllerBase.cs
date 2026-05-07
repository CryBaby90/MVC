using HotFix_Project.UI.View;
using System;
using System.Collections;
using System.Collections.Generic;
using Datap;
using HotFix_Project.Model;
using HotFix_Project.Table;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI {

    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(GraphicRaycaster))]
    [RequireComponent(typeof(Canvas))]
    [RequireComponent(typeof(CanvasGroup))]

    public abstract class UIControllerBase : IViewEventBase {
        // 窗口状态
        public enum EFrameState {
            Close = 0,  // 关闭状态
            FadeIn,     // 淡入状态
            Opening,    // 打开中
            Open,       // 打开状态
            FadeOut,    // 淡出状态
        }

        protected IView _viewBase;

        protected Canvas _windowCanvas;                                          // 窗口Canvas
        protected CanvasGroup _windowCanvasGroup;                                // 窗口CanvasGroup
        protected GraphicRaycaster _graphicRaycaster;                          // 窗口GraphicRaycaster
        protected RectTransform _rootTransform;                                // 窗口Root节点
        protected GameObject _obj;                                             // 窗口GameObject

        protected EFrameState _state = EFrameState.Close;                      // 窗口状态

        protected UIParam _UIParam;                                            // 最近一次打开传入参数
        protected bool _isInit = false;                                        // 是否已初始化
        protected bool _eventRegistered = false;                               // 是否已自动注册UI事件
        protected UIBindScript _bindScript = null;                             // 序列化绑定脚本
        protected UIControllerBase _parentWindow;                              // 父窗口，只是逻辑上的父子关系，关闭父窗口会自动关闭其所有子窗口
        protected List<UIControllerBase> _childWindowList;                         // 子窗口

        private string _prefabPath;                                            //预设体路径
        // 登记的UI和Net事件
        protected Dictionary<EUIEventID, HashSet<ClientEventSystem.UIEventHandler>> _uiEventProcessors = new Dictionary<EUIEventID, HashSet<ClientEventSystem.UIEventHandler>>();


        public EFrameState WindowState {
            get { return _state; }
        }

        public void SetOpening() {
            _state = EFrameState.Opening;
        }

        public int SortingOrder => _sortingOrder;

        public int LayerId => _layerId;

        private int _layerId;
        public int _sortingOrder;

        public void SetSortingLayerId(int layerId) {
            if (_windowCanvas != null) {
                _windowCanvas.sortingLayerID = layerId;
                CanvasSortingUpdate();
            }
            _layerId = layerId;
        }

        public void SetSortingOrder(int order) {
            if (_windowCanvas != null) {
                _windowCanvas.sortingOrder = order;
                CanvasSortingUpdate();
            }
            _sortingOrder = order;
            UIManager.Instance.ResortTopBarViewConfigs();
        }

        //是否是全屏界面
        public virtual bool IsFullScreen => true;

        //是否自己管理全屏界面的显示隐藏
        public virtual bool IsSelfControlActive => false;

        //是否自己管理sortingOrder
        public virtual bool IsSelfOrder => false;
        //自身是否依赖某些界面，在这里配置就会将当前界面的sortingOrder设置为当前配置的list里当前显示的最上层的order + 1
        public virtual List<Type> OverFloatingPanels => null;

        //是否全局界面，在切系统时不会被关闭
        public virtual bool IsGlobal => false;
        //是否显示Topbar
        public virtual bool IsShowTopbar => true;

        //是否强制同步加载prefab
        public virtual bool IsForceSync => false;

        //是否关闭时仅隐藏
        public virtual bool IsHideWhenClose => false;

        //是否允许同时打开多个
        public virtual bool IsMultiSupport => false;

        //在unity编辑器里点击菜单栏的Tools->UI->检查设置controller的layer，会自动检查所有子类controller并生成最新的函数
        //也可以手写:
        //public override int GetSortingLayerID() {
        //  return SortingLayer.NameToID("UI_Middle"); 根据界面的canvas的设置来写
        //}
        public abstract int GetSortingLayerID();

        public UIGroupLayer Layer {
            get; private set;
        }

        public Canvas WindowCanvas => _windowCanvas;
        /// <summary>
        /// 是否处于激活状态
        /// </summary>
        public bool IsActive {
            get { return mIsActive && IsVisible && _state == EFrameState.Open; }
            set {
                mIsActive = value;
                //IsVisible = value;
            }
        }

        public bool IsLoaded { get; private set; } = false;

        protected bool mIsActive;

        /// <summary>
        /// 窗口是否可见。
        /// </summary>
        public bool IsVisible {
            get {
                if(_windowCanvas == null)
                    return false;

                return _windowCanvas.enabled;
            }
            set {
                if (IsVisible != value) {
                    if (_windowCanvas != null) {
                        _windowCanvas.enabled = value;
                        _windowCanvasGroup.alpha = ((!value) ? 0f : 1f);
                        _windowCanvasGroup.interactable = value;
                        _windowCanvasGroup.blocksRaycasts = value;
                    }
                    
                    if (value) {
                        OnVisible();
                        if (_viewBase != null) _viewBase.Visible();
                    }
                    else {
                        OnInvisible();
                        if (_viewBase != null) _viewBase.InVisible();
                    }
                }
            }
        }

        public GameObject GetGameObject() { return _obj; }

        /// <summary>
        /// 检查是否可打开
        /// </summary>
        /// <param name="param">打开时的参数</param>
        /// <returns></returns>
        public virtual bool IsCanOpen(UIParam param) {
            return true;
        }

        public void InitCanvas(GameObject obj) {
            _windowCanvas = obj.GetOrAddComponent<Canvas>();
            _windowCanvas.pixelPerfect = false;
            _windowCanvasGroup = obj.GetOrAddComponent<CanvasGroup>();
            _windowCanvasGroup.alpha = 1f;
            _windowCanvas.sortingLayerID = _layerId;
            _windowCanvas.sortingOrder = _sortingOrder;
        }

        /// <summary>
        /// 界面初始化
        /// </summary>
        public void Init(GameObject obj) {
            //DBug.LogFormat("[HotFix] ControllerBase 开始初始化 {0}", obj);
            if (!_isInit) {
                _obj = obj;

                _bindScript = obj.GetComponent<UIBindScript>();
                _viewBase = CreateView();
                _rootTransform = obj.GetOrAddComponent<RectTransform>();

                _graphicRaycaster = obj.GetOrAddComponent<GraphicRaycaster>();
                _graphicRaycaster.ignoreReversedGraphics = true;

                OnInit();
                OnAddEventHandlers();

                _isInit = true;
            }
            //DBug.LogFormat("[HotFix] ControllerBase 初始化完成");
        }

        /// <summary>
        /// 由UIManager成功加载界面后调用
        /// </summary>
        /// <param name="name"></param>
        /// <param name="userData"></param>
        public void Open(UIGroupLayer layer, GameObject obj, UIParam userData) {
            //DBug.LogFormat("[HotFix] ControllerBase 打开界面 {0} {1} {2} {3}", GetType().Name, obj, openTime, userData);
            if (_state == EFrameState.Open || _state == EFrameState.FadeIn) {
                OnRefresh(userData);
                return;
            }

            _UIParam = userData;
            _state = EFrameState.Open;

            Init(obj);

            if (layer != UIGroupLayer.Invalid) {
                Layer = layer;
            }
            else {
                Layer = GetLayer();
            }
            SetLayer(Layer);
            // 注册登记的UI和Net事件。
            RegisterEventHandler();
            try {
                OnOpen(userData);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnOpen Error:{e.Message} {e.StackTrace}");
            }

            if (_viewBase != null) {
                UIParam param;
                try {
                    param = GetViewParam();
                }
                catch (Exception e) {
                    param = _UIParam;
                    DBug.LogError($"[HotFix] ControllerBase GetViewParam Error:{e.Message} {e.StackTrace}");
                }
                _viewBase.Open(param, _bindScript, this);
            }
            IsActive = true;         

        }

        public void OpenComplete(UIParam userData) {
            try {
                OnOpenComplete(userData);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnOpenComplete Error:{e.Message} {e.StackTrace}");
            }
            //DBug.LogFormat("[HotFix] ControllerBase 打开界面 Open完成");
            IsLoaded = true;
        }

        UIGroupLayer GetLayer() {
            if (WindowCanvas != null) {
                string layerName = WindowCanvas.sortingLayerName;
                if (layerName.Equals("UI_Middle")) {
                    return UIGroupLayer.Middle;
                }

                if (layerName.Equals("UI_Bottom")) {
                    return UIGroupLayer.Bottom;
                }

                if (layerName.Equals("UI_Background")) {
                    return UIGroupLayer.BackGround;
                }

                if (layerName.Equals("UI_CustomOrder")) {
                    return UIGroupLayer.Custom;
                }

                if (layerName.Equals("UI_Top")) {
                    return UIGroupLayer.Top;
                }

                if (layerName.Equals("UI_TopMost")) {
                    return UIGroupLayer.TopMost;
                }
            }
            return UIGroupLayer.Invalid;
        }

        void SetLayer(UIGroupLayer layer) {
            switch (layer) {
                case UIGroupLayer.BackGround:
                    WindowCanvas.sortingLayerName = "UI_Background";
                    break;
                case UIGroupLayer.Bottom:
                    WindowCanvas.sortingLayerName = "UI_Bottom";
                    break;
                case UIGroupLayer.Middle:
                    WindowCanvas.sortingLayerName = "UI_Middle";
                    break;
                case UIGroupLayer.Top:
                    WindowCanvas.sortingLayerName = "UI_Top";
                    break;
                case UIGroupLayer.Custom:
                    WindowCanvas.sortingLayerName = "UI_CustomOrder";
                    break;
                case UIGroupLayer.TopMost:
                    WindowCanvas.sortingLayerName = "UI_TopMost";
                    break;
            }
        }

        public void Refresh(UIParam userData, UIGroupLayer layer = UIGroupLayer.Invalid) {
            try {
                if (layer != UIGroupLayer.Invalid) {
                    Layer = layer;
                }
                else {
                    Layer = GetLayer();
                }
                SetLayer(Layer);
                if (!IsSelfControlActive) {
                    IsActive = true;
                    IsVisible = true;
                }
                _state = EFrameState.Open;
                OnRefresh(userData);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnRefresh Error:{e.Message} {e.StackTrace}");
            }
        }

        public void RefreshOrder(){
            OnCanvasOrderRefresh();
        }

        /// <summary>
        /// 超链接打开
        /// </summary>
        /// <param name="userData"></param>
        public void OpenLink(string userData) {
            try {
                OnOpenLink(userData);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnOpenLink Error:{e.Message} {e.StackTrace}");
            }
        }

        /// <summary>
        /// 请调用UIManager CloseUI关闭界面
        /// </summary>
        public void Close() {
            if (_state == EFrameState.Close)
                return;

            _state = EFrameState.Close;
            if (_viewBase != null) {
                _viewBase.Close();
            }

            if (_childWindowList != null) {
                for (int i = _childWindowList.Count - 1; i >= 0; --i) {
                    _childWindowList[i].CloseSelf();
                }
                _childWindowList.Clear();
            }

            //IsActive = false;
            try {
                OnClose();
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnClose Error:{e.Message} {e.StackTrace}");
            }

            _bindScript = null;

            //StopAllCoroutines();
            UnRegisterEventHandler();
            _parentWindow?.RemoveChildWindow(this);
        }

        /// <summary>
        /// 关闭自己
        /// </summary>
        protected void CloseSelf() {
            UIManager.GetInstance().CloseUI(this);
        }


        public void FixedUpdate(int delta) {
            try {
                OnFixedUpdate(delta);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnFixedUpdate Error:{e.Message} {e.StackTrace}");
            }
            if (_viewBase != null)
                _viewBase.FixedUpdate(delta);
        }

        public void Update(int delta) {
            try {
                OnUpdate(delta);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnUpdate Error:{e.Message} {e.StackTrace}");
            }
            if (_viewBase != null)
                _viewBase.Update(delta);
        }

        public void LateUpdate(int delta) {
            try {
                OnLateUpdate(delta);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ControllerBase OnLateUpdate Error:{e.Message} {e.StackTrace}");
            }
            if (_viewBase != null)
                _viewBase.LateUpdate(delta);
        }


        /// <summary>
        /// 登记需要绑定的UI事件，在OnAddEventHandlers的实现中调用。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="eventHandler"></param>
        protected void AddUIEventHandler(EUIEventID id, ClientEventSystem.UIEventHandler eventHandler) {
            HashSet<ClientEventSystem.UIEventHandler> eventHandlers;
            if (!_uiEventProcessors.TryGetValue(id, out eventHandlers)) {
                eventHandlers = new HashSet<ClientEventSystem.UIEventHandler>();
                _uiEventProcessors.Add(id, eventHandlers);
            }

            // 如果已经过了事件自动注册时机，添加时注册。
            if (eventHandlers.Add(eventHandler) && _eventRegistered) {
                UIEventSystem.GetInstance().RegisterEventHandler((int)id, eventHandler);
            }
        }

        //protected void AddUIEventHandler(EUIEventID id, ClientEventSystem.UIEventHandler eventHandler) {
        //    AddUIEventHandler(id, eventHandler as Delegate);
        //}

        //protected void AddUIEventHandler<T1>(EUIEventID id, ClientEventSystem.UIEventHandler<T1> eventHandler) {
        //    AddUIEventHandler(id, eventHandler as Delegate);
        //}
        //protected void AddUIEventHandler<T1, T2>(EUIEventID id, ClientEventSystem.UIEventHandler<T1, T2> eventHandler) {
        //    AddUIEventHandler(id, eventHandler as Delegate);
        //}

        //protected void AddUIEventHandler<T1, T2, T3>(EUIEventID id, ClientEventSystem.UIEventHandler<T1,T2,T3> eventHandler) {
        //    AddUIEventHandler(id, eventHandler as Delegate);
        //}

        //protected void AddUIEventHandler<T1, T2, T3, T4>(EUIEventID id, ClientEventSystem.UIEventHandler<T1, T2, T3, T4> eventHandler) {
        //    AddUIEventHandler(id, eventHandler as Delegate);
        //}

        /// <summary>
        /// 解除绑定的UI事件，随时可以调用。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="eventHandler"></param>
        protected void RemoveUIEventHandler(EUIEventID id, ClientEventSystem.UIEventHandler eventHandler) {
            HashSet<ClientEventSystem.UIEventHandler> eventHandlers;
            if (_uiEventProcessors.TryGetValue(id, out eventHandlers)) {
                eventHandlers.Remove(eventHandler);
            }

            // 反注册时无论列表中有没有，都进行反注册。
            UIEventSystem.GetInstance().UnRegisterEventHandler((int)id, eventHandler);
        }


        /// <summary>
        /// 注册登记的UI，Open时自动调用。
        /// </summary>
        private void RegisterEventHandler() {
            foreach (KeyValuePair<EUIEventID, HashSet<ClientEventSystem.UIEventHandler>> pair in _uiEventProcessors) {
                foreach (ClientEventSystem.UIEventHandler handler in pair.Value) {
                    UIEventSystem.GetInstance().RegisterEventHandler((int)pair.Key, handler);
                }
            }

            _eventRegistered = true;
        }

        /// <summary>
        /// 反注册登记的UI和Net事件，在Close时自动调用。
        /// </summary>
        private void UnRegisterEventHandler() {
            foreach (KeyValuePair<EUIEventID, HashSet<ClientEventSystem.UIEventHandler>> pair in _uiEventProcessors) {
                foreach (ClientEventSystem.UIEventHandler handler in pair.Value) {
                    UIEventSystem.GetInstance().UnRegisterEventHandler((int)pair.Key, handler);
                }
            }
            _uiEventProcessors.Clear();
            _eventRegistered = false;
        }

        /// <summary>
        /// 加载Object
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="path">路径</param>
        /// <param name="userData">自定义数据</param>
        /// <param name="callBack">回调</param>
        public void LoadObject<T>(string path, Transform parent, object userData, Action<UnityEngine.Object, object> callBack) {
            UIManager.Instance.LoadObject<T>(this, path, parent, userData, callBack);
        }

        /// <summary>
        /// 开启协程
        /// </summary>
        /// <param name="routine"></param>
        public ulong StartCoroutine(IEnumerator routine)
        {
            return UIManager.GetInstance().StartCoroutine(this, routine);
        }

        /// <summary>
        /// 关闭协程(指定)
        /// </summary>
        public void StopCoroutine(ulong coroutineId)
        {
            UIManager.GetInstance().StopCoroutine(this, coroutineId);
        }

        /// <summary>
        /// 关闭协程(界面所有)
        /// </summary>
        public void StopCoroutine()
        {
            UIManager.GetInstance().StopCoroutine(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="routine"></param>
        public void Invoke(Action action, float delay = 0f, bool ignoreTimeScale = true) {
            UIManager.GetInstance().StartInvoke(this, action, delay, ignoreTimeScale);
        }

        /// <summary>
        /// 屏蔽指定的canvasGroup射线开关一段时间
        /// </summary>
        public void StopInteraction(CanvasGroup targetCanvasGroup, float waitingTime) {
            targetCanvasGroup.blocksRaycasts = false;
            StartCoroutine(WatingInteractionRecover(targetCanvasGroup,waitingTime));
        }

        IEnumerator WatingInteractionRecover(CanvasGroup targetCanvasGroup,float waitingTime) {
            while (waitingTime > 0) {
                waitingTime -= Time.deltaTime;
                if (waitingTime < 0) {
                    targetCanvasGroup.blocksRaycasts = true;
                }
                yield return 1;
            }
        }

        protected void AddChildWindow(UIControllerBase child) {
            if (child == null)
                return;

            if (_childWindowList == null) {
                _childWindowList = new List<UIControllerBase>();
            }
            if (_childWindowList.Contains(child)) {
                return;
            }

            _childWindowList.Add(child);
        }

        protected void RemoveChildWindow(UIControllerBase child) {
            if (_childWindowList != null && _childWindowList.Contains(child)) {
                _childWindowList.Remove(child);
            }
        }

        public void SetParent(UIControllerBase parent) {
            _parentWindow?.RemoveChildWindow(this);
            _parentWindow = parent;
            parent?.AddChildWindow(this);
        }

        public UIControllerBase GetParent() {
            return _parentWindow;
        }

        #region VirtualFunction

        /// <summary>
        /// 初始化，只会调用一次，在OnOpen之前
        /// </summary>
        protected virtual void OnInit() {
        }

        /// <summary>
        /// 绑定UI事件
        /// </summary>
        protected virtual void OnAddEventHandlers() {
        }

        /// <summary>
        /// 超链接方式打开的接口,如果需要以外部超链接方式打开frame,则需实现此函数
        /// </summary>
        /// <param name="param"> UIManager.OpenLinkFrame时传入的参数 </param>
        protected virtual void OnOpenLink(string param) {
        }

        /// <summary>
        /// view已经初始化过了
        /// <param name="userData"> UIManager.OpenFrame时传入的参数 </param>
        /// </summary>
        protected virtual void OnOpenComplete(UIParam userData) {

        }

        /// <summary>
        /// OnLoadUIComplete 之后
        /// </summary>
        public virtual void OnOpenCallBack() {

        }


        /// <summary>
        /// 打开界面成功后调用，如果有FadeIn动画，在FadeIn动画完成后调用,view还未初始化
        /// </summary>
        /// <param name="userData"> UIManager.OpenFrame时传入的参数 </param>
        protected virtual void OnOpen(UIParam userData) {
        }

        /// <summary>
        /// 刷新界面(打开已打开的界面)时调用
        /// </summary>
        protected virtual void OnRefresh(UIParam userData) {

        }

        protected virtual void OnCanvasOrderRefresh(){}

        /// <summary>
        /// 关闭界面时调用，如果有FadeOut动画，在FadeOut动画完成后调用。
        /// </summary>
        protected virtual void OnClose() {
        }

        /// <summary>
        /// 释放界面，OnDestroy时调用，OnClose只是关掉，并不一定会释放界面
        /// </summary>
        protected virtual void OnRelease() {
        }

        /// <summary>
        /// 由不可见状态变成可见状态
        /// </summary>
        protected virtual void OnVisible() {
        }

        /// <summary>
        /// 由可见状态变成不可见状态
        /// </summary>
        protected virtual void OnInvisible() {
        }

        /// <summary>
        /// 返回调用View.Open的参数
        /// </summary>
        /// <returns></returns>
        protected virtual UIParam GetViewParam() { return _UIParam; }

        /// <summary>
        /// 返回预制体对应的路径，必须由子类实现
        /// </summary>
        /// <returns></returns>
        public abstract string GetPrefabPath();

        /// <summary>
        /// 返回最终预设体路径(可能外部配置)
        /// </summary>
        /// <returns></returns>
        public string GetFinalPrefabPath(){
            if(string.IsNullOrEmpty(_prefabPath)){
                return GetPrefabPath();
            }

            return _prefabPath;
        }

        /// <summary>
        /// 设置预设体路径
        /// </summary>
        /// <param name="path"></param>
        public void SetPrefabPath(string path){
            _prefabPath = path;
        }

        protected abstract IView CreateView();

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="deltaTime">帧时间毫秒</param>
        public virtual void OnFixedUpdate(int deltaTime) { }
        public virtual void OnUpdate(int deltaTime) { }
        public virtual void OnLateUpdate(int deltaTime) {}

        public virtual void OnCloseHandler() {
            UIManager.GetInstance().CloseUI(this);
        }

        public virtual void Backspace() {
            if (_parentWindow != null) {
                _parentWindow.OnCloseHandler();
            }
            else {
                OnCloseHandler();
            }
        }

        private void CanvasSortingUpdate()
        {
            if (!_isInit)
            {
                return;
            }
            
            OnCanvasSortingUpdate();
        }

        protected virtual void OnCanvasSortingUpdate() {}

        #endregion

        //#if UNITY_EDITOR
        //        public class SendPkgUtility { }
        //#endif

    }
}
