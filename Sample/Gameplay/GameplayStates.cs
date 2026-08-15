using Dories.Fsm.Runtime;
using UnityEngine;

namespace Dories.Fsm.Sample
{
    /// <summary>
    /// 游戏状态机拥有者。
    /// </summary>
    public sealed class GameplayOwner
    {
        public override string ToString()
        {
            return "Gameplay";
        }
    }

    /// <summary>
    /// 待命：按 Space 开始游戏。
    /// </summary>
    public sealed class GameIdleState : FsmState<GameplayOwner>
    {
        protected override void OnEnter(FsmEntity<GameplayOwner> fsm)
        {
            Debug.Log("GameIdle：待命，按 Space 开始。");
        }

        public void StartGame(FsmEntity<GameplayOwner> fsm)
        {
            ChangeState<GamePlayingState>(fsm);
        }
    }

    /// <summary>
    /// 进行中：P 暂停，K 结束。
    /// </summary>
    public sealed class GamePlayingState : FsmState<GameplayOwner>
    {
        protected override void OnEnter(FsmEntity<GameplayOwner> fsm)
        {
            Debug.Log("GamePlaying：游戏中。P 暂停，K 结束。");
        }

        public void Pause(FsmEntity<GameplayOwner> fsm)
        {
            ChangeState<GamePauseState>(fsm);
        }

        public void GameOver(FsmEntity<GameplayOwner> fsm)
        {
            ChangeState<GameOverState>(fsm);
        }
    }

    /// <summary>
    /// 暂停：Space 继续。
    /// </summary>
    public sealed class GamePauseState : FsmState<GameplayOwner>
    {
        protected override void OnEnter(FsmEntity<GameplayOwner> fsm)
        {
            Debug.Log("GamePause：已暂停，按 Space 继续。");
        }

        public void Resume(FsmEntity<GameplayOwner> fsm)
        {
            ChangeState<GamePlayingState>(fsm);
        }
    }

    /// <summary>
    /// 结束：R 回到待命。
    /// </summary>
    public sealed class GameOverState : FsmState<GameplayOwner>
    {
        protected override void OnEnter(FsmEntity<GameplayOwner> fsm)
        {
            Debug.Log("GameOver：游戏结束，按 R 重来。");
        }

        public void Restart(FsmEntity<GameplayOwner> fsm)
        {
            ChangeState<GameIdleState>(fsm);
        }
    }
}
