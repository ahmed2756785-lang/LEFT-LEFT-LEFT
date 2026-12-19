using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace LeftLeftLeft.Networking
{
    /// <summary>
    /// Starts a direct local-network session. No Internet, Lobby, Relay, or external server is used.
    /// All phones must be connected to the same Wi-Fi network or to the host phone's hotspot.
    /// </summary>
    public sealed class LanSessionBootstrap : MonoBehaviour
    {
        [SerializeField] private NetworkManager networkManager;
        [SerializeField] private UnityTransport transport;
        [SerializeField, Min(1)] private ushort port = 7777;

        private void Awake()
        {
            if (networkManager == null)
                networkManager = FindFirstObjectByType<NetworkManager>();
            if (transport == null && networkManager != null)
                transport = networkManager.GetComponent<UnityTransport>();
        }

        public bool StartHost()
        {
            if (!ValidateSetup()) return false;

            // Listen on every local network interface so other phones can connect.
            transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
            return networkManager.StartHost();
        }

        public bool StartClient(string hostIpAddress)
        {
            if (!ValidateSetup()) return false;
            if (string.IsNullOrWhiteSpace(hostIpAddress))
            {
                Debug.LogError("Enter the host phone's local IP address.");
                return false;
            }

            transport.SetConnectionData(hostIpAddress.Trim(), port);
            return networkManager.StartClient();
        }

        public void StopSession()
        {
            if (networkManager != null && networkManager.IsListening)
                networkManager.Shutdown();
        }

        private bool ValidateSetup()
        {
            if (networkManager == null || transport == null)
            {
                Debug.LogError("LAN setup requires a NetworkManager with a UnityTransport component.");
                return false;
            }

            if (networkManager.IsListening)
            {
                Debug.LogWarning("A network session is already running.");
                return false;
            }

            return true;
        }
    }
}
