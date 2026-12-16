using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkSessionController : MonoBehaviour
{
    [SerializeField] private ushort port = 7777;
    [SerializeField] private string address = "127.0.0.1";

    public void StartHost()
    {
        var manager = EnsureNetworkManager();
        if (manager != null && !manager.IsListening) manager.StartHost();
    }

    public void StartClient()
    {
        var manager = EnsureNetworkManager();
        if (manager == null || manager.IsListening) return;
        var transport = manager.GetComponent<UnityTransport>();
        transport.SetConnectionData(address, port);
        manager.StartClient();
    }

    public void StopSession()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            NetworkManager.Singleton.Shutdown();
    }

    private NetworkManager EnsureNetworkManager()
    {
        if (NetworkManager.Singleton != null) return NetworkManager.Singleton;
        var root = new GameObject("GILLA Network Manager");
        DontDestroyOnLoad(root);
        var transport = root.AddComponent<UnityTransport>();
        var manager = root.AddComponent<NetworkManager>();
        manager.NetworkConfig = new NetworkConfig
        {
            NetworkTransport = transport,
            EnableSceneManagement = true
        };
        transport.SetConnectionData("0.0.0.0", port);
        return manager;
    }
}
