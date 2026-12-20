using UnityEngine;

public class TrainController : MonoBehaviour
{
    [Header("Driving")]
    public float maxSpeedKmh = 130f;
    public float acceleration = 1.15f;
    public float brakeForce = 3.2f;
    public float serviceBrakeRate = 2.8f;
    public float rollingResistance = 0.12f;
    public float speedKmh;
    [Range(0f, 1f)] public float throttle;
    [Range(0f, 1f)] public float brake;

    [Header("Locomotive systems")]
    public bool hornActive;
    public bool headlightOn = true;
    public bool wipersOn;
    public bool doorsOpen;

    Transform[] wheelTransforms;
    RailwaySignalController activeSignal;

    void Awake()
    {
        var all = GetComponentsInChildren<Transform>();
        var wheels = new System.Collections.Generic.List<Transform>();
        foreach (var item in all)
            if (item.name == "WAP-7 Wheelset") wheels.Add(item);
        wheelTransforms = wheels.ToArray();
        activeSignal = FindFirstObjectByType<RailwaySignalController>();
        if (activeSignal != null) activeSignal.train = this;
    }

    void Update()
    {
        // Keyboard inputs supplement the on-screen touch controls.
        float throttleInput = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f;
        float brakeInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f;
        float commandedThrottle = Mathf.Max(throttle, throttleInput);
        float commandedBrake = Mathf.Max(brake, brakeInput);

        float speedMs = speedKmh / 3.6f;
        float traction = commandedThrottle * acceleration;
        float braking = commandedBrake * brakeForce;

        // A red signal creates a calculated safe-speed envelope so the train
        // brakes progressively and stops before its front reaches the signal.
        if (activeSignal != null && activeSignal.MustStop())
        {
            float distanceToStopPoint = Mathf.Max(0f,
                activeSignal.transform.position.z - transform.position.z - 9.5f);
            float safeApproachSpeed = Mathf.Sqrt(2f * serviceBrakeRate * distanceToStopPoint);
            if (speedMs > safeApproachSpeed)
            {
                traction = 0f;
                braking = Mathf.Max(braking, serviceBrakeRate);
            }
        }

        float resistance = speedMs > 0.01f ? rollingResistance : 0f;
        float netAcceleration = traction - braking - resistance;
        speedMs = Mathf.Max(0f, speedMs + netAcceleration * Time.deltaTime);
        speedMs = Mathf.Min(speedMs, maxSpeedKmh / 3.6f);
        speedKmh = speedMs * 3.6f;
        transform.Translate(Vector3.forward * speedMs * Time.deltaTime, Space.World);

        float wheelDegrees = speedMs / 0.46f * Mathf.Rad2Deg * Time.deltaTime;
        foreach (var wheel in wheelTransforms)
            if (wheel != null) wheel.Rotate(Vector3.right, wheelDegrees, Space.World);

        if (Input.GetKeyDown(KeyCode.C))
        {
            CameraFollow cameraRig = FindFirstObjectByType<CameraFollow>();
            if (cameraRig != null) cameraRig.ToggleView();
        }
        if (Input.GetKeyDown(KeyCode.H)) hornActive = true;
        if (Input.GetKeyUp(KeyCode.H)) hornActive = false;
        if (Input.GetKeyDown(KeyCode.L)) ToggleHeadlight();
        if (Input.GetKeyDown(KeyCode.J)) ToggleWipers();
        if (Input.GetKeyDown(KeyCode.D)) ToggleDoors();
    }

    public void SetThrottle(float value) { throttle = Mathf.Clamp01(value); }
    public void SetBrake(float value) { brake = Mathf.Clamp01(value); }
    public void ReleaseControls() { throttle = 0f; brake = 0f; }
    public void ToggleHorn() { hornActive = !hornActive; }
    public void ToggleHeadlight() { headlightOn = !headlightOn; }
    public void ToggleWipers() { wipersOn = !wipersOn; }
    public void ToggleDoors() { doorsOpen = !doorsOpen; }
    public void ToggleSignal() { if (activeSignal != null) activeSignal.ToggleAspect(); }
}