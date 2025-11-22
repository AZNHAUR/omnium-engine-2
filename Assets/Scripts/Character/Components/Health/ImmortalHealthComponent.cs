using UnityEngine;

public class ImmortalHealthComponent : IHealthComponent
{
    public float Health => 100;
    public float MaxHealth => 100;

    public void SetDamage(float damage)
    {
        Debug.Log("you stupid bro");
    }
}
