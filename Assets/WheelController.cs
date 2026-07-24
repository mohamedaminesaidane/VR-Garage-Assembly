using UnityEngine;
using UnityEngine.UI;

public class WheelController : MonoBehaviour
{
    [Header("UI References")]
    public Button startWheelsButton;
    public Button stopWheelsButton;
    public Slider speedSlider;

    [Header("Audio")]
    public AudioSource wheelsStartSound;
    public AudioSource wheelsLoopSound;

    [Header("Wheel Settings")]
    public float maxSpeed = 100f;
    public float idleSpeed = 10f;
    public float accelerationRate = 50f;
    public float decelerationRate = 30f;

    [Header("Wheel References")]
    public Transform[] wheels;
    public Vector3 wheelRotationAxis = new Vector3(1, 0, 0); // X-axis rotation
    public float wheelRotationMultiplier = 1f;

    [Header("Wheel Assembly")]
    public Transform[] wheelParts;
    public Transform[] requiredSockets;
    public float snapDistance = 0.05f;
    public GameObject assemblyCompleteIndicator;
    [Tooltip("Enable for testing - skips assembly requirement")]
    public bool skipAssemblyCheck = false;

    private bool isWheelsRunning = false;
    private bool isAssemblyComplete = false;
    private float currentSpeed = 0f;
    private float targetSpeed = 0f;

    void Start()
    {
        SetupUIListeners();
        DisableControls();
        CheckAssemblyStatus();

        if (wheels == null || wheels.Length == 0)
        {
            Debug.LogError("Wheels array is not assigned! Please drag the wheel GameObjects to the 'Wheels' array in Inspector.");
        }
    }

    void DisableControls()
    {
        if (speedSlider != null)
        {
            speedSlider.value = 0f;
            speedSlider.interactable = false;
        }
        if (startWheelsButton != null)
        {
            startWheelsButton.interactable = false;
        }
        if (stopWheelsButton != null)
        {
            stopWheelsButton.interactable = false;
        }
    }

    void Update()
    {
        // Check assembly status every frame
        if (!isAssemblyComplete)
        {
            CheckAssemblyStatus();
        }

        if (isWheelsRunning)
        {
            // Smoothly interpolate current speed towards target speed
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelerationRate * Time.deltaTime);

            // Update wheels loop sound pitch based on speed
            if (wheelsLoopSound != null && wheelsLoopSound.isPlaying)
            {
                float pitchRatio = Mathf.Lerp(0.8f, 2.0f, currentSpeed / maxSpeed);
                wheelsLoopSound.pitch = pitchRatio;
            }

            // Rotate wheels based on speed
            if (wheels != null && wheels.Length > 0)
            {
                float rotationSpeed = currentSpeed * wheelRotationMultiplier * 360f; // degrees per second
                foreach (Transform wheel in wheels)
                {
                    if (wheel != null)
                    {
                        wheel.Rotate(wheelRotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
                    }
                }
            }
        }
        else
        {
            // Spin down when wheels are stopped
            if (currentSpeed > 0)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, decelerationRate * Time.deltaTime);
                if (wheelsLoopSound != null && wheelsLoopSound.isPlaying)
                {
                    float pitchRatio = Mathf.Lerp(0.8f, 2.0f, currentSpeed / maxSpeed);
                    wheelsLoopSound.pitch = pitchRatio;
                }

                // Wheels continue to spin down with momentum
                if (wheels != null && wheels.Length > 0 && currentSpeed > idleSpeed * 0.1f)
                {
                    float rotationSpeed = currentSpeed * wheelRotationMultiplier * 360f;
                    foreach (Transform wheel in wheels)
                    {
                        if (wheel != null)
                        {
                            wheel.Rotate(wheelRotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
                        }
                    }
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
                Debug.Log("[TEST MODE] Assembly check skipped - wheels ready to start!");
            }
            return;
        }

        if (wheelParts == null || wheelParts.Length == 0)
        {
            // No parts to check, assume assembled
            OnAssemblyComplete();
            return;
        }

        bool allPartsAssembled = true;

        for (int i = 0; i < wheelParts.Length; i++)
        {
            if (wheelParts[i] == null) continue;

            // Check if part is snapped to its socket
            if (requiredSockets != null && i < requiredSockets.Length && requiredSockets[i] != null)
            {
                float distance = Vector3.Distance(wheelParts[i].position, requiredSockets[i].position);
                if (distance > snapDistance)
                {
                    allPartsAssembled = false;
                    break;
                }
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
        Debug.Log("Wheel Assembly Complete! You can now start the wheels.");

        // Enable start button
        if (startWheelsButton != null)
        {
            startWheelsButton.interactable = true;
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
        if (startWheelsButton != null)
            startWheelsButton.onClick.AddListener(StartWheels);

        if (stopWheelsButton != null)
        {
            stopWheelsButton.onClick.AddListener(StopWheels);
            stopWheelsButton.interactable = false;
        }

        if (speedSlider != null)
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
    }

    public void StartWheels()
    {
        if (isWheelsRunning) return;
        if (!isAssemblyComplete)
        {
            Debug.LogWarning("Cannot start wheels - Assembly not complete!");
            return;
        }

        isWheelsRunning = true;
        targetSpeed = idleSpeed;

        // Play start sound
        if (wheelsStartSound != null)
            wheelsStartSound.Play();

        // Start loop sound after a short delay
        if (wheelsLoopSound != null)
            Invoke(nameof(StartLoopSound), 0.5f);

        // Enable slider and stop button
        if (speedSlider != null)
            speedSlider.interactable = true;
        if (stopWheelsButton != null)
            stopWheelsButton.interactable = true;
        if (startWheelsButton != null)
            startWheelsButton.interactable = false;

        Debug.Log("Wheels Started!");
    }

    void StartLoopSound()
    {
        if (wheelsLoopSound != null && isWheelsRunning)
            wheelsLoopSound.Play();
    }

    public void StopWheels()
    {
        if (!isWheelsRunning) return;

        isWheelsRunning = false;
        targetSpeed = 0f;

        // Stop loop sound
        if (wheelsLoopSound != null)
            wheelsLoopSound.Stop();

        // Disable slider and stop button, enable start button
        if (speedSlider != null)
        {
            speedSlider.interactable = false;
            speedSlider.value = 0f;
        }
        if (stopWheelsButton != null)
            stopWheelsButton.interactable = false;
        if (startWheelsButton != null)
            startWheelsButton.interactable = true;

        Debug.Log("Wheels Stopped!");
    }

    public void OnSpeedChanged(float value)
    {
        if (!isWheelsRunning) return;

        // Map slider value (0-1) to speed range (idle to max)
        targetSpeed = Mathf.Lerp(idleSpeed, maxSpeed, value);
        Debug.Log($"Speed: {value:P0} - Target Speed: {targetSpeed:F0}");
    }

    public bool IsWheelsRunning => isWheelsRunning;
    public float CurrentSpeed => currentSpeed;
}
