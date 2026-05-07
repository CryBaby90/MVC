# MVC 框架说明

> Unity + HybridCLR 热更新 MVC 框架使用指南

---

## 目录

- [一、框架结构](#一框架结构)
- [二、MVC 三层职责](#二mvc-三层职责)
  - [1. Model 层（数据层）](#1-model-层数据层)
  - [2. Controller 层（控制层）](#2-controller-层控制层)
  - [3. View 层（视图层）](#3-view-层视图层)
- [三、数据流向](#三数据流向)
- [四、创建新 UI 的步骤](#四创建新-ui-的步骤)
- [五、核心特性](#五核心特性)
- [六、生命周期详解](#六生命周期详解)
- [七、事件系统](#七事件系统)
- [八、UIManager 使用](#八uimanager-使用)

---

## 一、框架结构

```
MVC/
├── UIControllerBase.cs      # Controller 基类
├── UIViewBase.cs            # View 基类
│
├── Airspace/                # 空域系统示例
│   ├── Controller/          # 控制器
│   │   ├── UIAirspaceEntryPanelController.cs
│   │   ├── UIAirspaceGameOverController.cs
│   │   └── ...
│   └── View/                # 视图
│
└── Guild/                   # 公会系统示例
    ├── Controller/          # 控制器
    │   ├── UIGuildHallController.cs
    │   ├── UIGuildTaskController.cs
    │   └── ...
    ├── View/                # 视图
    │   ├── UIGuildHallView.cs
    │   └── ...
    ├── GuildDataManager.cs  # Model 数据管理器
    └── ...
```

---

## 二、MVC 三层职责

### 1. Model 层（数据层）

**基类定义**：

```csharp
// 数据管理器基类
public abstract class DataManagerBase {
    public virtual void Init() { }
    public virtual void UnInit() { }
    public virtual void Clear() { }
    public virtual void Update(int delta) { }
    public virtual void LateUpdate(int delta) { }

    // 网络协议监听
    protected void AddNetListener(CSMsgID msgId, Action<ServerPkg> callBack);
    protected void AddNetListener(Csbattle.CSMsgID msgId, Action<Csbattle.ServerPkg> callBack);
}

// 单例数据管理器
public abstract class DataManagerSingleton<TDataManager> : DataManagerBase
    where TDataManager : DataManagerSingleton<TDataManager>
{
    static private TDataManager s_instance;
    static public TDataManager Instance { get { return s_instance; } }
}
```

**职责**：
- 管理游戏数据
- 处理网络协议
- 提供 API 供 Controller 调用
- 发送 UI 事件通知数据变化

**示例**：`GuildDataManager.cs`

```csharp
public class GuildDataManager : DataManagerSingleton<GuildDataManager> {
    // 公会数据
    public GuildModel MyGuild { get; private set; }

    // 请求数据
    public bool SendClanDataAllReq(long clanId) {
        // 发送网络请求...
    }

    // 处理协议
    protected override void Init() {
        base.Init();
        AddNetListener(CSMsgID.KCsmsgClanDataAllMyGuild, OnClanDataAll);
    }

    private void OnClanDataAll(ServerPkg pkg) {
        // 解析数据
        // 发送 UI 事件
        UIEventSystem.GetInstance().SendEvent((int)EUIEventID.OnClanDataAllMyGuild);
    }
}
```

---

### 2. Controller 层（控制层）

**基类定义**：

```csharp
public abstract class UIControllerBase : IViewEventBase {
    // 窗口状态
    public enum EFrameState {
        Close = 0,
        FadeIn,
        Opening,
        Open,
        FadeOut,
    }

    // 必须实现的方法
    public abstract int GetSortingLayerID();      // UI 层级
    public abstract string GetPrefabPath();       // 预制体路径
    protected abstract IView CreateView();        // 创建 View

    // 生命周期虚函数
    protected virtual void OnInit() { }           // 初始化（一次）
    protected virtual void OnAddEventHandlers() { }  // 注册事件
    protected virtual void OnOpen(UIParam userData) { }  // 打开
    protected virtual void OnRefresh(UIParam userData) { } // 刷新
    protected virtual void OnClose() { }          // 关闭
    protected virtual void OnRelease() { }        // 释放

    // 帧更新
    public virtual void OnUpdate(int deltaTime) { }
    public virtual void OnLateUpdate(int deltaTime) { }

    // UI 事件注册
    protected void AddUIEventHandler(EUIEventID id, UIEventHandler handler);
    protected void RemoveUIEventHandler(EUIEventID id, UIEventHandler handler);

    // 协程管理
    public ulong StartCoroutine(IEnumerator routine);
    public void StopCoroutine(ulong coroutineId);

    // 打开子界面
    public void LoadObject<T>(string path, Transform parent, object userData, Action<UnityEngine.Object, object> callBack);
}
```

**职责**：
- 业务逻辑处理
- 响应用户交互
- 调用 Model 层获取/更新数据
- 控制 View 的显示/隐藏
- 处理 UI 事件

**示例**：`UIGuildHallController.cs`

```csharp
namespace HotFix_Project.UI {
    public class UIGuildHallController : UIControllerBase, UIGuildHallView.IViewEvent {
        // ========== 必须实现 ==========

        public override int GetSortingLayerID() {
#if UNITY_EDITOR
            return UnityEngine.SortingLayer.NameToID("UI_Middle");
#else
            return 551264927;
#endif
        }

        public override string GetPrefabPath() {
            return "Assets/Prefabs/MetaGame/Guild/UIGuildHall.prefab";
        }

        protected override IView CreateView() {
            return new UIGuildHallView();
        }

        // ========== 生命周期 ==========

        protected override void OnOpen(UIParam userData) {
            base.OnOpen(userData);
            // 请求公会数据
            if (PlayerDataManager.Instance.RoleClanData.ClanId > 0) {
                GuildDataManager.Instance.SendClanDataAllReq(...);
            }
        }

        protected override UIParam GetViewParam() {
            // 传递数据给 View
            if (GuildDataManager.Instance.MyGuild != null)
                return new UIParam<GuildModel>(GuildDataManager.Instance.MyGuild);
            return base.GetViewParam();
        }

        protected override void OnAddEventHandlers() {
            base.OnAddEventHandlers();
            // 注册 UI 事件
            AddUIEventHandler(EUIEventID.RefreshGuildMemberInfo, RefreshGuild);
            AddUIEventHandler(EUIEventID.OnClanChangeConfig, OnClanChangeConfig);
            AddUIEventHandler(EUIEventID.OnClanChangeAnnounce, OnClanChangeAnnounce);
        }

        // ========== 事件处理 ==========

        private void RefreshGuild(UIEvent uiEvent) {
            (_viewBase as UIGuildHallView)?.UpdatePanel(GuildDataManager.Instance.MyGuild);
        }

        private void OnClanChangeAnnounce(UIEvent uiEvent) {
            var ui = UIManager.Instance.GetUI<UIInputPopupController>();
            ui?.OnCloseHandler();
            (_viewBase as UIGuildHallView)?.UpdateAnnounce(GuildDataManager.Instance.MyGuild.Annouce);
        }

        // ========== View 事件回调 ==========

        public void ClickLogBtn() {
            UIManager.Instance.OpenUI<UIGuildLogController>(new UIParam<UIGuildLogViewType>(UIGuildLogViewType.GuildLog));
        }

        public void ClickBubbleApply() {
            UIManager.Instance.OpenUI<UIGuildApplicantController>();
        }

        public void ClickBubbleAnnounce() {
            ushort maxTextLenth = (ushort)ClanMisc.KClanMiscMaxAnnounce;
            UIManager.Instance.OpenUI<UIInputPopupController>(
                new UIParam<string, string, ushort, UnityAction<string>>(
                    "编辑公告",
                    GuildDataManager.Instance.MyGuild.Annouce,
                    maxTextLenth,
                    ClickChangeAnnounce
                )
            );
        }

        private void ClickChangeAnnounce(string announce) {
            GuildDataManager.Instance.SendClanChangeAnnounceReq(...);
        }
    }
}
```

---

### 3. View 层（视图层）

**基类定义**：

```csharp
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

public abstract class UIViewBase : AutoBind, IView {
    protected UIControllerBase _controller;
    public UIControllerBase Controller => _controller;
    protected IViewEventBase _clickEvent { get { return _controller; } }

    // 生命周期虚函数
    protected virtual void OnInit() { }
    protected virtual void OnOpen(UIParam param) { }
    protected virtual void OnClose() { }
    protected virtual void OnRelease() { }
    protected virtual void OnUpdate(int delta) { }
    protected virtual void OnVisible() { }
    protected virtual void OnInVisible() { }
}
```

**职责**：
- UI 组件展示
- 处理用户点击事件
- 通过接口委托给 Controller
- 只负责显示，不处理业务逻辑

**示例**：`UIGuildHallView.cs`

```csharp
namespace HotFix_Project.UI.View {
    public partial class UIGuildHallView : UIViewBase {
        // ========== 事件接口定义 ==========
        public interface IViewEvent : IViewEventBase {
            void ClickInfoBtn();
            void ClickLogBtn();
            void ClickBubbleApply();
            void ClickBubbleAnnounce();
            void ClickBubbleConfig();
            void ClickBubbleSearch();
            void ClickBubbleQuit();
            void ClickRenameBtn();
            void ClickLivenessTipsBtn(RectTransform rect);
            void ClickPowerTipsBtn(RectTransform rect);
            void ClickMemberLivenessTips(GuildMemberModel memberModel, RectTransform rect);
        }

        // ========== UI 组件引用 ==========
        [SerializeField] CanvasGroup _rootCanvans;
        [SerializeField] UIButton _closedBtn;
        [SerializeField] UIButton _logBtn;
        [SerializeField] Text _title;
        [SerializeField] Text _name;
        [SerializeField] Text _level;
        [SerializeField] Text _announce;
        [SerializeField] UIScrollRect _uIScrollRect;

        GuildModel _guildModel;

        // ========== 生命周期 ==========
        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            Init();
            if (param is UIParam<GuildModel> uiParam) {
                UpdatePanel(uiParam.Value);
            }
        }

        protected override void OnClose() {
            base.OnClose();
            _closedBtn?.Dispose();
            _logBtn?.Dispose();
            _processSlider.onValueChanged.RemoveAllListeners();
        }

        // ========== 初始化 ==========
        private void Init() {
            _rootCanvans.alpha = 0;
            _uIScrollRect.Initialize(_controller);
            _uIScrollRect.onItemVisiable = OnItemVisiable;

            // 绑定按钮事件
            _closedBtn?.Setup(ClickClosedBtn);
            _logBtn?.Setup(ClickLogBtn);
            _infoBtn?.Setup(ClickInfoBtn);
        }

        // ========== 更新显示 ==========
        public void UpdatePanel(GuildModel guildModel, bool refreshList = true) {
            this._guildModel = guildModel;
            if (_guildModel == null) return;

            _guildHead?.SetIcon(_guildModel.HeadIcon);
            _name?.SetText(_guildModel.Name);
            _level?.SetText("Lv." + _guildModel.Level);
            _announce?.SetText(_guildModel.Annouce);
            _memberCount?.SetText($"{_guildModel.Members.Count}/{_guildModel.MaxMember}");

            if (refreshList) {
                _uIScrollRect?.SetElementAmount(_guildModel?.Members?.Count ?? 0);
            }

            _rootCanvans.alpha = 1;
        }

        public void UpdateAnnounce(string announce) {
            _announce?.SetText(announce);
        }

        public void UpdateName(string name) {
            _name.SetText(name);
        }

        // ========== 按钮点击（委托给 Controller）==========
        private void ClickLogBtn() {
            (_clickEvent as IViewEvent)?.ClickLogBtn();
        }

        private void ClickInfoBtn() {
            (_clickEvent as IViewEvent)?.ClickInfoBtn();
        }

        private void ClickClosedBtn() {
            _clickEvent?.OnCloseHandler();
        }
    }
}
```

---

## 三、数据流向

```
用户点击按钮
    ↓
View 层捕获事件
    ↓
委托给 Controller (通过 IViewEvent 接口)
    ↓
Controller 调用 Model 获取/更新数据
    ↓
Model 处理逻辑（网络请求、数据计算等）
    ↓
Model 发送 UI 事件通知数据变化
    ↓
Controller 监听到事件，调用 View 更新显示
```

---

## 四、创建新 UI 的步骤

### 步骤 1：创建 Controller

```csharp
using HotFix_Project.UI;
using HotFix_Project.UI.View;

namespace HotFix_Project.UI {
    public class UIMyPanelController : UIControllerBase, UIMyPanelView.IViewEvent {
        // ========== 必须实现 ==========

        public override int GetSortingLayerID() {
            return SortingLayer.NameToID("UI_Middle");
        }

        public override string GetPrefabPath() {
            return "Assets/Prefabs/MyPanel/UIMyPanel.prefab";
        }

        protected override IView CreateView() {
            return new UIMyPanelView();
        }

        // ========== 生命周期 ==========

        protected override void OnOpen(UIParam userData) {
            base.OnOpen(userData);
            // 请求数据
            // MyDataManager.Instance.GetData();
        }

        protected override void OnAddEventHandlers() {
            base.OnAddEventHandlers();
            // 注册 UI 事件
            AddUIEventHandler(EUIEventID.OnMyDataChanged, OnDataChanged);
        }

        // ========== 事件处理 ==========

        private void OnDataChanged(UIEvent uiEvent) {
            (_viewBase as UIMyPanelView)?.UpdateDisplay();
        }

        // ========== View 事件回调 ==========

        public void OnClickClose() {
            this.OnCloseHandler();
        }

        public void OnClickConfirm() {
            // 处理确认逻辑
            MyDataManager.Instance.SendConfirmReq();
        }
    }
}
```

### 步骤 2：创建 View

```csharp
using HotFix_Project.UI.View;
using UnityEngine;
using UnityEngine.UI;

namespace HotFix_Project.UI.View {
    public class UIMyPanelView : UIViewBase {
        // ========== 事件接口 ==========
        public interface IViewEvent : IViewEventBase {
            void OnClickClose();
            void OnClickConfirm();
        }

        // ========== UI 组件 ==========
        [SerializeField] Text _titleText;
        [SerializeField] Text _contentText;
        [SerializeField] UIButton _closeBtn;
        [SerializeField] UIButton _confirmBtn;

        // ========== 生命周期 ==========
        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            InitButtons();
        }

        protected override void OnClose() {
            base.OnClose();
            _closeBtn?.Dispose();
            _confirmBtn?.Dispose();
        }

        // ========== 初始化 ==========
        private void InitButtons() {
            _closeBtn?.Setup(ClickClose);
            _confirmBtn?.Setup(ClickConfirm);
        }

        // ========== 更新显示 ==========
        public void UpdateDisplay() {
            // 更新 UI 显示
            _contentText.SetText("数据已更新");
        }

        public void SetTitle(string title) {
            _titleText.SetText(title);
        }

        // ========== 按钮点击 ==========
        private void ClickClose() {
            (_clickEvent as IViewEvent)?.OnClickClose();
        }

        private void ClickConfirm() {
            (_clickEvent as IViewEvent)?.OnClickConfirm();
        }
    }
}
```

### 步骤 3：创建 Unity 预制体

1. 创建 UI Canvas
2. 设置 Sorting Layer 为 `UI_Middle`
3. 添加 UI 组件（Text、Button 等）
4. 添加 `UIBindScript` 组件
5. 绑定 View 中的字段

### 步骤 4：打开 UI

```csharp
// 打开 UI
UIManager.Instance.OpenUI<UIMyPanelController>();

// 带参数打开
UIManager.Instance.OpenUI<UIMyPanelController>(new UIParam<string>("我的面板"));

// 关闭 UI
UIManager.Instance.CloseUI<UIMyPanelController>();
```

---

## 五、核心特性

| 特性 | 说明 |
|------|------|
| **生命周期管理** | Init → Open → Refresh → Close → Release |
| **事件系统** | 全局 UI 事件分发 `UIEventSystem` |
| **协程管理** | Controller 级别的协程生命周期 |
| **参数传递** | `UIParam<T>` 泛型参数传递，支持多参数 |
| **分层管理** | UI_Background → UI_Bottom → UI_Middle → UI_Top → UI_TopMost |
| **热更新支持** | 配合 HybridCLR 实现代码热更新 |
| **自动绑定** | `UIBindScript` 自动绑定 UI 组件 |
| **对象池** | 隐藏的 UI 对象缓存复用 |

---

## 六、生命周期详解

### Controller 生命周期

```csharp
// 1. Init - 只调用一次
protected virtual void OnInit() {
    // 初始化组件引用
    // 初始化变量
}

// 2. OnAddEventHandlers - 注册事件
protected virtual void OnAddEventHandlers() {
    AddUIEventHandler(EUIEventID.SomeEvent, OnSomeEvent);
}

// 3. OnOpen - 每次打开时调用
protected virtual void OnOpen(UIParam userData) {
    // 请求数据
    // 设置初始状态
}

// 4. OnRefresh - 刷新已打开的界面
protected virtual void OnRefresh(UIParam userData) {
    // 刷新数据显示
}

// 5. OnUpdate / OnLateUpdate - 每帧调用
public virtual void OnUpdate(int deltaTime) { }
public virtual void OnLateUpdate(int deltaTime) { }

// 6. OnClose - 关闭时调用
protected virtual void OnClose() {
    // 保存状态
}

// 7. OnRelease - 释放时调用（OnDestroy）
protected virtual void OnRelease() {
    // 释放资源
}
```

### View 生命周期

```csharp
// 1. OnOpen - 打开时调用
protected virtual void OnOpen(UIParam param) {
    // 初始化 UI 组件
    // 绑定事件
    // 更新显示
}

// 2. OnUpdate - 每帧调用
protected virtual void OnUpdate(int delta) {
    // 动画更新
}

// 3. OnVisible / OnInVisible - 显示/隐藏切换
protected virtual void OnVisible() { }
protected virtual void OnInVisible() { }

// 4. OnClose - 关闭时调用
protected virtual void OnClose() {
    // 清理事件监听
}

// 5. OnRelease - 释放时调用
protected virtual void OnRelease() {
    // 释放资源
}
```

---

## 七、事件系统

### UI 事件定义

```csharp
// UIEventID.cs
public enum EUIServerEventID {
    // 网络事件
}

public enum EUIClientEventID {
    // 客户端事件
}

public enum EUITimerEventID {
    // 定时器事件
}

public enum EUIEventID : uint {
    // 通用事件
    OnGuildDataChanged = 10001,
    OnPlayerInfoChanged = 10002,
    // ...
}
```

### 发送事件

```csharp
// 发送无参数事件
UIEventSystem.GetInstance().SendEvent((int)EUIEventID.OnGuildDataChanged);

// 发送带参数事件
UIEventSystem.GetInstance().SendEvent((int)EUIEventID.OnPlayerInfoChanged, playerData);
```

### 监听事件

```csharp
protected override void OnAddEventHandlers() {
    base.OnAddEventHandlers();
    AddUIEventHandler(EUIEventID.OnGuildDataChanged, OnGuildDataChanged);
}

private void OnGuildDataChanged(UIEvent uiEvent) {
    // 处理事件
    var data = uiEvent.GetData<GuildModel>();
    (_viewBase as UIGuildHallView)?.UpdatePanel(data);
}
```

---

## 八、UIManager 使用

### 打开 UI

```csharp
// 基础打开
UIManager.Instance.OpenUI<UIMyPanelController>();

// 带参数打开（单参数）
UIManager.Instance.OpenUI<UIMyPanelController>(new UIParam<string>("标题"));

// 带参数打开（多参数）
UIManager.Instance.OpenUI<UIMyPanelController>(
    new UIParam<string, int>("标题", 100)
);

// 带回调打开
UIManager.Instance.OpenUI<UIMyPanelController>(
    new UIParam<Action<bool>>(OnResult)
);
```

### 关闭 UI

```csharp
// 关闭指定 UI
UIManager.Instance.CloseUI<UIMyPanelController>();

// 关闭所有 UI
UIManager.Instance.CloseAllUI();

// 关闭指定层级的 UI
UIManager.Instance.CloseLayerUI(UIGroupLayer.Middle);
```

### 获取 UI

```csharp
// 获取已打开的 UI
var ui = UIManager.Instance.GetUI<UIMyPanelController>();
if (ui != null) {
    // 调用 UI 方法
    ui.Refresh();
}
```

### UI 状态检查

```csharp
// 检查 UI 是否已打开
bool isOpen = UIManager.Instance.IsOpen<UIMyPanelController>();

// 获取当前打开的 UI 数量
int count = UIManager.Instance.GetOpenUICount();
```

---

## 九、注意事项

### 热更新限制（HybridCLR）

在 **热更新代码** 中禁止使用：
- ❌ Lambda 表达式 `() => {}`
- ❌ LINQ 查询 `.Where()`
- ❌ async/await
- ❌ 闭包/匿名方法

正确写法：
```csharp
// ❌ 错误
button.onClick.AddListener(() => OnClick());

// ✅ 正确
button.onClick.AddListener(OnClick);

// ❌ 错误
var filtered = list.Where(x => x > 0).ToList();

// ✅ 正确
List<int> filtered = new List<int>();
foreach (int item in list) {
    if (item > 0) {
        filtered.Add(item);
    }
}
```

### View 层规范

- View 只负责显示，不处理业务逻辑
- View 通过接口委托事件给 Controller
- View 不能直接访问 DataManager
- View 不能直接打开其他 UI

### Controller 层规范

- Controller 处理所有业务逻辑
- Controller 调用 Model 获取/更新数据
- Controller 通过接口回调 View 更新显示
- Controller 负责协程的管理

---

## 十、完整示例

### 示例：简单的确认弹窗

**Controller**：

```csharp
public class UIConfirmPopupController : UIControllerBase, UIConfirmPopupView.IViewEvent {
    private string _message;
    private Action<bool> _callback;

    public override int GetSortingLayerID() => SortingLayer.NameToID("UI_Top");
    public override string GetPrefabPath() => "Assets/Prefabs/Popup/UIConfirmPopup.prefab";
    protected override IView CreateView() => new UIConfirmPopupView();

    protected override UIParam GetViewParam() {
        return new UIParam<string>(_message);
    }

    protected override void OnOpen(UIParam userData) {
        base.OnOpen(userData);
        if (userData is UIParam<string, Action<bool>> param) {
            _message = param.Value1;
            _callback = param.Value2;
        }
    }

    public void OnClickConfirm() {
        _callback?.Invoke(true);
        OnCloseHandler();
    }

    public void OnClickCancel() {
        _callback?.Invoke(false);
        OnCloseHandler();
    }
}
```

**View**：

```csharp
public class UIConfirmPopupView : UIViewBase {
    public interface IViewEvent : IViewEventBase {
        void OnClickConfirm();
        void OnClickCancel();
    }

    [SerializeField] Text _messageText;
    [SerializeField] UIButton _confirmBtn;
    [SerializeField] UIButton _cancelBtn;

    protected override void OnOpen(UIParam param) {
        base.OnOpen(param);
        if (param is UIParam<string> p) {
            _messageText.SetText(p.Value);
        }
        _confirmBtn?.Setup(ClickConfirm);
        _cancelBtn?.Setup(ClickCancel);
    }

    protected override void OnClose() {
        base.OnClose();
        _confirmBtn?.Dispose();
        _cancelBtn?.Dispose();
    }

    private void ClickConfirm() {
        (_clickEvent as IViewEvent)?.OnClickConfirm();
    }

    private void ClickCancel() {
        (_clickEvent as IViewEvent)?.OnClickCancel();
    }
}
```

**使用**：

```csharp
UIManager.Instance.OpenUI<UIConfirmPopupController>(
    new UIParam<string, Action<bool>>("确定要退出吗？", (result) => {
        if (result) {
            // 确认退出
        }
    })
);
```

---

*本文档基于项目实际代码整理，供参考使用。*
