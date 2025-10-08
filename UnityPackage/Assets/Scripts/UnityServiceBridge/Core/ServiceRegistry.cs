using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityServiceBridge.Core
{
    /// <summary>
    /// Central service registry for discovery and lifecycle management
    /// </summary>
    public class ServiceRegistry : MonoBehaviour
    {
        private static ServiceRegistry _instance;
        public static ServiceRegistry Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("ServiceRegistry");
                    _instance = go.AddComponent<ServiceRegistry>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private Dictionary<Type, IService> _services = new Dictionary<Type, IService>();
        private Dictionary<string, IService> _servicesByName = new Dictionary<string, IService>();

        /// <summary>
        /// Register a service in the registry
        /// </summary>
        public void RegisterService<T>(T service) where T : IService
        {
            if (service == null)
            {
                Debug.LogError("Cannot register null service");
                return;
            }

            _services[typeof(T)] = service;
            _servicesByName[service.ServiceName] = service;
            
            try
            {
                service.Initialize();
                Debug.Log($"Service registered: {service.ServiceName} v{service.Version}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to initialize service {service.ServiceName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Get a service by type
        /// </summary>
        public T GetService<T>() where T : IService
        {
            _services.TryGetValue(typeof(T), out IService service);
            return (T)service;
        }

        /// <summary>
        /// Get a service by name
        /// </summary>
        public IService GetService(string serviceName)
        {
            _servicesByName.TryGetValue(serviceName, out IService service);
            return service;
        }

        /// <summary>
        /// Check if a service is registered
        /// </summary>
        public bool IsServiceRegistered<T>() where T : IService
        {
            return _services.ContainsKey(typeof(T));
        }

        /// <summary>
        /// Start all registered services
        /// </summary>
        public void StartAllServices()
        {
            foreach (var service in _services.Values)
            {
                try
                {
                    service.Start();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to start service {service.ServiceName}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Stop all registered services
        /// </summary>
        public void StopAllServices()
        {
            foreach (var service in _services.Values)
            {
                try
                {
                    service.Stop();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to stop service {service.ServiceName}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Get all registered service names
        /// </summary>
        public string[] GetRegisteredServiceNames()
        {
            var names = new string[_servicesByName.Count];
            _servicesByName.Keys.CopyTo(names, 0);
            return names;
        }

        void OnDestroy()
        {
            StopAllServices();
        }
    }
}