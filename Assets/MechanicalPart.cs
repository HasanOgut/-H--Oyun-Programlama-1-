using UnityEngine;

public class MechanicalPart : MonoBehaviour
{
    // Parçanın karaktere doğru gitme hızı (Opsiyonel mıknatıs efekti)
    public float moveSpeed = 5f;
    private Transform playerTransform;

    void Update()
    {
        // İstersen buraya mıknatıs kodu ekleyebiliriz ama şimdilik boş kalsın.
        // Parçanın kendi etrafında dönmesi hoş durur:
        transform.Rotate(Vector3.forward * 90 * Time.deltaTime);
    }

    // --- ÖNEMLİ KISIM: OnTriggerEnter2D Kullanıyoruz ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Çarpan şey Oyuncu mu?
        if (other.CompareTag("Player"))
        {
            // Oyuncunun envanterine ulaş
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            
            if (inventory != null)
            {
                // Parçayı topla
                inventory.CollectPart(); // Bu fonksiyonu Inventory scriptinde yazmıştık
                
                // Parçayı sahneden sil
                Destroy(gameObject, 0.05f);
            }
        }
    }
}