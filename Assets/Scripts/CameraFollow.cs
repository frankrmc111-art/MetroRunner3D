using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5.2f, -7.8f);
    [SerializeField] private float lateralSmoothSpeed = 6f;
    [SerializeField] private float lookAheadZ = 6f;

    private void LateUpdate()
    {
        if (target == null) return;

        float desiredX = Mathf.Lerp(transform.position.x, target.position.x * 0.65f, lateralSmoothSpeed * Time.deltaTime);
        float desiredY = offset.y;
        float desiredZ = target.position.z + offset.z;

        transform.position = new Vector3(desiredX, desiredY, desiredZ);

        Vector3 lookTarget = new Vector3(target.position.x * 0.4f, 1.2f, target.position.z + lookAheadZ);
        transform.LookAt(lookTarget);
    }
}
