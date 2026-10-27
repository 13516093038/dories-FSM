using UnityEngine;
using Dories.Logging;

namespace Dories.Fsm.Runtime
{
    public class FsmState<T> where T : class
    {
        protected T _owner { get; set; }
        
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnInit(FsmEntity<T> fsm)
        {
            _owner  = fsm.Owner;
        }
        
        /// <summary>
        /// 进入
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnEnter(FsmEntity<T> fsm)
        {
        }
        
        /// <summary>
        /// 离开
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnLeave(FsmEntity<T> fsm)
        {
        }
        
        /// <summary>
        /// 销毁
        /// </summary>
        /// <param name="fsm"></param>
        protected internal virtual void OnDestroy(FsmEntity<T> fsm)
        {
        }
        
        /// <summary>
        /// 切换状态
        /// </summary>
        /// <param name="fsm"></param>
        /// <typeparam name="TState"></typeparam>
        protected void ChangeState<TState>(FsmEntity<T> fsm) where TState : FsmState<T>
        {
            if (fsm == null)
            {
                Log.Error("Fsm", "FSM is invalid.");
                return;
            }
            fsm.ChangeState<TState>();
        }

        protected void ChangeState(FsmEntity<T> fsm, FsmState<T> state)
        {
            if (fsm == null)
            {
                Log.Error("Fsm", "FSM is invalid.");
                return;
            }

            fsm.ChangeState(state);
        }
    }
}