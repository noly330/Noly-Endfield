# Unity MVVM：本项目的落地写法

> 2026-12-08 | `refactor/mvvm-ui` | 当前版本

## 结论

UI 层拆成 Model / ViewModel / View，中间靠 `BindableProperty` 做数据绑定。
整套框架只有 4 个零件、约 150 行；**新界面只写 View + ViewModel 两个类**，框架不用动。
View 不知道数据从哪来，ViewModel 不知道控件存在。

## 问题

| 位置 | 原来的问题 |
|---|---|
| `OperatorDisplayView.Refresh()` | 一行同时做：取 SO、算值、写 `text` |
| `OperatorDisplayModel` | 名为 Model 实为 UI 状态，被注册成 Singleton → 关界面不清状态 |
| View 手写 `+=` / `-=` | 漏一个就泄漏，回调打到已销毁控件 |
| `TopToolBarView` | 每个按钮一个 `AddListener`，入口散在 View |

## 方案

| 层 | 本项目的类 | 生命周期 |
|---|---|---|
| Model | `UserDataService` / `OperatorCatalog` / `TeamManager` | Singleton |
| ViewModel | `XxxViewModel : BaseViewModel` | **Transient** |
| View | `XxxView : BaseView<XxxViewModel>` | Transient（UIManager 缓存实例） |

| 零件 | 职责 |
|---|---|
| `Core/Reactive/BindableProperty.cs` | 值 + 变化通知；`Subscribe` 返回退订句柄 |
| `Core/Reactive/CompositeDisposable.cs` | 句柄容器，`Dispose` 时统一退订 |
| `Core/MVVM/BaseViewModel.cs` | VM 基类：`Subscriptions` + `Dispose` |
| `Core/UI/BaseView.cs` | `Bindings` + `Bind()` + `BaseView<TViewModel>` |
| `Core/GameLifetimeScope.cs` | 扫 `BaseViewModel` → Transient |

View 里固定这 5 句：

```csharp
class XxxView : BaseView<XxxViewModel> { }          // 1 带上 VM
ViewModel.Load();                                   // 2 读数据、算初始值
Bind(ViewModel.SomeProp, v => _text.text = v);      // 3 绑定（invokeNow 自动首刷）
ViewModel.DoSomething(arg);                         // 4 用户操作只调 VM
// 5 关界面走 UIManager.CloseView
```

数据流（点一次头像）：

```
点头像 → View 调 ViewModel.Select(id)
       → 属性变化 → 订阅回调 → 控件刷新
       → CurrentOperator 变化 → 换 3D 预览
```

两条硬规矩：

- 订阅必须在 `Load()` **之后**（否则 `invokeNow` 拿到空值）
- `Bind` 的句柄自动进 `Bindings`，`BaseView.Destroy` 统一退订；View 里不要手写 `+=` / `-=`

## 验证

- 编译：`Assets/Refresh` → `recompile_scripts`，0 error / 0 warning
- 干员展示：默认第一个、点头像全同步、重开复位、Console 无资源警告
- 分层土办法：**把 UI 全删，VM 还能编译且能跑** → 分层正确；反之 View 里出现业务判断就漏了

## 遗留

- [ ] `BaseWidget` 还没接 ViewModel（CombatHUD 的 `LinkBannerWidget` / `LinkQueueWidget`）
- [ ] `TopToolBarView` 仍是逐按钮 `AddListener`，未改 Command
- [ ] `OperatorPreview` 三处资源问题未修：`Dispose` 双重 Release、过期加载不释放、池化格子归还位置
- [ ] `OnInit` 与 `OnShown` 各 `Load()` 一次（首次重复计算，结果相同，无害）
- [ ] 无 EditMode 测试；VM 已是纯 C#，可直接补

## 相关文件

- `Assets/Scripts/Core/Reactive/{BindableProperty,CompositeDisposable}.cs`
- `Assets/Scripts/Core/MVVM/BaseViewModel.cs`
- `Assets/Scripts/Core/UI/BaseView.cs`、`BaseWidget.cs`
- `Assets/Scripts/Module/UI/OperatorDisplay/{OperatorDisplayView,OperatorDisplayViewModel}.cs`
- `Docs/Design/2026-11-16-mvvm-refactor-plan.md`
