using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace BrunoMikoski.Core.DevelopmentTools
{
    /// <summary>
    /// Helper class for singleton reset on domain reload. Must be non-generic because
    /// [RuntimeInitializeOnLoadMethod] cannot be used on methods in generic classes.
    /// </summary>
    #if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
    #endif
    internal static class SingletonMonoBehaviourRegistry
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnSubsystemRegistration()
        {
            foreach (var reset in _resetActions)
            {
                reset?.Invoke();
            }
        }

        private static readonly List<Action> _resetActions = new();

        public static void RegisterReset(Action reset)
        {
            _resetActions.Add(reset);
        }
    }

    #if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
    #endif
    public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : Component
    {
        private static bool hasInstance;
        private static T instance;

        static SingletonMonoBehaviour()
        {
            SingletonMonoBehaviourRegistry.RegisterReset(() =>
            {
                instance = null;
                hasInstance = false;
            });
        }
        public static T Instance
        {
            get
            {
                if (!hasInstance)
                {
#if UNITY_6000_0_OR_NEWER
                    instance = FindAnyObjectByType<T>();
#else
                    instance = FindObjectOfType<T>();
#endif
                    if (instance == null)
                    {
                        GameObject obj = new GameObject
                        {
                            name = $"{typeof(T).Name} (Singleton)"
                        };
                        instance = obj.AddComponent<T>();
                    }

                    hasInstance = instance != null;
                }

                return instance;
            }
        }

        protected virtual void Awake()
        {
            if (instance == null)
            {
                instance = this as T;
                hasInstance = true;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}