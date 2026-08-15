using System;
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
        }

        /// <summary>
        /// 初始化流程状态机并注册流程。
        /// </summary>
        /// <param name="procedures">要注册的流程。</param>
        public void Initialize(params ProcedureBase[] procedures)
        {
            if (_procedureFsm != null)
            {
                Debug.LogError("Procedure system is already initialized.");
                return;
            }

            if (procedures == null || procedures.Length <= 0)
            {
                Debug.LogError("Procedures is invalid.");
                return;
            }

            _procedureFsm = _fsmSystem.CreateFsm(this, "Procedure");
            foreach (ProcedureBase procedure in procedures)
            {
                _procedureFsm.AddState(procedure);
            }
        }

        /// <summary>
        /// 开始指定流程。
        /// </summary>
        /// <typeparam name="T">要开始的流程类型。</typeparam>
        public void StartProcedure<T>() where T : ProcedureBase
        {
            if (_procedureFsm == null)
            {
                Debug.LogError("Procedure system is not initialized.");
                return;
            }

            _procedureFsm.Start<T>();
        }

        /// <summary>
        /// 开始指定流程。
        /// </summary>
        /// <param name="procedure">要开始的流程。</param>
        public void StartProcedure(ProcedureBase procedure)
        {
            if (_procedureFsm == null)
            {
                Debug.LogError("Procedure system is not initialized.");
                return;
            }

            _procedureFsm.Start(procedure);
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
