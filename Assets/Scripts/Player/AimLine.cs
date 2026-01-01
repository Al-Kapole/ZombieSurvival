using Fusion;
using UnityEngine;

public class AimLine : NetworkBehaviour
{
    [SerializeField] private LineRenderer line;

    [SerializeField] private int lineLength = 5;

    [SerializeField] private float lineSeparation = 3;
    [SerializeField] private float lineShift = 1;

    private float gravityY;

    private Transform throwSocket;

    public void Initialize(Transform throwSocket)
    {
        this.throwSocket = throwSocket;
        gravityY = Physics.gravity.y;
        line.positionCount = lineLength;

        UndrawAimLine();
    }

    public void DrawAimLine(Vector3 shotForce, float mass)
    {
        line.enabled = true;
        float multiplier = 0.01f;
        Vector3 acceleration = shotForce / mass; // Adjusted force due to mass

        for (int i = 0; i < lineLength; i++)
        {
            float time = multiplier * (lineSeparation * i + lineShift);

            float pointX = throwSocket.position.x + acceleration.x * time;
            float pointZ = throwSocket.position.z + acceleration.z * time;
            float pointY = throwSocket.position.y + acceleration.y * time -
                (0.5f * -gravityY * time * time); // Standard physics formula

            line.SetPosition(i, new Vector3(pointX, pointY, pointZ));
        }
    }

    public void UndrawAimLine() {
        if (!line.enabled) return;

        DrawAimLine(Vector3.zero, 0f);

        line.enabled = false;
    }
}
