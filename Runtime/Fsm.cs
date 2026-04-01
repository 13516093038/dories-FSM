using System;
using System.Collections.Generic;
using Dories.Reference.Runtime;
using UnityEngine;

namespace Dories.Fsm.Runtime
{
    public class Fsm<T> : FsmBase, IReference where T : class
    {
        private T m_Owner;
        //状态容器
        private readonly Dictionary<Type, FsmState<T>> m_States;
        //状态数据_引用池
        private Dictionary<string, IReference> m_Datas;
        private FsmState<T> m_CurrentState;
        private bool m_IsDestroyed;

        /// <summary>
        /// 状态机拥有者
        /// </summary>
        public T Owner => m_Owner;

        /// <summary>
        /// 状态机是否在运行
        /// </summary>
        public bool IsRunning => m_CurrentState != null;

        /// <summary>
        /// 状态机是否被销毁
        /// </summary>
        public override bool IsDestroyed => m_IsDestroyed;

        /// <summary>
        /// 当前状态
        /// </summary>
        public FsmState<T> CurrentState => m_CurrentState;

        public Fsm()
        {
            m_Owner = null;
            m_States = new Dictionary<Type, FsmState<T>>();
            m_Datas = null;
            m_CurrentState = null;
            m_IsDestroyed = true;
        }

        /// <summary>
        /// 创建有限状态机
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="states"></param>
        /// <returns></returns>
        public static Fsm<T> Create(T owner, List<FsmState<T>> states)
        {
            if (owner == null)
            {
                Debug.LogError("FSM owner is invalid.");
            }

            if (states == null || states.Count < 1)
            {
                Debug.LogError("FSM states is invalid.");
            }

            Fsm<T> fsm = ReferencePool.Acquire<Fsm<T>>();
            fsm.m_Owner = owner;
            fsm.m_IsDestroyed = false;
            foreach (FsmState<T> state in states)
            {
                if (state == null)
                {
                    Debug.LogError("FSM states is invalid.");
                }

                Type stateType = state.GetType();
                if (fsm.m_States.ContainsKey(stateType))
                {
                    Debug.LogError($"FSM '{typeof(T).Name}' state '{stateType.Name}' is already exist.");
                }

                fsm.m_States.Add(stateType, state);
                state.OnInit(fsm);
            }

            return fsm;
        }


        public static Fsm<T> Create(T owner)
        {
            if (owner == null)
            {
                Debug.LogError("FSM owner is invalid.");
            }

            Fsm<T> fsm = ReferencePool.Acquire<Fsm<T>>();
            fsm.m_Owner = owner;
            fsm.m_IsDestroyed = false;

            return fsm;
        }

        /// <summary>
        /// 销毁有限状态机。
        /// </summary>
        public void Clear()
        {
            if (m_CurrentState != null)
            {
                m_CurrentState.OnLeave(this);
            }

            foreach (KeyValuePair<Type, FsmState<T>> state in m_States)
            {
                state.Value.OnDestroy(this);
            }

            m_Owner = null;
            m_States.Clear();

            if (m_Datas != null)
            {
                foreach (var data in m_Datas)
                {
                    if (data.Value == null)
                    {
                        continue;
                    }

                    ReferencePool.Release(data.Value);
                }

                m_Datas.Clear();
            }
            m_CurrentState = null;
            m_IsDestroyed = true;
        }

        /// <summary>
        /// 开始有限状态机。
        /// </summary>
        /// <typeparam name="TState">要开始的有限状态机状态类型。</typeparam>
        public void Start<TState>() where TState : FsmState<T>
        {
            if (IsRunning)
            {
                Debug.LogError("FSM is running, can not start again.");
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
                Debug.LogError("FSM is running, can not start again.");
            }
            if (state == null)
            {
                Debug.LogError($"FSM '{GetType().FullName}' can not start state '{state.GetType().FullName}' which is not exist.");
                return;
            }
            m_CurrentState = state;
            m_CurrentState.OnEnter(this);
        }

        /// <summary>
        /// 是否存在有限状态机状态。
        /// </summary>
        /// <typeparam name="TState">要检查的有限状态机状态类型。</typeparam>
        /// <returns>是否存在有限状态机状态。</returns>
        public bool HasState<TState>() where TState : FsmState<T>
        {
            return m_States.ContainsKey(typeof(TState));
        }

