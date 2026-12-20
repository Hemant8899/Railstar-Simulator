using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 outsideOffset = new Vector3(0f, 5.2f, -12f);
    public Vector3 cabinOffset = new Vector3(0f, 2.7f, 2.2f);
    public bool cabinView;

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 offset = cabinView ? cabinOffset : outsideOffset;
        transform.position = Vector3.Lerp(transform.position, target.position + target.rotation * offset, Time.deltaTime * 4f);
        Quaternion desired = cabinView
            ? target.rotation
            : Quaternion.LookRotation(target.position + Vector3.up * 1.5f - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * 4f);
    }

    public void ToggleView() { cabinView = !cabinView; }
}
