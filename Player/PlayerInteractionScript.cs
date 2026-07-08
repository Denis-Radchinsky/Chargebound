using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    bool CanInteract(PlayerInteractionScript player);
    void Interact(PlayerInteractionScript player);
}

public class PlayerInteractionScript : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactDistance = 0.8f;
    [SerializeField] private float interactRadius = 0.25f;
    [SerializeField] private float interactHeight = 0.9f;
    [SerializeField] private LayerMask interactLayer;

    [Header("Drop")]
    [SerializeField] private LayerMask blockedDropLayer;

    [Header("Carrying")]
    [SerializeField] private Vector2 holdOffset = new Vector2(0.55f, 0.15f);
    [SerializeField] private SpriteRenderer spriteRenderer;

    private CrateScript heldCrate;
    private PlayerMovementScript movement;
    private readonly Collider2D[] interactHits = new Collider2D[8];

    public bool HasHeldCrate => heldCrate != null;

    private void Awake()
    {
        movement = GetComponent<PlayerMovementScript>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            Interact();
        }
    }

    private void LateUpdate()
    {
        if (heldCrate != null)
        {
            heldCrate.MoveWhileHeld(GetHoldPosition());
        }
    }

    public Vector2 GetFacingDirection()
    {
        return spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
    }

    public Vector3 GetHoldPosition()
    {
        Vector2 facing = GetFacingDirection();
        return transform.position + new Vector3(Mathf.Abs(holdOffset.x) * facing.x, holdOffset.y, 0f);
    }

    public bool TryPickUpCrate(CrateScript crate)
    {
        if (heldCrate != null || crate == null)
        {
            return false;
        }

        heldCrate = crate;
        movement?.NotifyCratePickupSuppressJumpSpam();
        return true;
    }

    public void DropHeldCrate()
    {
        if (heldCrate == null)
        {
            return;
        }

        CrateScript crate = heldCrate;
        if (!crate.CanDrop(blockedDropLayer))
        {
            return;
        }

        heldCrate = null;
        movement?.NotifyCratePickupSuppressJumpSpam();
        crate.Drop();
    }

    private void Interact()
    {
        if (heldCrate != null)
        {
            DropHeldCrate();
            return;
        }

        IInteractable interactable = FindInteractableInFront();
        if (interactable != null && interactable.CanInteract(this))
        {
            interactable.Interact(this);
        }
    }

    private IInteractable FindInteractableInFront()
    {
        Vector2 center = GetInteractionCenter();
        Vector2 size = GetInteractionSize();
        int count = Physics2D.OverlapBoxNonAlloc(center, size, 0f, interactHits, interactLayer);

        for (int i = 0; i < count; i++)
        {
            IInteractable interactable = interactHits[i].GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                return interactable;
            }
        }

        return null;
    }

    private Vector2 GetInteractionCenter()
    {
        return (Vector2)transform.position + GetFacingDirection() * interactDistance;
    }

    private Vector2 GetInteractionSize()
    {
        return new Vector2(interactRadius * 2f, interactHeight);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(GetInteractionCenter(), GetInteractionSize());
        Gizmos.DrawLine(transform.position, GetInteractionCenter());
    }
}
