using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor))]
public class EngineAssemblyHelper : MonoBehaviour
{
    [Header("References")]
    public EngineController engineController;
    public Transform enginePart;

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
        Debug.Log($"Engine part {args.interactableObject.transform.name} inserted!");

        // Notify engine controller to recheck assembly
        if (engineController != null)
        {
            engineController.RecheckAssembly();
        }

        // Optional: Snap the part to perfect position
        if (enginePart != null && args.interactableObject.transform != null)
        {
            args.interactableObject.transform.position = enginePart.position;
            args.interactableObject.transform.rotation = enginePart.rotation;
        }
    }

    void OnPartRemoved(SelectExitEventArgs args)
    {
        Debug.Log($"Engine part {args.interactableObject.transform.name} removed!");

        // Could disable engine if running and critical part removed
        if (engineController != null && engineController.IsEngineRunning)
        {
            Debug.LogWarning("Engine part removed while running! Stopping engine...");
            engineController.StopEngine();
        }
    }
}
