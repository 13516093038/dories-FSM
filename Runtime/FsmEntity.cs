using System;
using Dories.Logging;
using System.Collections.Generic;
using UnityEngine;

namespace Dories.Fsm.Runtime
{
    public class FsmEntity<T> : FsmBase where T : class
    {
        private readonly string _name;
        private T _owner;
        private readonly Dictionary<Type, FsmState<T>> _states;
        private FsmState<T> _currentState;
        private bool _isDisposed;
        private float _stateEnterRealtime;

        /// <summary>
        /// 状态机名称
        /// </summary>
        public override string Name => _name;

        /// <summary>
        /// 拥有者名称
        /// </summary>
        public override string OwnerName
        {
            get
            {
                if (_owner is UnityEngine.Object unityObject)
                {
                    return unityObject != null ? unityObject.name : string.Empty;
                }

                return _owner != null ? _owner.ToString() : string.Empty;
            }
        }

        /// <summary>
        /// 拥有者类型名称
        /// </summary>
        public override string OwnerTypeName => _owner != null ? _owner.GetType().FullName : string.Empty;

        /// <summary>
        /// 状态机拥有者
        /// </summary>
        public T Owner => _owner;

        /// <summary>
        /// 状态机是否在运行
        /// </summary>
        public override bool IsRunning => _currentState != null;

        public override bool IsDisposed => _isDisposed;

        /// <summary>
        /// 当前状态
        /// </summary>
        public FsmState<T> CurrentState => _currentState;

        /// <summary>
        /// 当前状态类型名称
        /// </summary>
        public override string CurrentStateName => _currentState != null ? _currentState.GetType().Name : string.Empty;

        /// <summary>
        /// 当前状态已持续的时间（秒）
        /// </summary>
        public override float CurrentStateTime
        {
            get
            {
                if (_currentState == null)
                {
                    return 0f;
                }

                return Time.realtimeSinceStartup - _stateEnterRealtime;
            }
        }

        internal FsmEntity(T owner, string name = null)
        {
            _owner = owner;
            _name = string.IsNullOrEmpty(name)
                ? (owner != null ? owner.GetType().Name : typeof(T).Name)
                : name;
            _states = new Dictionary<Type, FsmState<T>>();
        }

        /// <summary>
        /// 获取全部已注册状态的类型名称。
        /// </summary>
        public override void GetAllStateNames(List<string> results)
        {
            if (results == null)
            {
                return;
            }

            results.Clear();
            foreach (KeyValuePair<Type, FsmState<T>> state in _states)
            {
                results.Add(state.Key.Name);
            }
        }

        /// <summary>
        /// 关闭并清理有限状态机。仅允许 FsmSystem 调用。
        /// </summary>
        internal override void Shutdown()
        {
            if (_isDisposed)
            {
                return;
            }

            if (_currentState != null)
            {
                _currentState.OnLeave(this);
            }

            foreach (KeyValuePair<Type, FsmState<T>> state in _states)
            {
                state.Value.OnDestroy(this);
            }

            _owner = null;
            _states.Clear();

            _currentState = null;
            _stateEnterRealtime = 0f;
            _isDisposed = true;
        }

        /// <summary>
        /// 开始有限状态机。
        /// </summary>
        /// <typeparam name="TState">要开始的有限状态机状态类型。</typeparam>
        public void Start<TState>() where TState : FsmState<T>
        {
            if (IsRunning)
            {
                Log.Error("Fsm", "FSM is running, can not start again.");
                return;
            }
            else if (IsDisposed)
            {
                Log.Error("Fsm", "FSM is disposed, can not start.");
                return;
            }

            FsmState<T> state = GetState<TState>();
            Start(state);
        }

        /// <summary>
        /// 开始有限状态机
        /// </summary>
        /// <param name="state"></param>
        public void Start(FsmState<T> state)
        {
            if (IsRunning)
            {
                Log.Error("Fsm", "FSM is running, can not start again.");
                return;
            }
            else if (IsDisposed)
            {
                Log.Error("Fsm", "FSM is disposed, can not start.");
                return;
            }
            if (state == null)
            {
                Log.Error("Fsm", $"FSM '{Name}' can not start state which is not exist.");
                return;
            }
            _currentState = state;
            _stateEnterRealtime = Time.realtimeSinceStartup;
            _currentState.OnEnter(this);
        }

