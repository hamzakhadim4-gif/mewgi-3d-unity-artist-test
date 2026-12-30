using UnityEngine;

public class SimpleFreeCamera : MonoBehaviour
{
    public float moveSpeed = 35f;
    public float fastMultiplier = 2.5f;
    public float lookSpeed = 3f;

    [Header("Fixed Angle")]
    public bool lockRotation = true;
    public bool useCurrentRotationOnStart = true;
    public Vector3 fixedEulerAngles = new Vector3(25f, 0f, 0f);

    [Header("Fixed Height")]
    public bool lockHeight = true;
    public float fixedY = 51.7f;

    [Header("Map Bounds (World Space)")]
    public bool clampToBounds = true;
    public Vector2 xLimits = new Vector2(7.6f, 192f);
    public Vector2 zLimits = new Vector2(-175.9f, 182.1f);
    public float edgePadding = 12f;

    float yaw;
    float pitch;

    void Start()
    {
        if (lockRotation && useCurrentRotationOnStart)
            fixedEulerAngles = transform.eulerAngles;

        if (lockRotation)
            transform.rotation = Quaternion.Euler(fixedEulerAngles);

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        if (lockHeight)
            fixedY = transform.position.y;
    }

    void Update()
    {
        float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? fastMultiplier : 1f);

        Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 right = new Vector3(transform.right.x, 0f, transform.right.z).normalized;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 move = (right * h + forward * v) * speed;

        transform.position += move * Time.deltaTime;

        if (!lockRotation && Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * lookSpeed;
            pitch -= Input.GetAxis("Mouse Y") * lookSpeed;
            pitch = Mathf.Clamp(pitch, -80f, 85f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }

    void LateUpdate()
    {
        Vector3 p = transform.position;

        if (lockHeight)
            p.y = fixedY;

        if (clampToBounds)
        {
            float minX = Mathf.Min(xLimits.x, xLimits.y) + edgePadding;
            float maxX = Mathf.Max(xLimits.x, xLimits.y) - edgePadding;
            float minZ = Mathf.Min(zLimits.x, zLimits.y) + edgePadding;
            float maxZ = Mathf.Max(zLimits.x, zLimits.y) - edgePadding;

            p.x = Mathf.Clamp(p.x, minX, maxX);
            p.z = Mathf.Clamp(p.z, minZ, maxZ);
        }

        transform.position = p;

        if (lockRotation)
            transform.rotation = Quaternion.Euler(fixedEulerAngles);
    }

    void OnDrawGizmosSelected()
    {
        float y = Application.isPlaying ? fixedY : transform.position.y;
        Vector3 center = new Vector3(
            (xLimits.x + xLimits.y) * 0.5f,
            y,
            (zLimits.x + zLimits.y) * 0.5f
        );
        Vector3 size = new Vector3(
            Mathf.Abs(xLimits.y - xLimits.x),
            2f,
            Mathf.Abs(zLimits.y - zLimits.x)
        );

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, size);
    }
}
