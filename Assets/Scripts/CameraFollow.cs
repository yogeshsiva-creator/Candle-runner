using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] private float smoothSpeed = 1f;

    private Vector3 offset;

    private void Awake()
    {
        offset = transform.position - target.position;
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(
            Mathf.Lerp(transform.position.x, target.position.x, smoothSpeed),
            target.position.y + offset.y,
            target.position.z + offset.z
        );
    }
}