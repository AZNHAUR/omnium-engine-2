using UnityEngine;

public class PlayerCharacter : Character
{

    public override void Initialize() 
    {
        base.Initialize();

        inputComponent = new PlayerInputComponent();

        HealthComponent = new ImmortalHealthComponent();
    }

    protected override void Update()
    {
        if(HealthComponent.Health <= 0) 
            return;

        Vector3 direction = inputComponent.GetMoveDirection();

        MovementComponent.Move(direction);
        MovementComponent.Rotation(direction);
}
}
