using System.Collections.Generic;
using Dories.Fsm.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Dories.Fsm.Tests
{
    public class FsmEntityTests
    {
        private FsmSystem _fsmSystem;
        private FsmTestOwner _owner;
        private FsmEntity<FsmTestOwner> _fsm;

        [SetUp]
        public void SetUp()
        {
            RecordingState.Reset();
            _owner = new FsmTestOwner();
            _fsmSystem = new FsmSystem();
            _fsm = _fsmSystem.CreateFsm(_owner, "Combat");
        }

        [TearDown]
        public void TearDown()
        {
            _fsmSystem?.Dispose();
            _fsmSystem = null;
        }

        [Test]
        public void AddState_InitsAndCanQuery()
        {
            IdleState idle = new IdleState();
            _fsm.AddState(idle);

            Assert.IsTrue(_fsm.HasState<IdleState>());
            Assert.IsTrue(_fsm.HasState(typeof(IdleState)));
            Assert.AreSame(idle, _fsm.GetState<IdleState>());
            Assert.IsNull(_fsm.GetState<WalkState>());
            Assert.IsFalse(_fsm.HasState<WalkState>());
            CollectionAssert.AreEqual(new[] { "Idle.OnInit" }, RecordingState.Sequence);
            Assert.AreSame(_owner, idle.ExposedOwner);
        }

        [Test]
        public void AddState_Null_LogsError()
        {
            LogAssert.Expect(LogType.Error, "[Fsm] FSM state is invalid.");
            _fsm.AddState(null);
            Assert.IsFalse(_fsm.HasState<IdleState>());
        }

        [Test]
        public void AddState_Duplicate_LogsErrorAndKeepsOriginal()
        {
            IdleState first = new IdleState();
            _fsm.AddState(first);

            LogAssert.Expect(LogType.Error, "[Fsm] FSM 'FsmTestOwner' state 'IdleState' is already exist.");
            _fsm.AddState(new IdleState());

            Assert.AreSame(first, _fsm.GetState<IdleState>());
            var names = new List<string>();
            _fsm.GetAllStateNames(names);
            Assert.AreEqual(1, names.Count);
        }

        [Test]
        public void Start_EntersState_AndRecordsTime()
        {
            _fsm.AddState(new IdleState());
            _fsm.Start<IdleState>();

            Assert.IsTrue(_fsm.IsRunning);
            Assert.IsInstanceOf<IdleState>(_fsm.CurrentState);
            Assert.AreEqual(nameof(IdleState), _fsm.CurrentStateName);
            Assert.GreaterOrEqual(_fsm.CurrentStateTime, 0f);
            CollectionAssert.AreEqual(new[]
            {
                "Idle.OnInit",
                "Idle.OnEnter"
            }, RecordingState.Sequence);
        }

        [Test]
        public void Start_ByInstance_EntersGivenState()
        {
            IdleState idle = new IdleState();
            _fsm.AddState(idle);
            _fsm.Start(idle);

            Assert.AreSame(idle, _fsm.CurrentState);
        }

        [Test]
        public void Start_MissingState_LogsError()
        {
            LogAssert.Expect(LogType.Error, "[Fsm] FSM 'Combat' can not start state which is not exist.");
            _fsm.Start<IdleState>();

            Assert.IsFalse(_fsm.IsRunning);
            Assert.IsNull(_fsm.CurrentState);
        }

        [Test]
        public void Start_WhenAlreadyRunning_LogsErrorAndKeepsCurrent()
        {
            _fsm.AddState(new IdleState());
            _fsm.AddState(new WalkState());
            _fsm.Start<IdleState>();

            LogAssert.Expect(LogType.Error, "[Fsm] FSM is running, can not start again.");
            _fsm.Start<WalkState>();

            Assert.IsInstanceOf<IdleState>(_fsm.CurrentState);
            CollectionAssert.AreEqual(new[]
            {
                "Idle.OnInit",
                "Walk.OnInit",
                "Idle.OnEnter"
            }, RecordingState.Sequence);
        }

        [Test]
        public void Start_WhenDisposed_LogsError()
        {
            _fsm.AddState(new IdleState());
            _fsmSystem.DestroyFsm(_fsm);

            LogAssert.Expect(LogType.Error, "[Fsm] FSM is disposed, can not start.");
            _fsm.Start<IdleState>();
            Assert.IsFalse(_fsm.IsRunning);
        }

        [Test]
        public void ChangeState_LeavesAndEnters_SameStateIsIgnored()
        {
            IdleState idle = new IdleState();
            WalkState walk = new WalkState();
            _fsm.AddState(idle);
            _fsm.AddState(walk);
            _fsm.Start<IdleState>();

            idle.GoTo<WalkState>(_fsm);
            walk.GoTo<WalkState>(_fsm);

            Assert.AreSame(walk, _fsm.CurrentState);
            CollectionAssert.AreEqual(new[]
            {
                "Idle.OnInit",
                "Walk.OnInit",
                "Idle.OnEnter",
                "Idle.OnLeave",
                "Walk.OnEnter"
            }, RecordingState.Sequence);
        }

        [Test]
        public void ChangeState_MissingTarget_LogsError()
        {
            IdleState idle = new IdleState();
            _fsm.AddState(idle);
            _fsm.Start<IdleState>();

            LogAssert.Expect(LogType.Error, "[Fsm] State is invalid.");
            idle.GoTo<AttackState>(_fsm);

            Assert.AreSame(idle, _fsm.CurrentState);
        }

        [Test]
        public void GetAllStateNames_ReturnsRegisteredTypes()
        {
            _fsm.AddState(new IdleState());
            _fsm.AddState(new WalkState());
            var names = new List<string>();

            _fsm.GetAllStateNames(names);
            names.Add("sentinel");
            _fsm.GetAllStateNames(names);

            CollectionAssert.AreEquivalent(new[] { nameof(IdleState), nameof(WalkState) }, names);
        }

        [Test]
        public void GetAllStateNames_Null_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _fsm.GetAllStateNames(null));
        }

        [Test]
        public void Shutdown_DestroysAllStates_CurrentLeavesFirst()
        {
            _fsm.AddState(new IdleState());
            _fsm.AddState(new WalkState());
            _fsm.Start<IdleState>();
            _fsm.GetState<IdleState>().GoTo<WalkState>(_fsm);

            _fsmSystem.DestroyFsm(_fsm);

            Assert.IsTrue(_fsm.IsDisposed);
            CollectionAssert.AreEqual(new[]
            {
                "Idle.OnInit",
                "Walk.OnInit",
                "Idle.OnEnter",
                "Idle.OnLeave",
                "Walk.OnEnter",
                "Walk.OnLeave",
                "Idle.OnDestroy",
                "Walk.OnDestroy"
            }, RecordingState.Sequence);
        }
    }
}
