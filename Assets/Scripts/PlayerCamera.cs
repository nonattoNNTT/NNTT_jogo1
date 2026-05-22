using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform target;

    public float followSpeed = 5f;
    public float zoomSpeed = 5f;

    public float idleSize = 3f;   // zoom quando parado
    public float moveSize = 5f;   // zoom quando andando

    private Camera cam;
    private Rigidbody2D rb;

    void Start()
    {
        cam = GetComponent<Camera>();
        rb = target.GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        //  1. Movimento da câmera (suave)
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, -10);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        //  2. Detecta se está andando
        float speed = rb.linearVelocity.magnitude;

        float targetSize = speed > 0.1f ? moveSize : idleSize;

        //  3. Zoom suave
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, zoomSpeed * Time.deltaTime);
    }
}