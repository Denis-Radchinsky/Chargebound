using UnityEngine;

public class EnergyJumpAbilityScript : MonoBehaviour, IPlayerAbility
{
    [SerializeField] private int chargeCost = 2;
    [SerializeField] private float jumpVelocity = 18f;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private PlayerMovementScript movement;

    [Header("Audio")]
    [SerializeField] private AudioClip energyJumpClip;

    public int ChargeCost => chargeCost;

    private void Awake()
    {
        if (playerRigidbody == null)
        {
            playerRigidbody = GetComponent<Rigidbody2D>();
        }

        if (movement == null)
        {
            movement = GetComponent<PlayerMovementScript>();
        }
    }

    public bool CanUseAbility()
    {
        return playerRigidbody != null;
    }

    public void UseAbility()
    {
        if (playerRigidbody == null)
        {
            return;
        }

        movement?.CancelBufferedJump();
        Vector2 velocity = playerRigidbody.linearVelocity;
        velocity.y = jumpVelocity;
        playerRigidbody.linearVelocity = velocity;
        GameAudioManagerScript.Instance?.PlaySfxClip(energyJumpClip);
    }
}
