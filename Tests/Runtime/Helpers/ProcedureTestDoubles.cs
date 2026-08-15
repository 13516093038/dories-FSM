using System.Collections.Generic;
using Dories.Fsm.Runtime;
using Dories.Fsm.Runtime.Procedure;

namespace Dories.Fsm.Tests
{
    public abstract class RecordingProcedure : ProcedureBase
    {
        public static readonly List<string> Sequence = new List<string>();

        public FsmEntity<ProcedureSystem> Fsm { get; private set; }

        public static void Reset()
        {
            Sequence.Clear();
        }

        protected abstract string ProcedureId { get; }

        protected internal override void OnInit(FsmEntity<ProcedureSystem> fsm)
        {
            base.OnInit(fsm);
            Fsm = fsm;
            Sequence.Add($"{ProcedureId}.OnInit");
        }

        protected internal override void OnEnter(FsmEntity<ProcedureSystem> fsm)
        {
            Sequence.Add($"{ProcedureId}.OnEnter");
        }

        protected internal override void OnLeave(FsmEntity<ProcedureSystem> fsm)
        {
            Sequence.Add($"{ProcedureId}.OnLeave");
        }

        protected internal override void OnDestroy(FsmEntity<ProcedureSystem> fsm)
        {
            Sequence.Add($"{ProcedureId}.OnDestroy");
        }

        public void GoTo<TProcedure>() where TProcedure : ProcedureBase
        {
            ChangeState<TProcedure>(Fsm);
        }
    }

    public sealed class LaunchProcedure : RecordingProcedure
    {
        protected override string ProcedureId => "Launch";
    }

    public sealed class LoadProcedure : RecordingProcedure
    {
        protected override string ProcedureId => "Load";
    }

    public sealed class GameProcedure : RecordingProcedure
    {
        protected override string ProcedureId => "Game";
    }

    /// <summary>
    /// 模拟 ProcedureGame：流程内再挂一台游戏状态机。
    /// </summary>
    public sealed class NestedGameProcedure : ProcedureBase
    {
        public FsmSystem GameFsmSystem { get; private set; }
        public FsmEntity<FsmTestOwner> GameFsm { get; private set; }

        protected internal override void OnEnter(FsmEntity<ProcedureSystem> fsm)
        {
            GameFsmSystem = new FsmSystem();
            GameFsm = GameFsmSystem.CreateFsm(new FsmTestOwner(), "Game");
            GameFsm.AddState(new IdleState());
            GameFsm.AddState(new WalkState());
            GameFsm.Start<IdleState>();
        }

        protected internal override void OnLeave(FsmEntity<ProcedureSystem> fsm)
        {
            DisposeGameFsm();
        }

        protected internal override void OnDestroy(FsmEntity<ProcedureSystem> fsm)
        {
            DisposeGameFsm();
        }

        private void DisposeGameFsm()
        {
            if (GameFsmSystem == null)
            {
                return;
            }

            GameFsmSystem.Dispose();
            GameFsmSystem = null;
        }
    }
}
