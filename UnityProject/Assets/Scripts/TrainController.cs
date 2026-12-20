using UnityEngine;

public class TrainController : MonoBehaviour
{
    [Header("Driving")]
    public float maxSpeedKmh = 130f;
    public float acceleration = 1.15f;
    public float brakeForce = 3.2f;
    public float rollingResistance = 0.12f;
    public float speedKmh;
    public float throttle;
    public float brake;

    Transform[] wheelTransforms;
    RailwaySignalController activeSignal;
    public float serviceBrakeRate = 2.8f;
    public float throttleRampRate = 1.8f;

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

    [Header("Locomotive systems")]
    public bool hornActive;
    public bool headlightOn = true;
    public bool wipersOn;
    public bool doorsOpen;

    void Update()
    {
        float throttleInput = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f;
        float brakeInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f;
        throttle = Mathf.Max(throttle, throttleInput);
        brake = Mathf.Max(brake, brakeInput);

        float speedMs = speedKmh / 3.6f;
        speedMs += (throttle * acceleration - brake * brakeForce - rollingResistance) * Time.deltaTime;
        speedMs = Mathf.Clamp(speedMs, 0f, maxSpeedKmh / 3.6f);
        speedKmh = speedMs * 3.6f;
        transform.Translate(Vector3.forward * speedMs * Time.deltaTime, Space.World);
        // Rotate the visible wheel meshes in sync with locomotive speed.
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