        /// <summary>
        /// 开始有限状态机。
        /// </summary>
        /// <param name="stateType">要开始的状态类型。</param>
        public void Start(Type stateType)
        {
            if (stateType == null)
            {
                Log.Error("Fsm", "FSM state type is invalid.");
                return;
            }

            _states.TryGetValue(stateType, out var state);
            Start(state);
        }

        /// <summary>
        /// 是否存在有限状态机状态。
        /// </summary>
        /// <typeparam name="TState">要检查的有限状态机状态类型。</typeparam>
        /// <returns>是否存在有限状态机状态。</returns>
        public bool HasState<TState>() where TState : FsmState<T>
        {
            return _states.ContainsKey(typeof(TState));
        }

        /// <summary>
        /// 获取有限状态机状态。
        /// </summary>
        /// <typeparam name="TState">要获取的有限状态机状态类型。</typeparam>
        /// <returns>要获取的有限状态机状态。</returns>
        public TState GetState<TState>() where TState : FsmState<T>
        {
            FsmState<T> state = null;
            if (_states.TryGetValue(typeof(TState), out state))
            {
                return (TState)state;
            }

            return null;
        }

        /// <summary>
        /// 是否拥有状态
        /// </summary>
        /// <param name="stateType"></param>
        /// <returns></returns> <summary>
        public bool HasState(Type stateType)
        {
            if (stateType == null)
            {
                Log.Error("Fsm", "FSM state type is invalid.");
            }
            if (_states == null)
            {
                return false;
            }

            return _states.ContainsKey(stateType);
        }

        /// <summary>
        /// 添加状态
        /// </summary>
        /// <param name="state"></param>
        public void AddState(FsmState<T> state)
        {
            if (state == null)
            {
                Log.Error("Fsm", "FSM state is invalid.");
                return;
            }
            if (HasState(state.GetType()))
            {
                Log.Error("Fsm", $"FSM '{typeof(T).Name}' state '{state.GetType().Name}' is already exist.");
                return;
            }

            _states.Add(state.GetType(), state);
            state.OnInit(this);
        }

        /// <summary>
        /// 移除状态。
        /// </summary>
        /// <typeparam name="TState"></typeparam>
        /// <exception cref="InvalidOperationException"></exception>
        public void RemoveState<TState>() where TState : FsmState<T>
        {
            if(!HasState<TState>())
            {
                throw new InvalidOperationException($"FSM '{typeof(T).Name}' state '{typeof(TState).Name}' is not exist.");
            }

            if(CurrentState is TState)
            {
                throw new InvalidOperationException($"Can't remove the current state {typeof(TState).Name}.");
            }

            _states[typeof(TState)].OnDestroy(this);
            _states.Remove(typeof(TState));  
        }


        /// <summary>
        /// 切换当前有限状态机状态。
        /// </summary>
        internal void ChangeState<TState>() where TState : FsmState<T>
        {
            if (_currentState == null)
            {
                Log.Error("Fsm", "Current state is invalid.");
                return;
            }
            else if (IsDisposed)
            {
                Log.Error("Fsm", "FSM is disposed, can not change state.");
                return;
            }

            FsmState<T> state = GetState<TState>();
            ChangeState(state);
        }

        /// <summary>
        /// 切换状态
        /// </summary>
        /// <param name="state"></param>要切换的组件<summary>
         internal void ChangeState(FsmState<T> state)
        {
            if (_currentState == null)
            {
                Log.Error("Fsm", "Current state is invalid.");
                return;
            }

            if (state == _currentState)
            {
                return;
            }
            else if (state == null)
            {
                Log.Error("Fsm", "State is invalid.");
                return;
            }

            _currentState.OnLeave(this);
            _currentState = state;
            _stateEnterRealtime = Time.realtimeSinceStartup;
            _currentState.OnEnter(this);
        }
    }
}