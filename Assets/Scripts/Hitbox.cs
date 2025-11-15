
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public bool isPlayer;
    public int damage;

    void OnTriggerEnter(Collider other)
    {
        if (isPlayer)
        {
            if (other.CompareTag("Enemy"))
            {
                other.GetComponent<EnemyAI>().TakeDamage(damage);
            }
        }
        else
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<PlayerController>().TakeDamage(damage);
            }
        }
    }
}
