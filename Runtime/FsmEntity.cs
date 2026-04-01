using System.Collections.Generic;
using Dories.Componentization.Runtime;

namespace Dories.Fsm.Runtime
{
    public class FsmEntity : Entity, ISingleton
    {
        //private Dictionary<Type, FsmBase> m_Fsms;
        private List<FsmBase> m_Fsms;
        
        /// <summary>
        /// 获取有限状态机数量。
        /// </summary>
        public int Count => m_Fsms.Count;

        protected override void OnAcquire(object userData = null)
        {
            base.OnAcquire(userData);
            m_Fsms = new List<FsmBase>();
        }

        /// <summary>
        /// 关闭并清理有限状态机管理器。
        /// </summary>
        public override void Dispose()
        {
            base.Dispose();
            foreach (var fsm in m_Fsms)
            {
                fsm.Shutdown();
            }
            m_Fsms.Clear();
        }
        
        /// <summary>
        /// 创建有限状态机。
        /// </summary>
        /// <typeparam name="T">有限状态机持有者类型。</typeparam>
        /// <param name="owner">有限状态机持有者。</param>
        /// <param name="states">有限状态机状态集合。</param>
        /// <returns>要创建的有限状态机。</returns>
        public Fsm<T> CreateFsm<T>(T owner, List<FsmState<T>> states) where T : class
        {
            Fsm<T> fsm = Fsm<T>.Create(owner, states);
            m_Fsms.Add(fsm);
            return fsm;
        }

        /// <summary>
        /// 创建状态机
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public Fsm<T> CreateFsm<T>(T owner) where T : class
        {
            Fsm<T> fsm = Fsm<T>.Create(owner);
            m_Fsms.Add(fsm);
            return fsm;
        }
        
        /// <summary>
        /// 销毁有限状态机。
        /// </summary>
        /// <typeparam name="T">有限状态机持有者类型。</typeparam>
        /// <returns>是否销毁有限状态机成功。</returns>
        public bool DestroyFsm(FsmBase fsm)
        {
            return InternalDestroyFsm(fsm);
        }
        
        private bool InternalDestroyFsm(FsmBase fsmBase)
        {
            if (m_Fsms.Contains(fsmBase))
            {
                fsmBase.Shutdown();
                return m_Fsms.Remove(fsmBase);
            }
            return false;
        }
    }
}