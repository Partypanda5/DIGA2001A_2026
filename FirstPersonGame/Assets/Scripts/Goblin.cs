using UnityEngine;

public class Goblin : Enemy
{
    public void GoblinSneaks() 
    {
        Debug.Log("Goblin sneaky sneak");
    }

    private void OnCollisionEnter(Collision collision)
    {
        TakeDamage(2);
        Debug.Log(health);
    }
}
