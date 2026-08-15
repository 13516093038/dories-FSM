using Dories.Fsm.Runtime;
using Dories.Fsm.Runtime.Procedure;
using UnityEngine;

namespace Dories.Fsm.Sample
{
    /// <summary>
    /// 加载流程：模拟资源加载完成后进入游戏流程。
    /// </summary>
    public sealed class ProcedureLoad : ProcedureBase
    {
        protected override void OnEnter(FsmEntity<ProcedureSystem> fsm)
        {
            Debug.Log("ProcedureLoad：资源加载完成，进入游戏流程。");
            ChangeState<ProcedureGame>(fsm);
        }
    }
}
