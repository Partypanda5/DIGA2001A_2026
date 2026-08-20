using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public int damage;

    public void TakeDamage(int monsterDamage) 
    {
        health -= monsterDamage;
    }
}
