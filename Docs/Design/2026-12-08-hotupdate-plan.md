# 热更新接入计划（Addressables + HybridCLR）

> 2026-12-08 ｜ `main` ｜ 进行中（第 1 步未开始）
> 学习 / 求职项目：先跑通可演示的代码热更，再逐组接入资源热更。

## 结论

采用「AOT 启动器 + `Assembly-CSharp` 整体热更」的最小改造：新增 `Endfield.Bootstrap` 和 `Boot` 场景，加载热更 DLL 后再进 `GameLauncher`；业务代码、Behavior Designer、VContainer 均不移动。先 Windows 后 Android，先代码后资源。

## 现状

- Unity 2022.3.62f3c1（中国版），Windows/Android IL2CPP 模块已装；HybridCLR v9.1.0 需先验证 Installer。
- 单 `Assembly-CSharp`，混有 Behavior Designer Runtime、DOTween firstpass、生成的 `PlayerInput.cs`；拆 asmdef 风险高。
- Addressables 1.22.3 已有 UI / Operator / Enemy / VFX 本地组，远程 catalog 未开；启动场景只有 `GameLauncher.unity`，脚本全在场景里。

## 步骤

| # | 目标 | 关键改动 | 状态 |
|---|---|---|---|
| 1 | 环境基线 | 装 HybridCLR 9.1.0、Installer、IL2CPP / .NET Framework / 关裁剪；打出可运行基线包 | ⬜ |
| 2 | 本地 DLL 热更 | 新增 `Endfield.Bootstrap` + `Boot.unity`；DLL 放 StreamingAssets；`Assembly.Load` 后进 GameLauncher | ⬜ |
| 3 | DLL 进 Addressables | 新建 `Hot Update` 组，DLL / manifest / AOT metadata 走本地 Addressables | ⬜ |
| 4 | 远程 catalog | 开远程 catalog + Addressables Hosting；`Hot Update` 组切远程 | ⬜ |
| 5 | 资源热更 | 按 UI Texture → UI Prefab → Operator → Enemy → VFX 逐组切远程 | ⬜ |
| 6 | 增量更新 | 归档 `addressables_content_state.bin`，接 `ContentUpdateScript` | ⬜ |
| 7 | 场景热更（可选） | `GameLauncher.unity` 进 Addressables，Boot 按 key 加载 | ⬜ |

## 关键设计

- AOT：`Assets/Bootstrap/Endfield.Bootstrap.asmdef`，只依赖 Addressables / UniTask / HybridCLR.Runtime。
- 热更：`hotUpdateAssemblies = ["Assembly-CSharp"]`，AOT 侧不引用业务程序集。
- 启动：Boot 加载 DLL / AOT metadata → `Assembly.Load` → `SceneManager.LoadScene("GameLauncher")`。
- 构建：`Assets/Editor/HotUpdateBuildTools.cs` 提供「完整包」和「内容更新」两个菜单。

## 验收

- [ ] IL2CPP 基线包可启动，Boot → GameLauncher 正常。
- [ ] 只替换 DLL，不重新打包，代码改动生效。
- [ ] 远程 catalog 能检测并下载新内容，旧包不重新构建。
- [ ] 无 `MissingMethodException` / `InvalidKeyException` / missing script；行为树、UI、现有 Addressables 资源正常。

## 风险与回滚

| 风险 | 应对 |
|---|---|
| 中国版 IL2CPP 与 HybridCLR 不匹配 | 第 1 步先验证；失败则换 v8.x 或停止 |
| 场景内热更脚本加载顺序 | Boot 首场景；第 2 步先验证 |
| Addressables 类型缓存 | DLL 先加载；必要时重载 catalog |
| AOT 泛型缺失 | 关裁剪、加载 metadata、保持 Faster Runtime |
| 行为树资产反序列化 | 不改任务类名/命名空间，保持 `Assembly-CSharp` |

回滚：删除 Boot 场景并恢复 GameLauncher 为第 0 场景，移除 `Hot Update` 组，即可回到改造前。

## 进度

| 日期 | 事项 | 状态 |
|---|---|---|
| 2026-12-08 | 创建计划 | ✅ |
| — | 第 1 步 环境基线 | ⬜ |
