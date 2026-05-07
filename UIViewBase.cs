using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project.UI.View {
    /// 虚函数：
    /// 1：OnInit，界面初始化，只会调用一次。
    /// 3：OnOpen，每个UIFrameBase的子界面自己调用
    /// 4：OnClose，关闭UI界面后调用，如果有FadeOut动画，在FadeOut动画完成后调用。
    /// 5：OnRelease，释放UI界面。
    /// 6：OnFixedUpdate，对于处于Open状态的界面，每帧调用。
    /// 6：OnUpdate，对于处于Open状态的界面，每帧调用。
    /// 6：OnLateUpdate，对于处于Open状态的界面，每帧调用。
    public interface IView {
        void FixedUpdate(int delta);
        void Update(int delta);
        void LateUpdate(int delta);
        void Release();
        void Open(UIParam param, UIBindScript bindScript, UIControllerBase controller);
        void Close();

        void Visible();
        void InVisible();
    }

    public interface ILoadObject {
        void LoadObject<T>(string path, Transform parent, object userData, Action<UnityEngine.Object, object> onComplete);
    }

        //需要controller处理的事件
    public interface IViewEventBase {
        void OnCloseHandler();//关闭
    }

    public enum EViewStaus {
        Open,
        Close
    }

    public abstract class UIViewBase : AutoBind, IView, ILoadObject {
        protected bool _isInit = false;
        protected UIControllerBase _controller = null;                   
        public UIControllerBase Controller => _controller;
        protected IViewEventBase _clickEvent { get { return _controller; } }
        EViewStaus _status;
        private void _Init()
        {
            //DBug.LogFormat("[HotFix] ViewBase 初始化开始");
            try {
                OnInit();
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnInit Error:{e.Message} {e.StackTrace}");
            }
            //CollectAutoCreateBindScripts();
            _isInit = true;
            //DBug.LogFormat("[HotFix] ViewBase 初始化完成");
        }

        public void Open(UIParam param, UIBindScript bindScript, UIControllerBase controller)
        {
            //DBug.LogFormat("[HotFix] ViewBase Open开始{0} {1}", param, bindScript);
            _status = EViewStaus.Open;
            _controller = controller;

            SetBindScript(bindScript);
            CollectAutoCreateBindScripts();
            try {
                OnOpen(param);
            }
            catch(Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnOpen Error:{e.Message} {e.StackTrace}");
            }
            _Init();
            //DBug.LogFormat("[HotFix] ViewBase Open完成");
        }

        public void FixedUpdate(int delta) {
            try {
                OnFixedUpdate(delta);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnFixedUpdate Error:{e.Message} {e.StackTrace}");
            }
        }

        //delta:毫秒
        public void Update(int delta)
        {
            try {
                OnUpdate(delta);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnUpdate Error:{e.Message} {e.StackTrace}");
            }
        }


        public void LateUpdate(int delta) {
            try {
                OnLateUpdate(delta);
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnLateUpdate Error:{e.Message} {e.StackTrace}");
            }
        }

        public void Close()
        {
            try {
                OnClose();
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnClose Error:{e.Message} {e.StackTrace}");
            }
            DestroyAllAutoCreateBindScripts();
            Release();
            _status = EViewStaus.Close;
            StartCoroutine(ClearController());
        }

        IEnumerator ClearController() {
            yield return null;
            if (_status == EViewStaus.Close)
                _controller = null;
        }

        public void Release()
        {
            ClearBinds();
            try {
                OnRelease();
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnRelease Error:{e.Message} {e.StackTrace}");
            }
            _isInit = false;
        }

        public void Visible() {
            try {
                OnVisible();
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnVisible Error:{e.Message} {e.StackTrace}");
            }
        }

        public void InVisible() {
            try {
                OnInVisible();
            }
            catch (Exception e) {
                DBug.LogError($"[HotFix] ViewBase OnInVisible Error:{e.Message} {e.StackTrace}");
            }
        }

        protected virtual void OnInit(){}
        protected virtual void OnOpen(UIParam param){}
        protected virtual void OnFixedUpdate(int delta){}
        protected virtual void OnUpdate(int delta){}
        protected virtual void OnLateUpdate(int delta){}
        protected virtual void OnClose(){}
        protected virtual void OnRelease(){}
        protected virtual void OnVisible(){ }
        protected virtual void OnInVisible(){ }

        public void LoadObject<T>(string path, Transform parent, object userData, Action<UnityEngine.Object, object> onComplete) {
            if (_controller != null) {
                _controller.LoadObject<T>(path, parent, userData, onComplete);
            }
        }

        /// <summary>
        /// 开启协程
        /// </summary>
        /// <param name="routine">指定协程方法</param>
        protected ulong StartCoroutine(IEnumerator routine)
        {
            return _controller?.StartCoroutine(routine) ?? 0;
        }
        
        /// <summary>
        /// 关闭协程
        /// </summary>
        /// <param name="coroutineId">指定协程id</param>
        protected void StopCoroutine(ulong coroutineId)
        {
            _controller?.StopCoroutine(coroutineId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="action"></param>
        /// <param name="delay"></param>
        /// <param name="ignoreTimeScale"></param>
        public void Invoke(Action action, float delay = 0, bool ignoreTimeScale = true) {
            _controller?.Invoke(action, delay, ignoreTimeScale);
        }

        #region AutoBind脚本的管理
        List<AutoBind> _autoBindScripts = new List<AutoBind>();
        void CollectAutoCreateBindScripts() {
            foreach (var script in _autoBindScripts) {
                script.OnDestroy();
                script.ClearBinds();
            }

            _autoBindScripts.Clear();

            if (gameObject != null) {
                var coms = gameObject.GetComponentsInChildren<UIBindScript>(true);
                foreach (var com in coms) {
                    //try {
                        //需要自动创建的autoBind脚本
                        if (com.ScriptInstance is AutoBind autoBind && !(com.ScriptInstance is UIViewBase)) {
                        //DBug.Log($"auto bind is {autoBind} instance is {com.ScriptInstance}");
                        //TODO ilruntime error!
                            //if (!(autoBind is Widgets.UIScrollRect)) {
                                _autoBindScripts.Add(autoBind);
                            //}
                    }
                    if (com is UIAutoCreateBindScript && (com as UIAutoCreateBindScript).IsAutoCreate) {
                            AutoBind script = AutoBind.InitComponent(com);
                            if (script != null){
                                script.SetBindScript(com);
                                _autoBindScripts.Add(script);
                            }
                        }
                    //}
                    //catch (Exception e){
                        //DBug.LogError($"[Hotfix] UIViewBase CollectAutoCreateBindScripts:{e.Message}");
                    //}
                }
            }
        }

        void DestroyAllAutoCreateBindScripts() {
            foreach (var script in _autoBindScripts) {
                try {
                    script.OnDestroy();
                    script.ClearBinds();
                }
                catch (Exception e){
                    DBug.LogError($"[Hotfix] UIViewBase DestroyAllAutoCreateBindScripts:{e.Message}, {e.StackTrace}");
                }
            }

            _autoBindScripts.Clear();
            if (gameObject != null) {
                var coms = gameObject.GetComponentsInChildren<UIBindScript>();
                foreach (var com in coms) {
                    if (com.ScriptInstance is AutoBind && !(com.ScriptInstance is UIViewBase)) {
                        var bind = (com.ScriptInstance as AutoBind);
                        if (!bind.IsCustomClear) {
                            try {
                                bind.OnDestroy();
                                bind.ClearBinds();
                            }
                            catch (Exception e) {
                                DBug.LogError($"[Hotfix] UIViewBase Destroy BindScripts:{e.Message}, {e.StackTrace}");
                            }
                        }
                    }
                }
            }
        }

        #endregion
    }

#if DEBUG
    #region 定义空类,禁止在View层使用,报编译错误 只在DEBUG模式生效
    //public class AppManager { }
    //public class UIManager { }
    //public class MetaManager { }
    #endregion 定义空类,禁止在View层使用,报编译错误
#endif

}