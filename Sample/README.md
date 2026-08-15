# Dories FSM Procedure Sample

空场景挂上 `ProcedureSampleBootstrap`，进入 Play Mode。

流程：`ProcedureLaunch` -> `ProcedureLoad` -> `ProcedureGame`。

进入 `ProcedureGame` 后会再创建一台名为 `Game` 的状态机：

- Idle：Space 开始
- Playing：P 暂停，K 结束
- Pause：Space 继续
- GameOver：R 回到 Idle

Hierarchy 中选中 `[Dories Fsm Debugger]`，可在 Inspector 同时看到 Procedure 与 Game 两台状态机。
