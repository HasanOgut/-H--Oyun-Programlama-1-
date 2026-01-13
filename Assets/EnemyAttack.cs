using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    // Zombinin ne kadar hasar vereceğini Unity'den ayarlayacağız
    public int attackDamage = 10;
    
    // Zombinin collider'ı başka bir collider'a DOKUNDUĞU AN çalışır
    // (Trigger değil, katı çarpışma)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Çarptığımız objenin etiketi "Player" mı?
        if (collision.gameObject.CompareTag("Player"))
        {
            // Oyuncunun "PlayerHealth" scriptini bul
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

            // Eğer script bulunduysa (yani çarptığımız şey gerçekten oyuncuysa)
            if (playerHealth != null)
            {
                // Oyuncuya hasar ver
                playerHealth.TakeDamage(attackDamage);
            }
        }
    }
}