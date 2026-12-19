using UnityEngine;
using Unity.Netcode;

namespace LeftLeftLeft.Networking
{
    /// <summary>Minimal host/client bootstrap. Configure NetworkManager and UnityTransport in the scene.</summary>
    public sealed class OnlineSessionBootstrap : MonoBehaviour
    {
        [SerializeField] private NetworkManager networkManager;

        private void Awake()
        {
            if (networkManager == null)
                networkManager = FindFirstObjectByType<NetworkManager>();
        }

        public void StartHost()
        {
            if (networkManager == null) { Debug.LogError("NetworkManager is missing."); return; }
            networkManager.StartHost();
        }

        public void StartClient()
        {
            if (networkManager == null) { Debug.LogError("NetworkManager is missing."); return; }
            networkManager.StartClient();
        }

        public void ShutdownSession()
        {
            if (networkManager != null && networkManager.IsListening)
                networkManager.Shutdown();
        }
    }
}
