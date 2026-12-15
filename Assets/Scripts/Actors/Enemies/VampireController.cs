using UnityEngine;

public class VampireController : EnemyController
{
    protected override void Update()
    {
        base.Update();

        KeepDistance keepDistance = movement as KeepDistance;
        if (keepDistance != null && target != null) {
            if (distanceToTarget > keepDistance.minDistance &&
                distanceToTarget <= keepDistance.maxDistance) {
                attack.StartAttack(dirToTarget);
            }
        }
    }
}
