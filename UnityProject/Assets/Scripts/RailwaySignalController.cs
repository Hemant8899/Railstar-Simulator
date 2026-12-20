using UnityEngine;

public class RailwaySignalController : MonoBehaviour
{
    public TrainController train;
    public Renderer redAspect;
    public Renderer greenAspect;
    public bool isGreen = true;
    public float stopDistance = 9f;

    void Start() { RefreshAspects(); }

    void Update()
    {
        if (train == null) return;
        RefreshAspects();
    }

    public void ToggleAspect()
    {
        isGreen = !isGreen;
        RefreshAspects();
    }

    public bool MustStop()
    {
        if (isGreen || train == null) return false;
        float remaining = transform.position.z - train.transform.position.z;
        return remaining > 0f && remaining <= stopDistance;
    }

    void RefreshAspects()
    {
        if (redAspect != null) redAspect.enabled = !isGreen;
        if (greenAspect != null) greenAspect.enabled = isGreen;
    }
}