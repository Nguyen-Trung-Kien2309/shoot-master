using UnityEngine;

public class CameraFollow : Singleton<CameraFollow>
{
    [Header("TARGET")]
    public Transform target;

    [Header("LIMITS")]
    public Transform top;
    public Transform right;
    public Transform bottom;
    public Transform left;

    [Header("SETTINGS")]
    public float smoothTime = 0.2f;

    private Vector3 velocity = Vector3.zero;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(target.position.x, target.position.y, transform.position.z);

        Vector3 smoothPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * Screen.width / Screen.height;

        float minX = left.position.x + horzExtent;
        float maxX = right.position.x - horzExtent;
        float minY = bottom.position.y + vertExtent;
        float maxY = top.position.y - vertExtent;

        smoothPosition.x = Mathf.Clamp(smoothPosition.x, minX, maxX);
        smoothPosition.y = Mathf.Clamp(smoothPosition.y, minY, maxY);

        transform.position = smoothPosition;
    }
    public void SetCameraLimits(Transform top, Transform right, Transform bottom, Transform left)
    {
        this.top = top;
        this.right = right;
        this.bottom = bottom;
        this.left = left;
    }

}
