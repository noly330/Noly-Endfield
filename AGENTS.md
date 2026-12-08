# Noly-Endfield

Unity 2022.3 第三人称动作游戏原型。单程序集 `Assembly-CSharp`（无 asmdef），依赖 VContainer / UniTask / Addressables / Input System / Cinemachine / DOTween。
MCP `mcp-unity` 已连接，可在编辑器内直接执行操作。

结构参考 `Alex-Rachel/TEngine` 与 `krogh-jacobsen/unity-code-style-guide` 的 AGENTS.md（均为 MIT），已按本项目裁剪，不适用的工具链条目删除。

使用中文交流、记录决策和交付结果。**以当前源码和实际工具结果为依据**，不把旧文档当 API 保证。
不确定就问，不要替我猜。**先给方案，等我确认再动手**（除非我说「直接改」）。

## 工作方式

1. 动手前先读相关实现，并跑一次 `git status`：保留我已有的修改，**不要恢复我删掉的文件**
2. 按影响面选验证：小改直接做；跨模块 / 高风险 / 超过 3 个文件，先写 `Docs/Design/YYYY-MM-DD-<topic>-plan.md`（≤60 行：目标 / 现状 / 步骤 / 验收 / 风险），给我看
3. 一步一验证，边改边编译；中途换方案要说
4. 交付时说明三件事：改了什么、实际跑了哪些验证、剩余风险。**没跑过的检查不能写成「通过」**
5. 收尾把结论写进 `Docs/Notes/<分类>/<kebab-topic>.md`（按 `Docs/NOTES-STYLE.md`，≤120 行），计划文件标「已完成」并链过去。一次性小改可跳过笔记

## 验证

```text
execute_menu_item("Assets/Refresh")   # 刷新资源、重生成 csproj
recompile_scripts                     # 必须 0 error / 0 warning
get_console_logs                      # 有异常就贴出来
```

- 纯 Markdown / 文档改动：不触发 Unity 编译
- C# 改动：上面三条全跑；不是 0 就继续修，不要交半成品
- 带 UI / 表现的改动：额外写手动回归路径（开哪个界面、点哪个按钮、看什么现象）
- 不要 `dotnet build`：csproj 由 Unity 生成，路径经常过期
- 项目暂无测试工程；要加 EditMode 测试先问我

## Unity 红线（违反会静默损坏工程）

- 不手写、不改 `.meta`：GUID 归 Unity 管，写错会让所有引用失效
- 不直接编辑 `.unity` / `.prefab` / `.asset` / `.anim` / `.mat` 的 YAML
- 移动 / 改名 / 删除资产时 `.meta` 必须跟着走（`git mv` 可以，但必须成对移动）
- 重命名序列化字段必须加 `[FormerlySerializedAs("旧名")]`，否则 Inspector 里的值会静默丢失
- 序列化 enum 不重排、不重编号（存的是整数，重排会让旧资产映射错位）
- `Library/` `Temp/` `obj/` `Logs/` `UserSettings/` 是生成物：不编辑、不提交

## 已知陷阱

- **Behavior Designer 的任务类必须留在全局命名空间**：`Assets/BehaviourTree/*.asset` 按类型全名序列化任务，加了 `namespace` 会让任务反序列化成 null，行为树空转、角色站着不动，且编译不报错。
- 命名空间/目录改名后要跑一次游戏冒烟：编译通过 ≠ 运行时引用没断。

## 设计：SOLID 怎么用

目的只有一个：**降低下次改动的成本**，不是让类图好看。

- **S** 一个类只因为一个原因而改；但别拆成「一个方法一个类」
- **O** 用组合和数据驱动扩展，不为「以后可能要」预埋抽象
- **L** 子类不破坏父类契约；重写方法里出现 `throw new NotImplementedException()` 就是设计错了
- **I** 接口按调用方需要切，不要十个方法的大接口
- **D** 依赖走 VContainer 注入；`Instance` 单例只留给真正的全局服务

**不抽接口的判据**：问自己「改这里要连带改几处」。答案是 1 就保持现状，是 N 再拆。

```csharp
// Avoid：只有一个实现，也没有测试替换需求，就先造接口
public interface IInventoryService { void Add(Item item); }

// Accept：先用具体类型，第二个实现真的出现时再抽
[Inject] private InventoryService _inventory;
```

例外：为了能在 EditMode 单测里塞 fake，可以直接抽接口。

## 边界

- 不引入新包 / 新框架，需要时先问
- 删除、覆盖、改包依赖、切平台、真实构建：**单独问我**，方案通过不等于允许发布
- 不重排无关代码、不改无关命名、不顺手「优化」
- 不删我不认识的代码，先问
- 不自动 commit、不 push

## 文档

- 只有「代码读不出来」的才写：决策原因、坑、验证步骤、未做的 TODO
- 能读出来的（类结构、调用链、字段含义）不写
- 文档写错比没有更糟：改代码时同步改文档，或者直接删
- 拿不准要不要写，先问

## 提交

- 中文提交信息，前缀 `feat:` / `fix:` / `refactor:` / `docs:` / `chore:`
- 我让你提交才提交

## 代码风格

- 私有字段 `_camelCase`，公开成员 `PascalCase`；跟随所在文件既有风格，不混改
- 注释用中文，和现有文件一致
- 新代码用 `UniTask`，不新增协程或 `Task`
