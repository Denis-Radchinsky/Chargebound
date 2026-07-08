using UnityEngine;

public class DischargeAbilityScript : MonoBehaviour, IPlayerAbility
{
    [SerializeField] private int chargeCost = 3;
    [SerializeField] private float radius = 2f;
    [SerializeField] private LayerMask robotLayer;

    [Header("Audio")]
    [SerializeField] private AudioClip dischargeClip;

    public int ChargeCost => chargeCost;

    public bool CanUseAbility()
    {
        return FindDisabledRobot() != null;
    }

    public void UseAbility()
    {
        RobotHealthScript robot = FindDisabledRobot();
        if (robot != null)
        {
            robot.ReviveFullHealth();
            GameAudioManagerScript.Instance?.PlaySfxClip(dischargeClip);
        }
    }

    private RobotHealthScript FindDisabledRobot()
    {
        RobotHealthScript[] robots = FindObjectsByType<RobotHealthScript>();
        foreach (RobotHealthScript robot in robots)
        {
            if (robot != null && robot.IsDisabled &&
                Vector2.Distance(transform.position, robot.transform.position) <= radius)
            {
                return robot;
            }
        }

        return null;
    }
}
