using System;

namespace UnityServiceBridge.Core
{
    /// <summary>
    /// Base contract for all services in the UnityServiceBridge
    /// </summary>
    public interface IService
    {
        string ServiceName { get; }
        string Version { get; }
        ServiceStatus Status { get; }
        
        void Initialize();
        void Start();
        void Stop();
        void Configure(ServiceConfiguration config);
        
        event EventHandler<ServiceStatusChangedEventArgs> StatusChanged;
    }

    public enum ServiceStatus
    {
        Uninitialized,
        Initializing,
        Ready,
        Running,
        Stopping,
        Stopped,
        Error
    }

    public class ServiceStatusChangedEventArgs : EventArgs
    {
        public ServiceStatus OldStatus { get; set; }
        public ServiceStatus NewStatus { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Base configuration class for all services
    /// </summary>
    [System.Serializable]
    public abstract class ServiceConfiguration
    {
        public bool enableLogging = true;
        public bool enablePerformanceMonitoring = false;
        public string configurationName = "Default";
    }
}