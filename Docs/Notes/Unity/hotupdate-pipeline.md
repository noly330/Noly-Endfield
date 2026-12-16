# 热更新：Addressables + HybridCLR 接入

> 2026-12-15 ｜ `main` ｜ 代码热更已完成

## 结论

- 主包只保留 AOT 启动器 `Endfield.Bootstrap`；业务程序集 `Assembly-CSharp` 设为热更，经 Addressables + 远程 catalog 加载。
- 代码热更闭环已验证：`CompileDll → Copy Hot DLL → Build Addressables → 重启旧包`，玩家包不重建，行为变化生效。
- 核心顺序：`InitializeAsync → CheckForCatalogUpdates/UpdateCatalogs → 加载 AOT 元数据 → Assembly.Load → 重载 catalog → LoadSceneAsync`。

## 结构

| 部分 | 位置 | 说明 |
|---|---|---|
| AOT 启动器 | `Assets/Bootstrap/Endfield.Bootstrap.asmdef` | 只引用 HybridCLR.Runtime / UniTask / Addressables |
| 启动场景 | `Assets/Scenes/Boot.unity` | Build Settings index 0，只放 `HotUpdateLauncher` + Camera |
| 热更 DLL | `Assets/HotUpdateRes/Assembly-CSharp.dll.bytes` | `Assembly-CSharp` 整体热更 |
| AOT 元数据 | `Assets/HotUpdateRes/AOT/*.dll.bytes` | 13 个，来自 `AOTGenericReferences` |
| 加载清单 | `Assets/HotUpdateRes/hotupdate_manifest.json` | 列出热更程序集和 AOT 元数据 |
| 游戏场景 | `Assets/Scenes/GameLauncher.unity` | Addressables `Scene` 组（本地） |
| 热更组 | Addressables `HotUpdate` | 15 个条目，Remote |

## 启动流程

```text
Addressables.InitializeAsync
→ CheckForCatalogUpdates / UpdateCatalogs
→ 加载 manifest、AOT 元数据、热更 DLL
→ Assembly.Load
→ LoadContentCatalogAsync（重载 catalog）
→ Addressables.LoadSceneAsync(GameLauncher)
```

两个 catalog 操作作用不同：

| 操作 | 作用 |
|---|---|
| `CheckForCatalogUpdates` + `UpdateCatalogs` | 发现并下载远程新版 catalog |
| `Assembly.Load` 后的 `LoadContentCatalogAsync` | 刷新类型缓存，让 `OperatorSO` 等热更类型可解析 |

## 地址配置

- Profile `Default`
  - `Remote.BuildPath = ServerData/[BuildTarget]`
  - `Remote.LoadPath = http://127.0.0.1:8080`（Hosting 根目录已是 `ServerData/StandaloneWindows64`，不带 `[BuildTarget]`）
- `Build Remote Catalog` 开启；`Only update catalogs manually` 开启
- `HotUpdate` 组 `Build & Load Paths = Remote`；`Scene` 组保持 Local
- Hosting：`LocalHost`，端口 8080，目录 `ServerData`
- 本地 HTTP 测试需 `Player Settings → Other Settings → Configuration → Allow downloads over HTTP = Always Allowed`
- 远程 catalog 文件名带版本号：`catalog_0.1.0.json`

## 日常热更步骤

```text
1. HybridCLR → CompileDll → ActiveBuildTarget
2. Tools → HotUpdate → Copy Hot DLL
3. Addressables Groups → Build → New Build → Default Build Script
4. 重启旧玩家包
```

- 只改业务代码：只用上面四步，不跑 `Generate/All`，不重打玩家包。
- 改 AOT / Bootstrap / 包 / 热更程序集配置：`HybridCLR → Generate/All`，同步 AOT 元数据和 manifest（当前工具只保留 DLL 复制），重建 Addressables，重打玩家包。

## 踩过的坑

| 现象 | 原因 | 解决 |
|---|---|---|
| 内置场景脚本全部 missing | 打主包时 `Assembly-CSharp` 被排除，场景脚本引用被写成 missing | `GameLauncher` 改 Addressables 场景 |
| `Operator` 图鉴为空，`ArgumentNullException` | Addressables 先初始化，热更类型 `OperatorSO` 被缓存成 `System.Object` | `Assembly.Load` 后重载 catalog |
| 找不到热更 DLL | 复制后少了 `.bytes` 后缀 | 统一用 `assemblyName + ".dll.bytes"` |
| 新 DLL 没生效 | `CompileDll` 输出在 `Library/`，没复制到 `Assets/HotUpdateRes` | 用 `Tools/HotUpdate/Copy Hot DLL` |
| Hosting 404 | URL 多写了一层 `StandaloneWindows64` | `Remote.LoadPath` 用 `http://127.0.0.1:8080` |
| Hosting 404（catalog.json） | 远程 catalog 带版本号 | 访问 `catalog_0.1.0.json` |
| HTTP 下载被拦 | `Allow downloads over HTTP` 未开启 | 本地测试设 `Always Allowed` |

## 验证

- ✅ IL2CPP 基线包可启动
- ✅ StreamingAssets 阶段替换 DLL，C 键行为变化
- ✅ Addressables 场景加载正常
- ✅ 远程 Hosting：旧玩家包不动，更新 DLL/Addressables 后行为变化生效
- ✅ Console 0 error；Player.log 无 missing script / `ArgumentNullException`

## 相关文件

- `Assets/Bootstrap/Endfield.Bootstrap.asmdef`
- `Assets/Bootstrap/HotUpdateLauncher.cs`
- `Assets/Editor/HotUpdateBuildTools.cs`
- `Assets/Scenes/Boot.unity`
- `Assets/Scenes/GameLauncher.unity`
- `Assets/HotUpdateRes/`
- `Assets/AddressableAssetsData/AssetGroups/HotUpdate.asset`
- `Assets/Scripts/Data/Catalog/OperatorCatalog.cs`
- `Assets/Scripts/Team/TeamManager.cs`
- `Docs/Design/2026-12-08-hotupdate-plan.md`
