using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    // Kılıcın ne kadar hasar vereceği
    public int damageAmount = 250;

    // Bu fonksiyon, bu script'in eklendiği objenin (SwordHitbox) 
    // "Is Trigger" işaretli collider'ına başka bir collider GİRDİĞİ AN çalışır.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Çarptığımız objenin "EnemyHealth" adında bir script'i var mı diye kontrol et
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        // Eğer varsa (yani 'other' bir düşmansa)...
        if (enemy != null)
        {
            // O düşmanın TakeDamage fonksiyonunu çağır ve hasar ver
            enemy.TakeDamage(damageAmount);
        }
    }
}