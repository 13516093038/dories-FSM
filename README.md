# Dories FSM

有限状态机（FSM）与流程（Procedure）运行时模块。

## 安装

在 Unity `Packages/manifest.json` 中加入：

```json
"com.dories.fsm": "https://github.com/13516093038/dories-FSM.git#v1.1.0",
"com.dories.componentization": "https://github.com/13516093038/dories-componentization.git#v1.0.0",
"com.dories.reference": "https://github.com/13516093038/dories-reference.git#v1.0.0"
```

通过 Git URL 安装时，传递依赖不会自动解析，需同时声明 `componentization` 与 `reference`。

## 功能

- **FsmSystem / FsmEntity**：创建、启动、切换、销毁状态机。生命周期只走 `FsmSystem`（`CreateFsm` / `DestroyFsm`）。
- **ProcedureSystem**：在 FSM 之上封装游戏流程，自身作为状态机拥有者。
- **运行时监视**：Play Mode 下自动生成 `[Dories Fsm Debugger]`，在 Inspector 中查看当前状态与已注册状态。
- **单元测试**：`Tests/Runtime`，可在 Test Runner 的 EditMode 中运行。

## 用法

```csharp
var fsmSystem = new FsmSystem();
var fsm = fsmSystem.CreateFsm(owner, "Player");
fsm.AddState(new IdleState());
fsm.AddState(new WalkState());
fsm.Start<IdleState>();

// 销毁必须走管理器
fsmSystem.DestroyFsm(fsm);
fsmSystem.Dispose();
```

流程：

```csharp
var procedureSystem = new ProcedureSystem();
procedureSystem.Initialize(new ProcedureLaunch(), new ProcedureLoad(), new ProcedureGame());
procedureSystem.StartProcedure<ProcedureLaunch>();
procedureSystem.Dispose();
```

业务程序集重写状态回调时使用 `protected override`（不要写 `protected internal override`）。

## Sample

打开 `Sample/FsmSampleScene`，或在空场景挂上 `ProcedureSampleBootstrap`。

流程：`ProcedureLaunch` → `ProcedureLoad` → `ProcedureGame`。

进入 Game 后按键：

- Space：开始 / 从暂停继续
- P：暂停
- K：结束
- R：从结束回到待命

Hierarchy 中选中 `[Dories Fsm Debugger]` 可同时看到 Procedure 与 Game 两台状态机。
