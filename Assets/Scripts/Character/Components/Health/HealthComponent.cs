using UnityEngine;

public class HealthComponent : IHealthComponent
{
    private float health = 25;
    private float maxhealth = 100;

    public float Health 
    {
        get
        {
            return health;
        }
        private set
        {
            health = Mathf.Clamp(value, 0, MaxHealth);
            if (health == 0)
                SetDeath();
        }
    }

    public float MaxHealth => maxhealth;


    public void SetDamage(float damage)
    {
        throw new System.NotImplementedException();
    }

    private void SetDeath()
    {
        Debug.LogError("HealthComponent.SetDeath called");
    }

}
