using UnityEngine;

public class PlayerCameraFollowScript : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;
    [SerializeField] private bool enableTargetRigidbodyInterpolation = true;

    private Vector3 velocity;

    private void Awake()
    {
        if (target == null)
        {
            PlayerMovementScript player = FindAnyObjectByType<PlayerMovementScript>();
            if (player != null)
            {
                target = player.transform;
            }
        }

        EnableTargetInterpolation();
    }

    private void Start()
    {
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;
        if (!followX)
        {
            desiredPosition.x = transform.position.x;
        }

        if (!followY)
        {
            desiredPosition.y = transform.position.y;
        }

        desiredPosition.z = offset.z;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }

    public void SetFollowTarget(Transform newTarget, bool snapNow = true)
    {
        target = newTarget;
        EnableTargetInterpolation();

        if (snapNow)
        {
            SnapToTarget();
        }
    }

    public void SnapToTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position + offset;
        if (!followX)
        {
            targetPosition.x = transform.position.x;
        }

        if (!followY)
        {
            targetPosition.y = transform.position.y;
        }

        targetPosition.z = offset.z;
        transform.position = targetPosition;
        velocity = Vector3.zero;
    }

    private void EnableTargetInterpolation()
    {
        if (!enableTargetRigidbodyInterpolation || target == null)
        {
            return;
        }

        Rigidbody2D targetRigidbody = target.GetComponent<Rigidbody2D>();
        if (targetRigidbody != null)
        {
            targetRigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }
}
