using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [SerializeField] private Vector3 offset = Vector3.zero;

    [Header("Movement")]
    [SerializeField] private float followSpeed = 10f;

    [Header("Bounds")]
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds; 
    
    private float height = 15f;

    void Awake()
    {
        height = transform.position.y;
    }
    public void SetTarget(Transform target)
    {
        this.target = target;
        enabled = true;
    }
    public void RemoveTarget()
    {
        enabled = false;
        target = null;
    }

    private void LateUpdate()
    {
        Vector3 desiredPos = new Vector3(target.position.x + offset.x, height, target.position.z + offset.z);

        desiredPos.x = Mathf.Clamp(desiredPos.x, minBounds.x, maxBounds.x);
        desiredPos.z = Mathf.Clamp(desiredPos.z, minBounds.y, maxBounds.y);

        transform.position = Vector3.Lerp(transform.position,desiredPos,followSpeed * Time.deltaTime);
    }
}
