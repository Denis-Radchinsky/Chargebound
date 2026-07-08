using UnityEngine;

public class ImpulseAbilityScript : MonoBehaviour, IPlayerAbility
{
    [SerializeField] private int chargeCost = 1;
    [SerializeField] private float radius = 2.5f;
    [SerializeField] private float robotDisableSeconds = 5f;
    [SerializeField] private LayerMask robotLayer;
    [SerializeField] private LayerMask coilLayer;

    [Header("Audio")]
    [SerializeField] private AudioClip impulseClip;

    public int ChargeCost => chargeCost;

    public bool CanUseAbility()
    {
        return true;
    }

    public void UseAbility()
    {
        DisableRobots();
        ActivateCoils();
        GameAudioManagerScript.Instance?.PlaySfxClip(impulseClip);
    }

    private void DisableRobots()
    {
        RobotHealthScript[] robots = FindObjectsByType<RobotHealthScript>();
        foreach (RobotHealthScript robot in robots)
        {
            if (robot != null && !robot.IsDead &&
                Vector2.Distance(transform.position, robot.transform.position) <= radius)
            {
                robot.DisableTemporarily(robotDisableSeconds);
            }
        }
    }

    private void ActivateCoils()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius, coilLayer);
        foreach (Collider2D hit in hits)
        {
            CoilTriggerScript coil = hit.GetComponentInParent<CoilTriggerScript>();
            if (coil != null)
            {
                coil.ActivateByImpulse();
            }
        }
    }
}
