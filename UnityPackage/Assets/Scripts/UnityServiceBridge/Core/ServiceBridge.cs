using System;
using System.Collections.Generic;
using UnityEngine;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

namespace UnityServiceBridge.Core
{
    /// <summary>
    /// Main orchestrator for the UnityServiceBridge
    /// Manages service lifecycle, dependencies, and coordination
    /// </summary>
    public class ServiceBridge : MonoBehaviour
    {
        private static ServiceBridge _instance;
        public static ServiceBridge Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("ServiceBridge");
                    _instance = go.AddComponent<ServiceBridge>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        [Header("Service Configuration")]
        public ServiceBridgeConfiguration configuration;
        
        [Header("Service Enablement")]
        public bool enableMediaService = true;
        public bool enableGoogleService = true;
        public bool enableIdentityService = false;
        public bool enableCloudService = false;
        public bool enableDataService = false;
        public bool enableIntelligenceService = false;

        // Service references
        public MediaService MediaService { get; private set; }
        public GoogleService GoogleService { get; private set; }
        // TODO: Add other services as they're implemented
        // public IdentityService IdentityService { get; private set; }
        // public CloudService CloudService { get; private set; }
        // public DataService DataService { get; private set; }
        // public IntelligenceService IntelligenceService { get; private set; }

        // Bridge state
        public BridgeStatus Status { get; private set; }
        public List<string> LoadedServices { get; private set; } = new List<string>();

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeBridge();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        public void InitializeBridge()
        {
            Status = BridgeStatus.Initializing;
            Debug.Log("UnityServiceBridge: Initializing...");
            
            try
            {
                // 1. Load configuration
                LoadConfiguration();
                
                // 2. Register and initialize services
                RegisterServices();
                
                // 3. Start enabled services
                StartServices();
                
                Status = BridgeStatus.Ready;
                Debug.Log("UnityServiceBridge: Initialization complete");
            }
            catch (Exception ex)
            {
                Status = BridgeStatus.Error;
                Debug.LogError($"UnityServiceBridge: Initialization failed - {ex.Message}");
            }
        }

        private void LoadConfiguration()
        {
            if (configuration == null)
            {
                // Try to load from Resources
                configuration = Resources.Load<ServiceBridgeConfiguration>("ServiceBridgeConfig");
                
                if (configuration == null)
                {
                    // Create default configuration
                    configuration = CreateDefaultConfiguration();
                    Debug.LogWarning("UnityServiceBridge: Using default configuration. Consider creating a ServiceBridgeConfiguration asset.");
                }
            }
        }

        private ServiceBridgeConfiguration CreateDefaultConfiguration()
        {
            var config = ScriptableObject.CreateInstance<ServiceBridgeConfiguration>();
            config.mediaServiceConfig = new MediaConfiguration();
            config.googleServiceConfig = new GoogleConfiguration();
            return config;
        }

        private void RegisterServices()
        {
            var registry = ServiceRegistry.Instance;

            // Register MediaService if enabled
            if (enableMediaService)
            {
                MediaService = CreateService<MediaService>(configuration.mediaServiceConfig);
                registry.RegisterService(MediaService);
                LoadedServices.Add("MediaService");
                Debug.Log("UnityServiceBridge: MediaService registered");
            }

            // Register GoogleService if enabled
            if (enableGoogleService)
            {
                GoogleService = CreateService<GoogleService>(configuration.googleServiceConfig);
                registry.RegisterService(GoogleService);
                LoadedServices.Add("GoogleService");
                Debug.Log("UnityServiceBridge: GoogleService registered");
            }

            // TODO: Register other services as they're implemented
        }

        private T CreateService<T>(ServiceConfiguration config) where T : MonoBehaviour, IService
        {
            GameObject serviceGO = new GameObject(typeof(T).Name);
            serviceGO.transform.SetParent(transform);
            
            T service = serviceGO.AddComponent<T>();
            service.Configure(config);
            
            return service;
        }

        private void StartServices()
        {
            ServiceRegistry.Instance.StartAllServices();
        }

        /// <summary>
        /// Static access to services for easy usage
        /// </summary>
        public static class Services
        {
            public static MediaService Media => Instance.MediaService;
            public static GoogleService Google => Instance.GoogleService;
            // TODO: Add other services as they're implemented
            // public static IdentityService Identity => Instance.IdentityService;
            // public static CloudService Cloud => Instance.CloudService;
            // public static DataService Data => Instance.DataService;
            // public static IntelligenceService Intelligence => Instance.IntelligenceService;
        }

        /// <summary>
        /// Configure Google service after initialization
        /// </summary>
        public void ConfigureGoogleService(GoogleConfiguration config)
        {
            if (configuration == null)
            {
                LoadConfiguration();
            }
            
            configuration.googleServiceConfig = config;
            
            // Re-register Google service if it's enabled but not registered
            if (enableGoogleService && GoogleService == null)
            {
                RegisterGoogleService();
            }
        }
        
        private void RegisterGoogleService()
        {
            var registry = ServiceRegistry.Instance;
            GoogleService = CreateService<GoogleService>(configuration.googleServiceConfig);
            registry.RegisterService(GoogleService);
            LoadedServices.Add("GoogleService");
            Debug.Log("UnityServiceBridge: GoogleService registered");
        }

        void OnDestroy()
        {
            ServiceRegistry.Instance?.StopAllServices();
        }

        public enum BridgeStatus
        {
            Uninitialized,
            Initializing,
            Ready,
            Error
        }
    }

    /// <summary>
    /// Configuration for the entire ServiceBridge
    /// </summary>
    [CreateAssetMenu(fileName = "ServiceBridgeConfig", menuName = "UnityServiceBridge/Service Bridge Configuration")]
    public class ServiceBridgeConfiguration : ScriptableObject
    {
        [Header("Service Configurations")]
        public MediaConfiguration mediaServiceConfig = new MediaConfiguration();
        public GoogleConfiguration googleServiceConfig = new GoogleConfiguration();
        
        // TODO: Add other service configurations as they're implemented
        // public IdentityConfiguration identityServiceConfig = new IdentityConfiguration();
        // public CloudConfiguration cloudServiceConfig = new CloudConfiguration();
        // public DataConfiguration dataServiceConfig = new DataConfiguration();
        // public IntelligenceConfiguration intelligenceServiceConfig = new IntelligenceConfiguration();
    }
}