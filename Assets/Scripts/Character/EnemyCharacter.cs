using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField]
    private Character characterTarget;

    [SerializeField]
    private AiState aiState;

    public float chaseRange = 10f;

    public override void Initialize()
    {
        base.Initialize();

        inputComponent = new EnemyInputComponent(transform, characterTarget.transform);

        HealthComponent = new HealthComponent();
    }

    protected override void Update()
    {
        if (HealthComponent.Health <= 0)
            return;

        float distance = Vector3.Distance(transform.position, characterTarget.transform.position);

        switch (aiState)
        {
            case AiState.Idle:

                if (distance <= chaseRange)
                    aiState = AiState.MoveToTarget;

                return;

            case AiState.MoveToTarget:

                Vector3 moveDir = inputComponent.GetMoveDirection();

                MovementComponent.Move(moveDir);
                MovementComponent.Rotation(moveDir);

                if (distance <= AttackComponent.AttackRange)
                {
                    aiState = AiState.Attack;
                    return;
                }

                return;

            case AiState.Attack:

                if (distance > AttackComponent.AttackRange)
                {
                    aiState = AiState.MoveToTarget;
                    return;
                }

                MovementComponent.Move(Vector3.zero);

                Vector3 attackDirection = characterTarget.transform.position - transform.position;
                attackDirection.y = 0; // чтобы не крутился вверх/вниз
                MovementComponent.Rotation(attackDirection);

                AttackComponent.MakeDamage(characterTarget);

                Debug.Log("im attacking you!");

                return;
        }
    }
}
