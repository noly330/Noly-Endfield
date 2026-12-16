# 热更新接入计划（Addressables + HybridCLR）

> 2026-12-08 ｜ `main` ｜ 进行中（代码热更已完成，见 [笔记](../Notes/Unity/hotupdate-pipeline.md)）
> 学习 / 求职项目：代码热更已跑通，继续完成资源热更、增量更新和上线化收尾。

## 结论

代码热更闭环已完成：AOT 启动器 + `Assembly-CSharp` 整体热更 + 远程 Addressables。
- 代码变更走 `CompileDll → Copy Hot DLL → Build Addressables`；AOT / Bootstrap 变更才 `Generate/All` + 新主包。

## 步骤

| # | 目标 | 关键改动 | 状态 |
|---|---|---|---|
| 1 | 环境基线 | HybridCLR / IL2CPP / 关裁剪 / 基线包 | ✅ |
| 2 | 本地 DLL 热更 | `Endfield.Bootstrap` + `Boot` + StreamingAssets | ✅ |
| 3 | DLL 进 Addressables | `HotUpdate` 组 + 场景 Addressables + 类型重载 | ✅ |
| 4 | 远程 catalog | 远程 catalog + Hosting + catalog 更新检查 | ✅ |
| 5 | 资源热更 | UI Texture → UI Prefab → Operator → Enemy → VFX 逐组切远程 | ⬜ |
| 6 | 增量更新 | `ContentUpdateScript` / 归档 content state / 清理旧 bundle | ⬜ |
| 7 | 场景热更 | `Scene` 组切远程，改 `GameLauncher` 场景不重打主包 | ⬜ |

## 剩余 TODO

- [ ] 用热更恢复 C 键，验证可逆更新，然后提交当前改动
- [ ] 逐组把 Operator / UI Texture / UI Prefab / Enemy / VFX 切 Remote 并验证资源热更
- [ ] 接 Content Update 增量更新，清理 `ServerData` 旧 bundle，规划版本目录
- [ ] 把 `Scene` 组切 Remote，验证场景热更
- [ ] 移除 `HotUpdateLauncher` 临时 `OnGUI`（AOT 改动，需新主包）
- [ ] 补下载大小提示、失败重试和正式更新界面
- [ ] 拆分 AOT 元数据组，与主包版本绑定
- [ ] HTTPS / CDN、Android 真机验证
- [ ] 收尾：文档同步、删临时测试状态、提交

## 已完成验收

- ✅ IL2CPP 基线包可启动，Boot → GameLauncher 正常。
- ✅ 只替换 DLL，不重新打包，代码改动生效。
- ✅ 远程 catalog 能检测并下载新内容，旧包不重新构建。
- ✅ 无 missing script / `ArgumentNullException`；UI、行为树、Addressables 资源正常。

## 风险与回滚

| 风险 | 应对 |
|---|---|
| Addressables 类型缓存 | DLL 加载后重载 catalog |
| AOT 泛型缺失 | 关裁剪、加载 metadata、保持 Faster Runtime |
| 远程 HTTP / Hosting | 本地测试开 Always Allowed；上线换 HTTPS |

回滚：删除 Boot 场景并恢复 GameLauncher 为第 0 场景，移除 `HotUpdate` 组，即可回到改造前。

## 进度

| 日期 | 事项 | 状态 |
|---|---|---|
| 2026-12-08 | 创建计划 | ✅ |
| 2026-12-09 | 第 1 步 环境基线 | ✅ |
| 2026-12-15 | 代码热更闭环（远程 Addressables） | ✅ |
