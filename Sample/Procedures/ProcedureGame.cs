using Dories.Fsm.Runtime;
using Dories.Fsm.Runtime.Procedure;
using UnityEngine;

namespace Dories.Fsm.Sample
{
    /// <summary>
    /// 游戏流程：在流程内再挂一台游戏状态机（Idle / Playing / Pause / GameOver）。
    /// </summary>
    public sealed class ProcedureGame : ProcedureBase
    {
        private FsmSystem _gameFsmSystem;
        private FsmEntity<GameplayOwner> _gameFsm;

        /// <summary>
        /// 当前游戏状态名称，供界面显示。
        /// </summary>
        public string CurrentGameStateName => _gameFsm != null ? _gameFsm.CurrentStateName : string.Empty;

        protected override void OnEnter(FsmEntity<ProcedureSystem> fsm)
        {
            Debug.Log("ProcedureGame：进入游戏流程，创建游戏状态机。");
            CreateGameFsm();
        }

        protected override void OnLeave(FsmEntity<ProcedureSystem> fsm)
        {
            DisposeGameFsm();
        }

        protected override void OnDestroy(FsmEntity<ProcedureSystem> fsm)
        {
            DisposeGameFsm();
        }

        /// <summary>
        /// 由引导脚本在 Update 中调用，把输入转成游戏状态切换。
        /// </summary>
        public void HandleInput()
        {
            if (_gameFsm == null || !_gameFsm.IsRunning)
            {
                return;
            }

            switch (_gameFsm.CurrentState)
            {
                case GameIdleState idle when Input.GetKeyDown(KeyCode.Space):
                    idle.StartGame(_gameFsm);
                    break;
                case GamePlayingState playing when Input.GetKeyDown(KeyCode.P):
                    playing.Pause(_gameFsm);
                    break;
                case GamePlayingState playing when Input.GetKeyDown(KeyCode.K):
                    playing.GameOver(_gameFsm);
                    break;
                case GamePauseState pause when Input.GetKeyDown(KeyCode.Space):
                    pause.Resume(_gameFsm);
                    break;
                case GameOverState over when Input.GetKeyDown(KeyCode.R):
                    over.Restart(_gameFsm);
                    break;
            }
        }

        private void CreateGameFsm()
        {
            _gameFsmSystem = new FsmSystem();
            _gameFsm = _gameFsmSystem.CreateFsm(new GameplayOwner(), "Game");
            _gameFsm.AddState(new GameIdleState());
            _gameFsm.AddState(new GamePlayingState());
            _gameFsm.AddState(new GamePauseState());
            _gameFsm.AddState(new GameOverState());
            _gameFsm.Start<GameIdleState>();
        }

        private void DisposeGameFsm()
        {
            if (_gameFsmSystem == null)
            {
                return;
            }

            _gameFsmSystem.Dispose();
            _gameFsmSystem = null;
            _gameFsm = null;
        }
    }
}
