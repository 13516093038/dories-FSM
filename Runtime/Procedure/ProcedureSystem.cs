using System;
using Dories.Logging;
using UnityEngine;

namespace Dories.Fsm.Runtime.Procedure
{
    /// <summary>
    /// 流程管理器。内部通过 FsmSystem 创建并持有流程状态机，自身作为状态机拥有者。
    /// </summary>
    public class ProcedureSystem : IDisposable
    {
        private readonly FsmSystem _fsmSystem;
        private FsmEntity<ProcedureSystem> _procedureFsm;
        private bool _isDisposed;

        /// <summary>
        /// 当前流程。
        /// </summary>
        public ProcedureBase CurrentProcedure => _procedureFsm?.CurrentState as ProcedureBase;

        /// <summary>
        /// 流程状态机是否已初始化。
        /// </summary>
        public bool IsInitialized => _procedureFsm != null && !_procedureFsm.IsDisposed;

        public ProcedureSystem()
        {
            _fsmSystem = new FsmSystem();
            _procedureFsm = _fsmSystem.CreateFsm(this, "Game Procedure");
        }

        /// <summary>
        /// 注册流程。
        /// </summary>
        /// <param name="procedure">要注册的流程。</param>
        public void RegisterProcedure(ProcedureBase procedure)
        {
            if (procedure == null)
            {
                Log.Error("Procedure", "Procedure is null.");
                return;
            }
            
            if (_procedureFsm.HasState(procedure.GetType()))
            {
                Log.Error("Procedure", "Procedure is already registered.");
                return;
            }

            _procedureFsm.AddState(procedure);
        }

        /// <summary>
        /// 注册流程。
        /// </summary>
        /// <typeparam name="T">要注册的流程类型。</typeparam>
        public void RegisterProcedure<T>() where T : ProcedureBase
        {
            RegisterProcedure(Activator.CreateInstance<T>());
        }

        /// <summary>
        /// 注销流程。
        /// </summary>
        /// <typeparam name="T">要注销的流程类型。</typeparam>
        /// <exception cref="InvalidOperationException">如果流程未注册或当前流程为要注销的流程，则抛出异常。</exception>
        public void UnRegisterProcedure<T>() where T : ProcedureBase
        {
            if(!_procedureFsm.HasState(typeof(T)))
            {
                throw new InvalidOperationException($"Procedure {typeof(T).Name} is not registered.");
            }

            if(_procedureFsm.CurrentState is T)
            {
                throw new InvalidOperationException($"Can't unregister the current procedure {typeof(T).Name}.");
            }

            _procedureFsm.RemoveState<T>();
        }

        /// <summary>
        /// 开始指定流程。
        /// </summary>
        /// <typeparam name="T">要开始的流程类型。</typeparam>
        public void StartProcedure<T>() where T : ProcedureBase
        {
            if (_procedureFsm == null)
            {
                Log.Error("Procedure", "Procedure system is not initialized.");
                return;
            }

            _procedureFsm.Start<T>();
        }

        /// <summary>
        /// 开始指定流程。
        /// </summary>
        /// <param name="procedureType">要开始的流程类型。</param>
        public void StartProcedure(Type procedureType)
        {
            if (_procedureFsm == null)
            {
                Log.Error("Procedure", "Procedure system is not initialized.");
                return;
            }

            _procedureFsm.Start(procedureType);
        }

        /// <summary>
        /// 切换流程。
        /// </summary>
        /// <typeparam name="T">要切换的流程类型。</typeparam>
        /// <exception cref="InvalidOperationException">如果流程未注册或当前流程为要切换的流程，则抛出异常。</exception>
        public void ChangeProcedure<T>() where T : ProcedureBase
        {
            if (!_procedureFsm.HasState<T>())
            {
                throw new InvalidOperationException($"Procedure {typeof(T).Name} is not registered.");
            }

            if (_procedureFsm.CurrentState is T)
            {
                throw new InvalidOperationException($"Procedure {typeof(T).Name} is already the current procedure.");
            }

            _procedureFsm.ChangeState<T>();
        }

        /// <summary>
        /// 销毁流程状态机。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _procedureFsm = null;
            _fsmSystem.Dispose();
            _isDisposed = true;
        }
    }
}
