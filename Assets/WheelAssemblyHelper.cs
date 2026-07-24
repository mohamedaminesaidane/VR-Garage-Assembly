using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor))]
public class WheelAssemblyHelper : MonoBehaviour
{
    [Header("References")]
    public WheelController wheelController;
    public Transform wheelPart;

    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;

    void Start()
    {
        socket = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();

        if (socket != null)
        {
            socket.selectEntered.AddListener(OnPartInserted);
            socket.selectExited.AddListener(OnPartRemoved);
        }
    }

    void OnDestroy()
    {
        if (socket != null)
        {
            socket.selectEntered.RemoveListener(OnPartInserted);
            socket.selectExited.RemoveListener(OnPartRemoved);
        }
    }

    void OnPartInserted(SelectEnterEventArgs args)
    {
        Debug.Log($"Wheel part {args.interactableObject.transform.name} inserted!");

        // Notify wheel controller to recheck assembly
        if (wheelController != null)
        {
            wheelController.RecheckAssembly();
        }

        // Optional: Snap the part to perfect position
        if (wheelPart != null && args.interactableObject.transform != null)
        {
            args.interactableObject.transform.position = wheelPart.position;
            args.interactableObject.transform.rotation = wheelPart.rotation;
        }
    }

    void OnPartRemoved(SelectExitEventArgs args)
    {
        Debug.Log($"Wheel part {args.interactableObject.transform.name} removed!");

        // Stop wheels if running and critical part removed
        if (wheelController != null && wheelController.IsWheelsRunning)
        {
            Debug.LogWarning("Wheel part removed while running! Stopping wheels...");
            wheelController.StopWheels();
        }
    }
}
