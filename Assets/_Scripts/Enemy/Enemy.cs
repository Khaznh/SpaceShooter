using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int health = 1;

    private void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("PlayerBullet"))
        {
            TakeDamage(1);
            Destroy(col.gameObject);
        }
    }
}
