using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class EngineController : MonoBehaviour
{
    [Header("UI References")]
    public Button startEngineButton;
    public Button stopEngineButton;
    public Slider accelerationSlider;

    [Header("Audio")]
    public AudioSource engineStartSound;
    public AudioSource engineLoopSound;

    [Header("Engine Settings")]
    public float maxRPM = 8000f;
    public float idleRPM = 1000f;
    public float accelerationRate = 2000f;
    public float decelerationRate = 1500f;

    [Header("Visual Feedback")]
    public Transform engineModel;
    public ParticleSystem exhaustParticles;

    [Header("Engine Assembly")]
    public Transform[] engineParts;
    public Transform[] requiredSockets;
    public float snapDistance = 0.05f;
    public GameObject assemblyCompleteIndicator;
    [Tooltip("Enable for testing - skips assembly requirement")]
    public bool skipAssemblyCheck = false;

    [Header("Fan (Ventilateur)")]
    public Transform fanTransform;
    public Vector3 fanRotationAxis = new Vector3(0, 1, 0); // Y-axis rotation (adjust if needed)
    public float fanRotationMultiplier = 0.5f; // Lower value = more visible rotation

    private bool isEngineRunning = false;
    private bool isAssemblyComplete = false;
    private float currentRPM = 0f;
    private float targetRPM = 0f;

    void Start()
    {
        SetupUIListeners();
        DisableControls();
        CheckAssemblyStatus();

        if (fanTransform == null)
        {
            Debug.LogError("Fan Transform is not assigned! Please drag the fan GameObject to the 'Fan Transform' field in Inspector.");
        }
    }

    void DisableControls()
    {
        if (accelerationSlider != null)
        {
            accelerationSlider.value = 0f;
            accelerationSlider.interactable = false;
        }
        if (startEngineButton != null)
        {
            startEngineButton.interactable = false;
        }
        if (stopEngineButton != null)
        {
            stopEngineButton.interactable = false;
        }
    }

    void Update()
    {
        // Check assembly status every frame
        if (!isAssemblyComplete)
        {
            CheckAssemblyStatus();
        }

        if (isEngineRunning)
        {
            // Smoothly interpolate current RPM towards target RPM
            currentRPM = Mathf.MoveTowards(currentRPM, targetRPM, accelerationRate * Time.deltaTime);

            // Update engine loop sound pitch based on RPM
            if (engineLoopSound != null && engineLoopSound.isPlaying)
            {
                float pitchRatio = Mathf.Lerp(0.8f, 2.0f, currentRPM / maxRPM);
                engineLoopSound.pitch = pitchRatio;
            }

            // Rotate engine model based on RPM (visual feedback)
            if (engineModel != null)
            {
                engineModel.Rotate(Vector3.up, currentRPM * Time.deltaTime * 0.1f);
            }

            // Rotate fan based on RPM - 1000 RPM = 1 rotation per second at multiplier 0.5
            if (fanTransform != null)
            {
                // Calculate rotation: (RPM / 60) = rotations per second, * 360 = degrees per second, * multiplier
                float rotationSpeed = (currentRPM / 60f) * 360f * fanRotationMultiplier;
                fanTransform.Rotate(fanRotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
                Debug.Log($"[FAN] RPM={currentRPM:F0}, RotSpeed={rotationSpeed:F1} deg/s");
            }
            else if (Time.frameCount % 60 == 0) // Only log every 60 frames to avoid spam
            {
                Debug.LogWarning("[FAN] Transform is not assigned! Drag fan GameObject to 'Fan Transform' field.");
            }
        }
        else
        {
            // Spin down when engine is stopped
            if (currentRPM > 0)
            {
                currentRPM = Mathf.MoveTowards(currentRPM, 0f, decelerationRate * Time.deltaTime);
                if (engineLoopSound != null && engineLoopSound.isPlaying)
                {
                    float pitchRatio = Mathf.Lerp(0.8f, 2.0f, currentRPM / maxRPM);
                    engineLoopSound.pitch = pitchRatio;
                }

                // Fan continues to spin down with momentum
                if (fanTransform != null && currentRPM > idleRPM * 0.1f)
                {
                    float rotationSpeed = (currentRPM / 60f) * 360f * fanRotationMultiplier;
                    fanTransform.Rotate(fanRotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
                }
            }
        }
    }

    void CheckAssemblyStatus()
    {
        // Skip assembly check for testing
        if (skipAssemblyCheck)
        {
            if (!isAssemblyComplete)
            {
                OnAssemblyComplete();
                Debug.Log("[TEST MODE] Assembly check skipped - engine ready to start!");
            }
            return;
        }

        if (engineParts == null || engineParts.Length == 0)
        {
            // No parts to check, assume assembled
            OnAssemblyComplete();
            return;
        }

        bool allPartsAssembled = true;

        for (int i = 0; i < engineParts.Length; i++)
        {
            if (engineParts[i] == null) continue;

            // Check if part is snapped to its socket (parented or close to socket position)
            if (requiredSockets != null && i < requiredSockets.Length && requiredSockets[i] != null)
            {
                float distance = Vector3.Distance(engineParts[i].position, requiredSockets[i].position);
                if (distance > snapDistance)
                {
                    allPartsAssembled = false;
                    break;
                }
            }
            // Alternative: check if part is parented to the main engine
            else if (engineParts[i].parent != engineModel)
            {
                allPartsAssembled = false;
                break;
            }
        }

        if (allPartsAssembled && !isAssemblyComplete)
        {
            OnAssemblyComplete();
        }
    }

    void OnAssemblyComplete()
    {
        isAssemblyComplete = true;
        Debug.Log("Engine Assembly Complete! You can now start the engine.");

        // Enable start button
        if (startEngineButton != null)
        {
            startEngineButton.interactable = true;
        }

        // Show completion indicator
        if (assemblyCompleteIndicator != null)
        {
            assemblyCompleteIndicator.SetActive(true);
        }
    }

    public void RecheckAssembly()
    {
        // Call this from XR Grab interactions when parts are dropped
        if (!isAssemblyComplete)
        {
            CheckAssemblyStatus();
        }
    }

    void SetupUIListeners()
    {
        if (startEngineButton != null)
            startEngineButton.onClick.AddListener(StartEngine);

        if (stopEngineButton != null)
        {
            stopEngineButton.onClick.AddListener(StopEngine);
            stopEngineButton.interactable = false;
        }

        if (accelerationSlider != null)
            accelerationSlider.onValueChanged.AddListener(OnAccelerationChanged);
    }

    public void StartEngine()
    {
        if (isEngineRunning) return;
        if (!isAssemblyComplete)
        {
            Debug.LogWarning("Cannot start engine - Assembly not complete!");
            return;
        }

        isEngineRunning = true;
        targetRPM = idleRPM;

        // Play start sound
        if (engineStartSound != null)
            engineStartSound.Play();

        // Start loop sound after a short delay
        if (engineLoopSound != null)
            Invoke(nameof(StartLoopSound), 0.5f);

        // Enable slider and stop button
        if (accelerationSlider != null)
            accelerationSlider.interactable = true;
        if (stopEngineButton != null)
            stopEngineButton.interactable = true;
        if (startEngineButton != null)
            startEngineButton.interactable = false;

        // Start particles
        if (exhaustParticles != null)
            exhaustParticles.Play();

        Debug.Log("Engine Started!");
    }

    void StartLoopSound()
    {
        if (engineLoopSound != null && isEngineRunning)
            engineLoopSound.Play();
    }

    public void StopEngine()
    {
        if (!isEngineRunning) return;

        isEngineRunning = false;
        targetRPM = 0f;

        // Stop loop sound
        if (engineLoopSound != null)
            engineLoopSound.Stop();

        // Disable slider and stop button, enable start button
        if (accelerationSlider != null)
        {
            accelerationSlider.interactable = false;
            accelerationSlider.value = 0f;
        }
        if (stopEngineButton != null)
            stopEngineButton.interactable = false;
        if (startEngineButton != null)
            startEngineButton.interactable = true;

        // Stop particles
        if (exhaustParticles != null)
            exhaustParticles.Stop();

        Debug.Log("Engine Stopped!");
    }

    public void OnAccelerationChanged(float value)
    {
        if (!isEngineRunning) return;

        // Map slider value (0-1) to RPM range (idle to max)
        targetRPM = Mathf.Lerp(idleRPM, maxRPM, value);
        Debug.Log($"Acceleration: {value:P0} - Target RPM: {targetRPM:F0}");
    }

    public bool IsEngineRunning => isEngineRunning;
    public float CurrentRPM => currentRPM;
}
