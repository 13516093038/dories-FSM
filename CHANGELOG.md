# Changelog

## [1.1.1] - 2026-08-16

### Fixed

- 移除未使用的 `com.dories.componentization`、`com.dories.reference` 包依赖

## [1.1.0] - 2026-08-15

### Added

- Procedure 流程系统（`ProcedureSystem` / `ProcedureBase`）
- 编辑器 Play Mode 运行时监视（`FsmMonitor`）
- Runtime 单元测试与 Procedure Sample（Launch / Load / Game）

### Changed

- 状态机创建与销毁统一由 `FsmSystem` 管理
- `FsmEntity` 构造函数改为 `internal`，清理入口改为 `internal Shutdown`

## [1.0.0] - 2026-07-26

- 初始 UPM 包拆分
