using UnityEngine;

public class CamaraSigue : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;

    [Header("Configuración")]
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    void LateUpdate()
    {
        if (target == null) return;

        float desiredX = target.position.x + offset.x;
        float smoothedX = Mathf.Lerp(transform.position.x, desiredX, smoothSpeed);

        transform.position = new Vector3(
            smoothedX,
            transform.position.y,
            transform.position.z
        );
    }
}