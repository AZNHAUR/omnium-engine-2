using UnityEngine;

public class EnemyInputComponent : IInputComponent
{
    private Transform enemy;
    private Transform target;

    public EnemyInputComponent(Transform enemy, Transform target)
    {
        this.enemy = enemy;
        this.target = target;
    }

    public Vector3 GetMoveDirection()
    {
        Vector3 dir = target.position - enemy.position;
        dir.y = 0;
        return dir.normalized;
    }
}