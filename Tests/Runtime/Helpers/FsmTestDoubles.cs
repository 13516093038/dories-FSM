using System.Collections.Generic;
using Dories.Fsm.Runtime;

namespace Dories.Fsm.Tests
{
    /// <summary>
    /// 测试用状态机拥有者。
    /// </summary>
    public sealed class FsmTestOwner
    {
        public string Label = "TestOwner";

        public override string ToString()
        {
            return Label;
        }
    }

    public abstract class RecordingState : FsmState<FsmTestOwner>
    {
        public static readonly List<string> Sequence = new List<string>();

        public static void Reset()
        {
            Sequence.Clear();
        }

        public FsmTestOwner ExposedOwner => _owner;

        protected abstract string StateId { get; }

        protected internal override void OnInit(FsmEntity<FsmTestOwner> fsm)
        {
            base.OnInit(fsm);
            Sequence.Add($"{StateId}.OnInit");
        }

        protected internal override void OnEnter(FsmEntity<FsmTestOwner> fsm)
        {
            Sequence.Add($"{StateId}.OnEnter");
        }

        protected internal override void OnLeave(FsmEntity<FsmTestOwner> fsm)
        {
            Sequence.Add($"{StateId}.OnLeave");
        }

        protected internal override void OnDestroy(FsmEntity<FsmTestOwner> fsm)
        {
            Sequence.Add($"{StateId}.OnDestroy");
        }

        public void GoTo<TState>(FsmEntity<FsmTestOwner> fsm) where TState : FsmState<FsmTestOwner>
        {
            ChangeState<TState>(fsm);
        }
    }

    public sealed class IdleState : RecordingState
    {
        protected override string StateId => "Idle";
    }

    public sealed class WalkState : RecordingState
    {
        protected override string StateId => "Walk";
    }

    public sealed class AttackState : RecordingState
    {
        protected override string StateId => "Attack";
    }
}