        /// <summary>
        /// 获取有限状态机状态。
        /// </summary>
        /// <typeparam name="TState">要获取的有限状态机状态类型。</typeparam>
        /// <returns>要获取的有限状态机状态。</returns>
        public TState GetState<TState>() where TState : FsmState<T>
        {
            FsmState<T> state = null;
            if (m_States.TryGetValue(typeof(TState), out state))
            {
                return (TState)state;
            }

            return null;
        }

        /// <summary>
        /// 是否存在有限状态机数据。
        /// </summary>
        /// <param name="name">有限状态机数据名称。</param>
        /// <returns>有限状态机数据是否存在。</returns>
        public bool HasData(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                Debug.LogError("Data name is invalid.");
            }

            if (m_Datas == null)
            {
                return false;
            }

            return m_Datas.ContainsKey(name);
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
                Debug.LogError("FSM state type is invalid.");
            }
            if (m_States == null)
            {
                return false;
            }

            return m_States.ContainsKey(stateType);
        }

        /// <summary>
        /// 添加状态
        /// </summary>
        /// <param name="state"></param>
        public void AddState(FsmState<T> state)
        {
            if (state == null)
            {
                Debug.LogError("FSM state is invalid.");
            }
            if (HasState(state.GetType()))
            {
                Debug.LogError($"FSM '{typeof(T).Name}' state '{state.GetType().Name}' is already exist.");
            }

            m_States.Add(state.GetType(), state);
            state.OnInit(this);
        }

        /// <summary>
        /// 获取有限状态机数据。
        /// </summary>
        /// <typeparam name="TData">要获取的有限状态机数据的类型。</typeparam>
        /// <param name="name">有限状态机数据名称。</param>
        /// <returns>要获取的有限状态机数据。</returns>
        public TData GetData<TData>(string name) where TData : IReference
        {
            return (TData)GetData(name);
        }

        /// <summary>
        /// 获取有限状态机数据。
        /// </summary>
        /// <param name="name">有限状态机数据名称。</param>
        /// <returns>要获取的有限状态机数据。</returns>
        public IReference GetData(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                Debug.LogError("Data name is invalid.");
                return null;
            }

            if (m_Datas == null)
            {
                return null;
            }

            IReference data = null;
            if (m_Datas.TryGetValue(name, out data))
            {
                return data;
            }

            return null;
        }

        /// <summary>
        /// 设置有限状态机数据。
        /// </summary>
        /// <typeparam name="TData">要设置的有限状态机数据的类型。</typeparam>
        /// <param name="name">有限状态机数据名称。</param>
        /// <param name="data">要设置的有限状态机数据。</param>
        public void SetData<TData>(string name, TData data) where TData : IReference
        {
            SetData(name, (IReference)data);
        }

        /// <summary>
        /// 设置有限状态机数据。
        /// </summary>
        /// <param name="name">有限状态机数据名称。</param>
        /// <param name="data">要设置的有限状态机数据。</param>
        public void SetData(string name, IReference data)
        {
            if (string.IsNullOrEmpty(name))
            {
                Debug.LogError("Data name is invalid." + name);
                return;
            }

            if (m_Datas == null)
            {
                m_Datas = new Dictionary<string, IReference>(StringComparer.Ordinal);
            }

            IReference oldData = GetData(name);
            if (oldData != null)
            {
                ReferencePool.Release(oldData);
            }

            m_Datas[name] = data;
        }

        /// <summary>
        /// 移除数据
        /// </summary>
        /// <param name="name">数据名称</param>
        /// <returns></returns>
        public bool RemoveData(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                Debug.LogError("Data name is invalid.");
                return false;
            }

            if (m_Datas == null)
            {
                return false;
            }

            IReference oldData = GetData(name);
            if (oldData != null)
            {
                ReferencePool.Release(oldData);
            }

            return m_Datas.Remove(name);
        }

        /// <summary>
        /// 关闭状态机
        /// </summary>
        internal override void Shutdown()
        {
            ReferencePool.Release(this);
        }

        /// <summary>
        /// 切换当前有限状态机状态。
        /// </summary>
        internal void ChangeState<TState>() where TState : FsmState<T>
        {
            if (m_CurrentState == null)
            {
                Debug.LogError("Current state is invalid.");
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
            if (m_CurrentState == null)
            {
                Debug.LogError("Current state is invalid.");
                return;
            }

            if (state == m_CurrentState)
            {
                return;
            }
            else if (state == null)
            {
                Debug.LogError("State is invalid.");
                return;
            }

            m_CurrentState.OnLeave(this);
            m_CurrentState = state;
            m_CurrentState.OnEnter(this);
        }
    }
}