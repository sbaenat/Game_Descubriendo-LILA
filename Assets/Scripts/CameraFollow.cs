using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Movimiento")]
    public float smoothSpeed = 5f;
    public Vector3 offset;

    [Header("Límites del mapa")]
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    void LateUpdate()
    {
        if (target == null) return;

        // Posición deseada
        Vector3 desiredPosition = target.position + offset;

        // Limitar cámara a los bordes
        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        Vector3 clampedPosition = new Vector3(
            clampedX,
            clampedY,
            transform.position.z
        );

        // Movimiento suave
        transform.position = Vector3.Lerp(
            transform.position,
            clampedPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
