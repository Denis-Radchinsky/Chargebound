using System.Collections.Generic;
using UnityEngine;

public class ConveyorPlatformMechanismScript : MonoBehaviour
{
    [SerializeField] private MechanismBaseScript mechanism;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    [Header("Movement")]
    [SerializeField] private Transform[] pathPoints;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float pointReachDistance = 0.05f;
    [SerializeField] private bool loop = true;
    [SerializeField] private float topContactTolerance = 0.08f;

    [Header("Audio")]
    [SerializeField] private AudioClip movementLoopClip;
    [SerializeField] private AudioSource movementLoopSource;
    [SerializeField, Range(0f, 1f)] private float movementLoopVolume = 1f;

    private readonly HashSet<Rigidbody2D> riders = new HashSet<Rigidbody2D>();
    private Rigidbody2D platformRigidbody;
    private Collider2D platformCollider;
    private Vector2 startPoint;
    private int targetPointIndex;
    private int direction = 1;

    public Vector2 CurrentVelocity { get; private set; }

    private void Awake()
    {
        if (mechanism == null)
        {
            mechanism = GetComponent<MechanismBaseScript>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        platformRigidbody = GetComponent<Rigidbody2D>();
        platformCollider = GetComponent<Collider2D>();
        startPoint = transform.position;
        targetPointIndex = pathPoints != null && pathPoints.Length > 0 ? 1 : 0;
    }

    private void OnEnable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged += UpdateSprite;
        }
    }

    private void OnDisable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged -= UpdateSprite;
        }

        StopMovementLoop();
    }

    private void Start()
    {
        if (mechanism != null)
        {
            UpdateSprite(mechanism.IsOn);
        }
    }

    private void FixedUpdate()
    {
        if (mechanism == null || !mechanism.IsOn || pathPoints == null || pathPoints.Length == 0)
        {
            CurrentVelocity = Vector2.zero;
            StopMovementLoop();
            return;
        }

        Vector2 current = GetPosition();
        Vector2 target = GetTargetPoint();
        Vector2 next = Vector2.MoveTowards(current, target, moveSpeed * Time.fixedDeltaTime);
        Vector2 delta = next - current;
        CurrentVelocity = delta / Time.fixedDeltaTime;

        MovePlatform(next);
        MoveRiders(delta);
        UpdateMovementLoop(delta.sqrMagnitude > Mathf.Epsilon);

        if (Vector2.Distance(next, target) <= pointReachDistance)
        {
            SelectNextTarget();
        }
    }

    private Vector2 GetTargetPoint()
    {
        if (targetPointIndex == 0)
        {
            return startPoint;
        }

        Transform point = pathPoints[targetPointIndex - 1];
        return point != null ? (Vector2)point.position : startPoint;
    }

    private Vector2 GetPosition()
    {
        return platformRigidbody != null ? platformRigidbody.position : (Vector2)transform.position;
    }

    private void MovePlatform(Vector2 position)
    {
        if (platformRigidbody != null)
        {
            platformRigidbody.MovePosition(position);
        }
        else
        {
            transform.position = position;
        }
    }

    private void MoveRiders(Vector2 delta)
    {
        if (delta.sqrMagnitude <= Mathf.Epsilon)
        {
            return;
        }

        foreach (Rigidbody2D rider in riders)
        {
            if (rider != null)
            {
                if (rider.GetComponent<PlayerMovementScript>() != null)
                {
                    continue;
                }

                rider.MovePosition(rider.position + delta);
            }
        }
    }

    private void SelectNextTarget()
    {
        if (loop)
        {
            targetPointIndex = (targetPointIndex + 1) % (pathPoints.Length + 1);
            return;
        }

        if (targetPointIndex == pathPoints.Length)
        {
            direction = -1;
        }
        else if (targetPointIndex == 0)
        {
            direction = 1;
        }

        targetPointIndex += direction;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateRiderState(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateRiderState(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody != null)
        {
            riders.Remove(collision.rigidbody);
        }
    }

    private void UpdateRiderState(Collision2D collision)
    {
        Rigidbody2D rider = collision.rigidbody;
        if (rider == null || rider == platformRigidbody)
        {
            return;
        }

        if (IsRiderOnTop(rider))
        {
            riders.Add(rider);
        }
        else
        {
            riders.Remove(rider);
        }
    }

    private bool IsRiderOnTop(Rigidbody2D rider)
    {
        if (platformCollider == null)
        {
            return true;
        }

        Collider2D riderCollider = rider.GetComponent<Collider2D>();
        if (riderCollider == null)
        {
            return false;
        }

        float platformTop = platformCollider.bounds.max.y;
        float riderBottom = riderCollider.bounds.min.y;
        return riderBottom >= platformTop - topContactTolerance;
    }

    private void UpdateSprite(bool isOn)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        Sprite nextSprite = isOn ? onSprite : offSprite;
        if (nextSprite != null)
        {
            spriteRenderer.sprite = nextSprite;
        }
    }

    private void UpdateMovementLoop(bool shouldPlay)
    {
        if (!shouldPlay)
        {
            StopMovementLoop();
            return;
        }

        EnsureMovementLoopSource();
        if (movementLoopSource == null || movementLoopClip == null)
        {
            return;
        }

        if (!movementLoopSource.isPlaying)
        {
            movementLoopSource.Play();
        }
    }

    private void EnsureMovementLoopSource()
    {
        if (movementLoopClip == null)
        {
            return;
        }

        if (movementLoopSource == null)
        {
            movementLoopSource = gameObject.AddComponent<AudioSource>();
        }

        if (GameAudioManagerScript.Instance != null)
        {
            GameAudioManagerScript.Instance.ConfigureSfxAudioSource(movementLoopSource);
        }

        movementLoopSource.clip = movementLoopClip;
        movementLoopSource.loop = true;
        movementLoopSource.volume = movementLoopVolume;
    }

    private void StopMovementLoop()
    {
        if (movementLoopSource != null && movementLoopSource.isPlaying)
        {
            movementLoopSource.Stop();
        }
    }
}
