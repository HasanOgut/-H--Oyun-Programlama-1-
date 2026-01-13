using UnityEngine;
using UnityEngine.Video;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    
    public int killValue = 1; // Düşman puanı

    [Header("Ganimet Ayarları")]
    public GameObject healthDropPrefab;
    public GameObject mechanicalPartPrefab;
    public float dropChance = 1.0f;
    public float partDropChance = 1.0f;

    [Header("Efektler")]
    public GameObject bloodEffectPrefab;
    public UnityEngine.UI.Slider healthSlider;

    [Header("Video Ayarları")]
    public VideoClip deathVideo;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        // 1. Önce Efektler ve Ganimetler
        if (bloodEffectPrefab != null)
            Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);

        if (Random.value <= dropChance && healthDropPrefab != null)
            Instantiate(healthDropPrefab, transform.position, Quaternion.identity);

        if (Random.value <= partDropChance && mechanicalPartPrefab != null)
            Instantiate(mechanicalPartPrefab, transform.position, Quaternion.identity);

        // --- DÜZELTİLEN KISIM BURASI ---
        // Hatalı olan ve boş parametre gönderen "AddKill()" bloğunu sildik.
        // Aşağıdaki kod oyuncuyu bulur ve doğru şekilde puanı (killValue) ekler.
        
        // FindObjectOfType yerine daha yeni olan FindFirstObjectByType kullanıldı (Sarı uyarıyı çözer)
        PlayerInventory playerInv = FindFirstObjectByType<PlayerInventory>(); 
        if (playerInv != null)
        {
            playerInv.AddKill(killValue); // Burası 'amount' hatasını çözer.
        }
        // --------------------------------

        // 2. Video Varsa Oynat (Yoksa Direkt Öl)
        if (deathVideo != null)
        {
            // Sarı uyarıyı çözmek için FindFirstObjectByType kullandık
            BossCinematic cinematicMachine = FindFirstObjectByType<BossCinematic>();
            if (cinematicMachine != null)
            {
                cinematicMachine.PlayCinematic(deathVideo, gameObject);
                return; 
            }
        }

        Destroy(gameObject);
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }
}