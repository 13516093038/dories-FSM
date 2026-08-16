using Dories.Fsm.Runtime;
using Dories.Fsm.Runtime.Procedure;
using UnityEngine;

namespace Dories.Fsm.Sample
{
    /// <summary>
    /// 启动流程：初始化完成后立刻进入加载流程。
    /// </summary>
    public sealed class ProcedureLaunch : ProcedureBase
    {
        protected override void OnEnter(FsmEntity<ProcedureSystem> fsm)
        {
            Debug.Log("ProcedureLaunch：启动完成，进入加载流程。");
            ChangeState<ProcedureLoad>(fsm);
        }
    }
}
