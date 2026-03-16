using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class JoinWorldButton : MonoBehaviour
{
    [SerializeField] VRConnectionManager connectionManager;
    [SerializeField] string profileName = "Player";
    [SerializeField] string sessionName = "SolarRoom";

    XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(OnSelected);
    }

    void OnDestroy()
    {
        interactable.selectEntered.RemoveListener(OnSelected);
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        connectionManager.JoinSharedWorldAsync(profileName, sessionName);
    }
}