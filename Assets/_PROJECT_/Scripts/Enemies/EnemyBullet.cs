using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float _damage = 1f;

    public void SetDamage(float damageAmount)
    {
        _damage = damageAmount;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if(playerHealth != null)
            {
                playerHealth.TakeDamage(_damage);
            }

            Destroy(gameObject);
        }
    }
}