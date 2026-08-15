namespace Dories.Fsm.Runtime.Procedure
{
    /// <summary>
    /// 流程基类。拥有者为 ProcedureSystem。
    /// </summary>
    public abstract class ProcedureBase : FsmState<ProcedureSystem>
    {
        protected internal override void OnInit(FsmEntity<ProcedureSystem> fsm)
        {
            base.OnInit(fsm);
        }
    }
}
