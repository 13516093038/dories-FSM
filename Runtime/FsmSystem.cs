using System;
using System.Collections.Generic;

namespace Dories.Fsm.Runtime
{
    public class FsmSystem : IDisposable
    {
        private readonly List<FsmBase> m_Fsms;
        private bool _isDisposed;

        /// <summary>
        /// 获取有限状态机数量。
        /// </summary>
        public int Count => m_Fsms.Count;

        public FsmSystem()
        {
            m_Fsms = new List<FsmBase>();
#if UNITY_EDITOR
            FsmMonitor.EnsureCreated();
            FsmMonitor.Register(this);
#endif
        }

        /// <summary>
        /// 关闭并清理有限状态机管理器。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            foreach (FsmBase fsm in m_Fsms)
            {
                fsm.Shutdown();
            }

            m_Fsms.Clear();
            _isDisposed = true;

#if UNITY_EDITOR
            FsmMonitor.Unregister(this);
#endif
        }

        /// <summary>
        /// 创建有限状态机。
        /// </summary>
        /// <typeparam name="T">有限状态机持有者类型。</typeparam>
        /// <param name="owner">有限状态机持有者。</param>
        /// <param name="name">状态机名称，为空时使用拥有者类型名。</param>
        /// <returns>要创建的有限状态机。</returns>
        public FsmEntity<T> CreateFsm<T>(T owner, string name = null) where T : class
        {
            FsmEntity<T> fsm = new FsmEntity<T>(owner, name);
            m_Fsms.Add(fsm);
            return fsm;
        }

        /// <summary>
        /// 销毁有限状态机。
        /// </summary>
        /// <param name="fsm">要销毁的有限状态机。</param>
        /// <returns>是否销毁有限状态机成功。</returns>
        public bool DestroyFsm(FsmBase fsm)
        {
            return InternalDestroyFsm(fsm);
        }

        /// <summary>
        /// 获取全部有限状态机，追加到结果列表。
        /// </summary>
        internal void GetAllFsms(List<FsmBase> results)
        {
            if (results == null)
            {
                return;
            }

            results.AddRange(m_Fsms);
        }

        private bool InternalDestroyFsm(FsmBase fsmBase)
        {
            if (fsmBase == null)
            {
                return false;
            }

            if (!m_Fsms.Remove(fsmBase))
            {
                return false;
            }

            fsmBase.Shutdown();
            return true;
        }
    }
}
