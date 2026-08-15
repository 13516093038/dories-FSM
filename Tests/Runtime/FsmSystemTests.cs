using System.Collections.Generic;
using Dories.Fsm.Runtime;
using NUnit.Framework;

namespace Dories.Fsm.Tests
{
    public class FsmSystemTests
    {
        private FsmSystem _fsmSystem;
        private FsmTestOwner _owner;

        [SetUp]
        public void SetUp()
        {
            RecordingState.Reset();
            _owner = new FsmTestOwner();
            _fsmSystem = new FsmSystem();
        }

        [TearDown]
        public void TearDown()
        {
            _fsmSystem?.Dispose();
            _fsmSystem = null;
        }

        [Test]
        public void CreateFsm_IncreasesCount_AndSetsDefaultName()
        {
            FsmEntity<FsmTestOwner> fsm = _fsmSystem.CreateFsm(_owner);

            Assert.AreEqual(1, _fsmSystem.Count);
            Assert.AreEqual(nameof(FsmTestOwner), fsm.Name);
            Assert.AreEqual("TestOwner", fsm.OwnerName);
            Assert.AreEqual(typeof(FsmTestOwner).FullName, fsm.OwnerTypeName);
            Assert.IsFalse(fsm.IsRunning);
            Assert.IsFalse(fsm.IsDisposed);
            Assert.AreSame(_owner, fsm.Owner);
        }

        [Test]
        public void CreateFsm_WithCustomName_UsesGivenName()
        {
            FsmEntity<FsmTestOwner> fsm = _fsmSystem.CreateFsm(_owner, "Player");

            Assert.AreEqual("Player", fsm.Name);
        }

        [Test]
        public void CreateFsm_MultipleOwners_AllTracked()
        {
            _fsmSystem.CreateFsm(new FsmTestOwner(), "A");
            _fsmSystem.CreateFsm(new FsmTestOwner(), "B");

            Assert.AreEqual(2, _fsmSystem.Count);
        }

        [Test]
        public void GetAllFsms_AppendsCreatedEntities()
        {
            FsmEntity<FsmTestOwner> fsmA = _fsmSystem.CreateFsm(_owner, "A");
            FsmEntity<FsmTestOwner> fsmB = _fsmSystem.CreateFsm(new FsmTestOwner(), "B");
            var results = new List<FsmBase>();

            _fsmSystem.GetAllFsms(results);
            _fsmSystem.GetAllFsms(results);

            Assert.AreEqual(4, results.Count);
            Assert.AreSame(fsmA, results[0]);
            Assert.AreSame(fsmB, results[1]);
            Assert.AreSame(fsmA, results[2]);
            Assert.AreSame(fsmB, results[3]);
        }

        [Test]
        public void GetAllFsms_NullList_DoesNotThrow()
        {
            _fsmSystem.CreateFsm(_owner);
            Assert.DoesNotThrow(() => _fsmSystem.GetAllFsms(null));
        }

        [Test]
        public void DestroyFsm_RemovesAndShutdown()
        {
            FsmEntity<FsmTestOwner> fsm = _fsmSystem.CreateFsm(_owner, "Player");
            fsm.AddState(new IdleState());
            fsm.Start<IdleState>();

            bool destroyed = _fsmSystem.DestroyFsm(fsm);

            Assert.IsTrue(destroyed);
            Assert.AreEqual(0, _fsmSystem.Count);
            Assert.IsTrue(fsm.IsDisposed);
            Assert.IsFalse(fsm.IsRunning);
            Assert.IsNull(fsm.Owner);
            CollectionAssert.AreEqual(new[]
            {
                "Idle.OnInit",
                "Idle.OnEnter",
                "Idle.OnLeave",
                "Idle.OnDestroy"
            }, RecordingState.Sequence);
        }

        [Test]
        public void DestroyFsm_Null_ReturnsFalse()
        {
            Assert.IsFalse(_fsmSystem.DestroyFsm(null));
            Assert.AreEqual(0, _fsmSystem.Count);
        }

        [Test]
        public void DestroyFsm_UnknownInstance_ReturnsFalse()
        {
            FsmEntity<FsmTestOwner> tracked = _fsmSystem.CreateFsm(_owner, "Tracked");
            FsmSystem otherSystem = new FsmSystem();
            FsmEntity<FsmTestOwner> foreign = otherSystem.CreateFsm(new FsmTestOwner(), "Foreign");

            bool destroyed = _fsmSystem.DestroyFsm(foreign);

            Assert.IsFalse(destroyed);
            Assert.AreEqual(1, _fsmSystem.Count);
            Assert.IsFalse(tracked.IsDisposed);
            Assert.IsFalse(foreign.IsDisposed);
            otherSystem.Dispose();
        }

        [Test]
        public void DestroyFsm_Twice_SecondReturnsFalse()
        {
            FsmEntity<FsmTestOwner> fsm = _fsmSystem.CreateFsm(_owner);

            Assert.IsTrue(_fsmSystem.DestroyFsm(fsm));
            Assert.IsFalse(_fsmSystem.DestroyFsm(fsm));
            Assert.AreEqual(0, _fsmSystem.Count);
        }

        [Test]
        public void Dispose_ShutdownAllFsms_AndIsIdempotent()
        {
            FsmEntity<FsmTestOwner> fsmA = _fsmSystem.CreateFsm(_owner, "A");
            FsmEntity<FsmTestOwner> fsmB = _fsmSystem.CreateFsm(new FsmTestOwner(), "B");
            fsmA.AddState(new IdleState());
            fsmA.Start<IdleState>();
            fsmB.AddState(new WalkState());
            fsmB.Start<WalkState>();

            _fsmSystem.Dispose();
            _fsmSystem.Dispose();

            Assert.AreEqual(0, _fsmSystem.Count);
            Assert.IsTrue(fsmA.IsDisposed);
            Assert.IsTrue(fsmB.IsDisposed);
            CollectionAssert.Contains(RecordingState.Sequence, "Idle.OnDestroy");
            CollectionAssert.Contains(RecordingState.Sequence, "Walk.OnDestroy");
        }
    }
}
