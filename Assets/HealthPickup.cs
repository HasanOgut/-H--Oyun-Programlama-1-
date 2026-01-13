using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 20; // Ne kadar can vereceği

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Dokunan şey "Player" mı?
        if (other.CompareTag("Player"))
        {
            // Player'ın can scriptini bul ve iyileştir
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
                Destroy(gameObject); // Can paketini yok et
            }
        }
    }
}