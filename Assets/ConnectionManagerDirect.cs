using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class DirectConnectionManager : MonoBehaviour
{
    [SerializeField] string ipAddress = "192.168.1.1";
    [SerializeField] ushort port = 7777;

    UnityTransport transport;

    void Awake()
    {
        transport = GetComponent<UnityTransport>();
    }

    public void StartHost()
    {
        transport.SetConnectionData(ipAddress, port);
        NetworkManager.Singleton.StartHost();
    }

    public void StartClient()
    {
        transport.SetConnectionData(ipAddress, port);
        NetworkManager.Singleton.StartClient();
    }
}