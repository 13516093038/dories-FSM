using Dories.Fsm.Runtime;
using Dories.Fsm.Runtime.Procedure;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Dories.Fsm.Tests
{
    public class ProcedureSystemTests
    {
        private ProcedureSystem _procedureSystem;

        [SetUp]
        public void SetUp()
        {
            RecordingProcedure.Reset();
            _procedureSystem = new ProcedureSystem();
        }

        [TearDown]
        public void TearDown()
        {
            _procedureSystem?.Dispose();
            _procedureSystem = null;
        }

        [Test]
        public void Constructor_CreatesProcedureFsm()
        {
            Assert.IsTrue(_procedureSystem.IsInitialized);
            Assert.IsNull(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void RegisterProcedure_AndStart_EntersGivenProcedure()
        {
            LaunchProcedure launch = new LaunchProcedure();
            _procedureSystem.RegisterProcedure(launch);
            _procedureSystem.RegisterProcedure(new LoadProcedure());
            _procedureSystem.RegisterProcedure(new GameProcedure());

            Assert.IsNull(_procedureSystem.CurrentProcedure);

            _procedureSystem.StartProcedure<LaunchProcedure>();

            Assert.AreSame(launch, _procedureSystem.CurrentProcedure);
            CollectionAssert.AreEqual(new[]
            {
                "Launch.OnInit",
                "Load.OnInit",
                "Game.OnInit",
                "Launch.OnEnter"
            }, RecordingProcedure.Sequence);
        }

        [Test]
        public void StartProcedure_ByType_EntersGivenProcedure()
        {
            LaunchProcedure launch = new LaunchProcedure();
            _procedureSystem.RegisterProcedure(launch);
            _procedureSystem.StartProcedure(typeof(LaunchProcedure));
            Assert.AreSame(launch, _procedureSystem.CurrentProcedure);
        }

        [Test]
        public void RegisterProcedure_Generic_CreatesAndStarts()
        {
            _procedureSystem.RegisterProcedure<LaunchProcedure>();
            _procedureSystem.StartProcedure<LaunchProcedure>();

            Assert.IsInstanceOf<LaunchProcedure>(_procedureSystem.CurrentProcedure);
            CollectionAssert.AreEqual(new[]
            {
                "Launch.OnInit",
                "Launch.OnEnter"
            }, RecordingProcedure.Sequence);
        }

        [Test]
        public void ChangeProcedure_LaunchToLoadToGame()
        {
            LaunchProcedure launch = new LaunchProcedure();
            LoadProcedure load = new LoadProcedure();
            GameProcedure game = new GameProcedure();
            _procedureSystem.RegisterProcedure(launch);
            _procedureSystem.RegisterProcedure(load);
            _procedureSystem.RegisterProcedure(game);
            _procedureSystem.StartProcedure<LaunchProcedure>();

            launch.GoTo<LoadProcedure>();
            Assert.AreSame(load, _procedureSystem.CurrentProcedure);

            load.GoTo<GameProcedure>();
            Assert.AreSame(game, _procedureSystem.CurrentProcedure);

            CollectionAssert.AreEqual(new[]
            {
                "Launch.OnInit",
                "Load.OnInit",
                "Game.OnInit",
                "Launch.OnEnter",
                "Launch.OnLeave",
                "Load.OnEnter",
                "Load.OnLeave",
                "Game.OnEnter"
            }, RecordingProcedure.Sequence);
        }

        [Test]
        public void RegisterProcedure_Null_LogsError()
        {
            LogAssert.Expect(LogType.Error, "[Procedure] Procedure is null.");
            _procedureSystem.RegisterProcedure(null);
            Assert.IsNull(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void RegisterProcedure_Duplicate_LogsErrorAndKeepsOriginal()
        {
            LaunchProcedure first = new LaunchProcedure();
            _procedureSystem.RegisterProcedure(first);

            LogAssert.Expect(LogType.Error, "[Procedure] Procedure is already registered.");
            _procedureSystem.RegisterProcedure(new LaunchProcedure());

            _procedureSystem.StartProcedure<LaunchProcedure>();
            Assert.AreSame(first, _procedureSystem.CurrentProcedure);
        }

        [Test]
        public void StartProcedure_Unregistered_LogsError()
        {
            LogAssert.Expect(LogType.Error, "[Fsm] FSM 'Game Procedure' can not start state which is not exist.");
            _procedureSystem.StartProcedure<LaunchProcedure>();
            Assert.IsNull(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void StartProcedure_WhenAlreadyRunning_LogsError()
        {
            _procedureSystem.RegisterProcedure<LaunchProcedure>();
            _procedureSystem.RegisterProcedure<LoadProcedure>();
            _procedureSystem.StartProcedure<LaunchProcedure>();

            LogAssert.Expect(LogType.Error, "[Fsm] FSM is running, can not start again.");
            _procedureSystem.StartProcedure<LoadProcedure>();

            Assert.IsInstanceOf<LaunchProcedure>(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void StartProcedure_AfterDispose_LogsError()
        {
            _procedureSystem.Dispose();

            LogAssert.Expect(LogType.Error, "[Procedure] Procedure system is not initialized.");
            _procedureSystem.StartProcedure<LaunchProcedure>();
            Assert.IsFalse(_procedureSystem.IsInitialized);
            Assert.IsNull(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void Dispose_DestroysProcedureFsm_AndIsIdempotent()
        {
            _procedureSystem.RegisterProcedure(new LaunchProcedure());
            _procedureSystem.RegisterProcedure(new LoadProcedure());
            _procedureSystem.StartProcedure<LaunchProcedure>();

            _procedureSystem.Dispose();
            _procedureSystem.Dispose();

            Assert.IsFalse(_procedureSystem.IsInitialized);
            Assert.IsNull(_procedureSystem.CurrentProcedure);
            CollectionAssert.Contains(RecordingProcedure.Sequence, "Launch.OnLeave");
            CollectionAssert.Contains(RecordingProcedure.Sequence, "Launch.OnDestroy");
            CollectionAssert.Contains(RecordingProcedure.Sequence, "Load.OnDestroy");
        }

        [Test]
        public void Procedure_CanHostNestedGameFsm()
        {
            NestedGameProcedure procedure = new NestedGameProcedure();
            _procedureSystem.RegisterProcedure(procedure);
            _procedureSystem.StartProcedure<NestedGameProcedure>();

            Assert.IsNotNull(procedure.GameFsm);
            Assert.IsTrue(procedure.GameFsm.IsRunning);
            Assert.AreEqual("Game", procedure.GameFsm.Name);
            Assert.IsInstanceOf<IdleState>(procedure.GameFsm.CurrentState);

            procedure.GameFsm.GetState<IdleState>().GoTo<WalkState>(procedure.GameFsm);
            Assert.IsInstanceOf<WalkState>(procedure.GameFsm.CurrentState);

            FsmEntity<FsmTestOwner> gameFsm = procedure.GameFsm;
            _procedureSystem.Dispose();

            Assert.IsTrue(gameFsm.IsDisposed);
            Assert.IsFalse(gameFsm.IsRunning);
        }
    }
}
