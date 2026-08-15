#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Dories.Fsm.Runtime.Procedure;
using UnityEngine;

namespace Dories.Fsm.Runtime
{
    /// <summary>
    /// 运行时 FSM / Procedure 监视快照，供 Inspector 查看。
    /// </summary>
    [Serializable]
    public class FsmDebugInfo
    {
        public string Name;
        public string Owner;
        public string OwnerType;
        public bool IsRunning;
        public string CurrentState;
        public float CurrentStateTime;
        public List<string> States = new List<string>();
    }

    /// <summary>
    /// 编辑器 Play Mode 下动态生成，把状态机信息抄到序列化字段供 Inspector 监视。
    /// </summary>
    public class FsmMonitor : MonoBehaviour
    {
        private const string DebuggerObjectName = "Fsm Debugger";
        private static readonly List<FsmSystem> s_FsmSystems = new List<FsmSystem>();
        private static FsmMonitor s_Instance;

        [Header("有限状态机")]
        [SerializeField]
        private List<FsmDebugInfo> _fsms = new List<FsmDebugInfo>();

        [Header("流程")]
        [SerializeField]
        private List<FsmDebugInfo> _procedures = new List<FsmDebugInfo>();

        private readonly List<FsmBase> _tempFsms = new List<FsmBase>();
        private readonly List<string> _tempStateNames = new List<string>();

        /// <summary>
        /// 确保监视物体已创建。
        /// </summary>
        public static void EnsureCreated()
        {
            if (s_Instance != null)
            {
                return;
            }

            if (!Application.isPlaying)
            {
                return;
            }

            GameObject gameObject = new GameObject(DebuggerObjectName);
            DontDestroyOnLoad(gameObject);
            gameObject.hideFlags = HideFlags.DontSave;
            s_Instance = gameObject.AddComponent<FsmMonitor>();
        }

        /// <summary>
        /// 登记有限状态机管理器。
        /// </summary>
        public static void Register(FsmSystem fsmSystem)
        {
            if (fsmSystem == null || s_FsmSystems.Contains(fsmSystem))
            {
                return;
            }

            s_FsmSystems.Add(fsmSystem);
            EnsureCreated();
        }

        /// <summary>
        /// 注销有限状态机管理器。
        /// </summary>
        public static void Unregister(FsmSystem fsmSystem)
        {
            s_FsmSystems.Remove(fsmSystem);
            if (s_FsmSystems.Count == 0 && s_Instance != null)
            {
                Destroy(s_Instance.gameObject);
                s_Instance = null;
            }
        }

        private void OnDestroy()
        {
            if (s_Instance == this)
            {
                s_Instance = null;
            }
        }

        private void LateUpdate()
        {
            _tempFsms.Clear();
            for (int i = 0; i < s_FsmSystems.Count; i++)
            {
                s_FsmSystems[i].GetAllFsms(_tempFsms);
            }

            SyncDebugInfoList(_fsms, _tempFsms.Count);

            string procedureOwnerType = typeof(ProcedureSystem).FullName;
            int procedureCount = 0;
            for (int i = 0; i < _tempFsms.Count; i++)
            {
                FillDebugInfo(_fsms[i], _tempFsms[i]);
                if (_tempFsms[i].OwnerTypeName == procedureOwnerType)
                {
                    procedureCount++;
                }
            }

            SyncDebugInfoList(_procedures, procedureCount);
            int procedureIndex = 0;
            for (int i = 0; i < _tempFsms.Count; i++)
            {
                if (_tempFsms[i].OwnerTypeName != procedureOwnerType)
                {
                    continue;
                }

                FillDebugInfo(_procedures[procedureIndex], _tempFsms[i]);
                procedureIndex++;
            }
        }

        private static void SyncDebugInfoList(List<FsmDebugInfo> infos, int count)
        {
            while (infos.Count < count)
            {
                infos.Add(new FsmDebugInfo());
            }

            while (infos.Count > count)
            {
                infos.RemoveAt(infos.Count - 1);
            }
        }

        private void FillDebugInfo(FsmDebugInfo info, FsmBase fsm)
        {
            info.Name = fsm.Name;
            info.Owner = fsm.OwnerName;
            info.OwnerType = fsm.OwnerTypeName;
            info.IsRunning = fsm.IsRunning;
            info.CurrentState = fsm.CurrentStateName;
            info.CurrentStateTime = fsm.CurrentStateTime;
            fsm.GetAllStateNames(_tempStateNames);
            info.States.Clear();
            info.States.AddRange(_tempStateNames);
        }
    }
}
#endif
