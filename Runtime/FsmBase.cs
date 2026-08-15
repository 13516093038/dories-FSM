using System.Collections.Generic;

namespace Dories.Fsm.Runtime
{
    /// <summary>
    /// 有限状态机基类。
    /// </summary>
    public abstract class FsmBase
    {
        /// <summary>
        /// 状态机名称。
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// 拥有者名称。
        /// </summary>
        public abstract string OwnerName { get; }

        /// <summary>
        /// 拥有者类型名称。
        /// </summary>
        public abstract string OwnerTypeName { get; }

        /// <summary>
        /// 状态机是否在运行。
        /// </summary>
        public abstract bool IsRunning { get; }

        /// <summary>
        /// 状态机是否已销毁。
        /// </summary>
        public abstract bool IsDisposed { get; }

        /// <summary>
        /// 当前状态类型名称。
        /// </summary>
        public abstract string CurrentStateName { get; }

        /// <summary>
        /// 当前状态已持续的时间（秒）。
        /// </summary>
        public abstract float CurrentStateTime { get; }

        /// <summary>
        /// 获取全部已注册状态的类型名称。
        /// </summary>
        public abstract void GetAllStateNames(List<string> results);

        /// <summary>
        /// 关闭并清理有限状态机。仅允许 FsmSystem 调用。
        /// </summary>
        internal abstract void Shutdown();
    }
}
