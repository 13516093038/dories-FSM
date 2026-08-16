using Dories.Fsm.Runtime.Procedure;
using UnityEngine;

namespace Dories.Fsm.Sample
{
    /// <summary>
    /// 流程示例引导：Launch -> Load -> Game，并在 Game 内驱动游戏状态机输入。
    /// </summary>
    [AddComponentMenu("Dories/FSM/Procedure Sample")]
    public sealed class ProcedureSampleBootstrap : MonoBehaviour
    {
        private ProcedureSystem _procedureSystem;

        private void Awake()
        {
            _procedureSystem = new ProcedureSystem();
            _procedureSystem.Initialize(
                new ProcedureLaunch(),
                new ProcedureLoad(),
                new ProcedureGame());
            _procedureSystem.StartProcedure<ProcedureLaunch>();
        }

        private void Update()
        {
            if (_procedureSystem.CurrentProcedure is ProcedureGame procedureGame)
            {
                procedureGame.HandleInput();
            }
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16f, 16f, 420f, 160f), GUI.skin.box);
            GUILayout.Label("Dories FSM Procedure Sample");
            GUILayout.Label($"流程：{_procedureSystem?.CurrentProcedure?.GetType().Name}");
            if (_procedureSystem?.CurrentProcedure is ProcedureGame procedureGame)
            {
                GUILayout.Label($"游戏状态：{procedureGame.CurrentGameStateName}");
            }

            GUILayout.Label("Space 开始/继续   P 暂停   K 结束   R 重来");
            GUILayout.Label("Hierarchy 选中 [Dories Fsm Debugger] 可在 Inspector 监视");
            GUILayout.EndArea();
        }

        private void OnDestroy()
        {
            _procedureSystem?.Dispose();
            _procedureSystem = null;
        }
    }
}
