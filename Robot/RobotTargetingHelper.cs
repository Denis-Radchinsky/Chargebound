using UnityEngine;

/// <summary>
/// Active projectors are on the Player layer but do not have PlayerChargeSystemScript.
/// Robots that search for "the player" must check ProjectorMechanismScript explicitly and prioritize it.
/// </summary>
public static class RobotTargetingHelper
{
    public static Vector2 GetProjectorAimPoint(ProjectorMechanismScript projector)
    {
        if (projector == null)
        {
            return Vector2.zero;
        }

        Collider2D col = projector.GetComponentInChildren<Collider2D>();
        if (col != null && col.enabled)
        {
            return col.bounds.center;
        }

        return projector.transform.position;
    }

    public static bool HasClearLine(
        Vector2 origin,
        Vector2 targetPosition,
        Transform targetRoot,
        Transform self,
        LayerMask obstacleLayer)
    {
        if (obstacleLayer.value == 0)
        {
            return true;
        }

        RaycastHit2D[] hits = Physics2D.LinecastAll(origin, targetPosition, obstacleLayer);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
            {
                continue;
            }

            Transform hitTransform = hit.collider.transform;
            if (hitTransform.IsChildOf(self) || (targetRoot != null && hitTransform.IsChildOf(targetRoot)))
            {
                continue;
            }

            return false;
        }

        return true;
    }

    /// <summary>
    /// Closest active projector in range with unobstructed line (obstacle layer only).
    /// </summary>
    public static Transform FindBestActiveProjectorInRange(
        Vector2 origin,
        float detectionRadius,
        LayerMask obstacleLayer,
        Transform self)
    {
        ProjectorMechanismScript[] projectors =
            UnityEngine.Object.FindObjectsByType<ProjectorMechanismScript>();

        Transform best = null;
        float bestDistSq = float.MaxValue;
        float radiusSq = detectionRadius * detectionRadius;

        foreach (ProjectorMechanismScript projector in projectors)
        {
            if (projector == null || !projector.IsActiveTarget)
            {
                continue;
            }

            Vector2 aimPoint = GetProjectorAimPoint(projector);
            float distSq = (origin - aimPoint).sqrMagnitude;
            if (distSq > radiusSq)
            {
                continue;
            }

            if (!HasClearLine(origin, aimPoint, projector.transform, self, obstacleLayer))
            {
                continue;
            }

            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                best = projector.transform;
            }
        }

        return best;
    }
}
