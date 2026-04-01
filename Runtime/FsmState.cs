using System.Threading;
using UnityEngine;

namespace Dories.Fsm.Runtime
{
    public class FsmState<T> where T : class
    {
        protected T Owner { get; set; }
        protected CancellationTokenSource m_CloseTokenSource;
        
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnInit(Fsm<T> fsm)
        {
            Owner  = fsm.Owner;
        }
        
        /// <summary>
        /// 进入
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnEnter(Fsm<T> fsm)
        {
            m_CloseTokenSource = new CancellationTokenSource();
        }
        
        /// <summary>
        /// 离开
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnLeave(Fsm<T> fsm)
        {
            m_CloseTokenSource?.Cancel();
            m_CloseTokenSource?.Dispose();
        }
        
        /// <summary>
        /// 销毁
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnDestroy(Fsm<T> fsm)
        {
        }
        
        /// <summary>
        /// 切换状态
        /// </summary>
        /// <param name="fsm"></param>
        /// <typeparam name="TState"></typeparam>
        protected void ChangeState<TState>(Fsm<T> fsm) where TState : FsmState<T>
        {
            if (fsm == null)
            {
                Debug.LogError("FSM is invalid.");
                return;
            }
            fsm.ChangeState<TState>();
        }

        protected void ChangeState(Fsm<T> fsm, FsmState<T> state)
        {
            if (fsm == null)
            {
                Debug.LogError("FSM is invalid.");
                return;
            }

            fsm.ChangeState(state);
        }
    }
}