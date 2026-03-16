using Unity.Netcode;
using UnityEngine;

public class VRPlayerCamera : NetworkBehaviour
{
    [SerializeField] private Camera vrCamera;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            vrCamera.gameObject.SetActive(false);
        }
    }
}