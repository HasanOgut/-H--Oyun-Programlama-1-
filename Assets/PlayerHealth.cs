using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Coroutine için gerekli

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;

    [Header("Yeniden Doğuş (Mucize) Ayarları")]
    [Range(0, 100)] public int revivalChance = 5; // Yüzde 5 ihtimal
    public Image revivalPanel; // Beyaz ekran paneli (Canvas'tan sürükle)
    public AudioClip wakeUpSound; // "Uyan" sesi
    public float flashSpeed = 2f; // Ekranın beyazlaşma hızı

    // Gerekli bileşenler
    private Animator anim;
    private bool isDead = false;

    [Header("Sesler")]
    public AudioClip hurtSound;
    public AudioClip deathSound;
    private AudioSource audioSource;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        // Başlangıçta beyaz panelin kapalı olduğundan emin ol
        if (revivalPanel != null)
        {
            revivalPanel.color = new Color(1, 1, 1, 0); 
            revivalPanel.gameObject.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth > 0 && hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        if (healthSlider != null) healthSlider.value = currentHealth;

        // Can 0'a düştü! Ölüm mü yoksa MUCİZE Mİ?
        if (currentHealth <= 0)
        {
            CheckForMiracle(); // Ölüm kontrolünü buraya taşıdık
        }
    }

    void CheckForMiracle()
    {
        // 0 ile 100 arasında rastgele sayı tut. Eğer sayı 5'ten küçükse (%5 ihtimal)
        int randomValue = Random.Range(0, 100);

        if (randomValue < revivalChance)
        {
            // MUCİZE GERÇEKLEŞTİ!
            StartCoroutine(PerformRevival());
        }
        else
        {
            // Maalesef şans gülmedi, normal ölüm.
            Die();
        }
    }

    IEnumerator PerformRevival()
    {
        // 1. Oyuncuyu kısa süreliğine ölümsüz yap (Hasar almasın diye)
        isDead = true; 

        // 2. Sesi Çal ("Wake up!")
        if (wakeUpSound != null) audioSource.PlayOneShot(wakeUpSound);

        // 3. Ekranı Beyazlat (Flash Effect)
        if (revivalPanel != null)
        {
            revivalPanel.gameObject.SetActive(true);
            // Alfa değerini artır (Beyazlat)
            for (float t = 0; t < 1; t += Time.deltaTime * flashSpeed)
            {
                revivalPanel.color = new Color(1, 1, 1, t);
                yield return null;
            }
            revivalPanel.color = new Color(1, 1, 1, 1);
            
            yield return new WaitForSeconds(0.2f); // Çok kısa bekle

            // Canı Yarıla (%50 canla geri dönsün)
            currentHealth = maxHealth;
            if (healthSlider != null) healthSlider.value = currentHealth;
            Debug.Log("MUCİZE! Oyuncu hayata döndü!");

            // Alfa değerini azalt (Normale dön)
            for (float t = 1; t > 0; t -= Time.deltaTime * (flashSpeed * 0.5f))
            {
                revivalPanel.color = new Color(1, 1, 1, t);
                yield return null;
            }
            revivalPanel.gameObject.SetActive(false);
        }
        else
        {
            // Panel yoksa direkt canı doldur
            currentHealth = maxHealth / 2;
        }

        // 4. Oyuncuyu tekrar aktif et
        isDead = false; 
        // Eğer yere düştüyse veya animasyon girdiyse "Idle"a çekebilirsin
        if(anim != null) anim.Play("PlayerIdle"); 
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Oyuncu ÖLDÜ!");

        if (anim != null) anim.SetTrigger("doDeath");
        if (deathSound != null) audioSource.PlayOneShot(deathSound);

        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerAttack>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        // Game Manager'a haber ver
        FindObjectOfType<GameManager>().GameOver();
    }
    
    // Heal fonksiyonun aynen kalabilir...
    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        if (healthSlider != null) healthSlider.value = currentHealth;
    }
}