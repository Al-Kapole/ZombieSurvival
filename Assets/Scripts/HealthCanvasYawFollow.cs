using UnityEngine;

public class HealthCanvasYawFollow : MonoBehaviour
{
    private Camera mainCam;
    private Transform thisTransform;

    private void Awake()
    {
        mainCam = Camera.main;
        thisTransform = transform;
    }

    private void LateUpdate()
    {
        if (mainCam == null)
            return;

        float cameraYaw = mainCam.transform.eulerAngles.y;
        thisTransform.rotation = Quaternion.Euler(-90f, cameraYaw + 180f, 0f);
    }
}