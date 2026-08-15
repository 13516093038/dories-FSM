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
        public void Initialize_RegistersProcedures_AndCanStart()
        {
            LaunchProcedure launch = new LaunchProcedure();
            _procedureSystem.Initialize(launch, new LoadProcedure(), new GameProcedure());

            Assert.IsTrue(_procedureSystem.IsInitialized);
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
        public void StartProcedure_ByInstance_EntersGivenProcedure()
        {
            LoadProcedure load = new LoadProcedure();
            _procedureSystem.Initialize(new LaunchProcedure(), load, new GameProcedure());
            _procedureSystem.StartProcedure(load);

            Assert.AreSame(load, _procedureSystem.CurrentProcedure);
        }

        [Test]
        public void ChangeProcedure_LaunchToLoadToGame()
        {
            LaunchProcedure launch = new LaunchProcedure();
            LoadProcedure load = new LoadProcedure();
            GameProcedure game = new GameProcedure();
            _procedureSystem.Initialize(launch, load, game);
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
        public void Initialize_Twice_LogsError()
        {
            _procedureSystem.Initialize(new LaunchProcedure());

            LogAssert.Expect(LogType.Error, "Procedure system is already initialized.");
            _procedureSystem.Initialize(new LoadProcedure());

            _procedureSystem.StartProcedure<LaunchProcedure>();
            Assert.IsInstanceOf<LaunchProcedure>(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void Initialize_Empty_LogsError()
        {
            LogAssert.Expect(LogType.Error, "Procedures is invalid.");
            _procedureSystem.Initialize();
            Assert.IsFalse(_procedureSystem.IsInitialized);
        }

        [Test]
        public void Initialize_Null_LogsError()
        {
            LogAssert.Expect(LogType.Error, "Procedures is invalid.");
            _procedureSystem.Initialize(null);
            Assert.IsFalse(_procedureSystem.IsInitialized);
        }

        [Test]
        public void StartProcedure_BeforeInitialize_LogsError()
        {
            LogAssert.Expect(LogType.Error, "Procedure system is not initialized.");
            _procedureSystem.StartProcedure<LaunchProcedure>();
            Assert.IsNull(_procedureSystem.CurrentProcedure);
        }

        [Test]
        public void StartProcedure_ByInstance_BeforeInitialize_LogsError()
        {
            LogAssert.Expect(LogType.Error, "Procedure system is not initialized.");
            _procedureSystem.StartProcedure(new LaunchProcedure());
        }

        [Test]
        public void Dispose_DestroysProcedureFsm_AndIsIdempotent()
        {
            _procedureSystem.Initialize(new LaunchProcedure(), new LoadProcedure());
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
            _procedureSystem.Initialize(procedure);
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
