using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Hareket ve Saldırı Ayarları")]
    public float moveSpeed = 2f;
    public float detectionRange = 10f; // Görme mesafesi
    public float attackRange = 1.5f;   // Saldırı mesafesi
    public int attackDamage = 10;      // Vereceği hasar
    public float attackCooldown = 1.5f; // Saldırı hızı

    [Header("Sesler")]
    public AudioClip attackSound;
    public AudioClip idleSound; // Rastgele hırlama sesi
    private AudioSource audioSource;

    [Header("Hedef")]
    public Transform player;

    [Header("ÖNEMLİ: Yön Ayarı")]
    [Tooltip("Eğer karakterin resmi doğuştan SOLA bakıyorsa (Mage gibi) bunu işaretle. Sağa bakıyorsa (Zombi gibi) boş bırak.")]
    public bool spriteFacesLeft = false; 

    // Bileşenler
    private Rigidbody2D rb;
    private Animator anim;
    private PlayerHealth playerHealth;
    private float originalScaleX; // Karakterin orijinal boyutunu saklarız

    // Durum Değişkenleri
    private bool isChasing = false;
    private float lastAttackTime = -99f;
    private float idleSoundTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Karakterin orijinal boyutunu (şişmanlık/genişlik) kaydet
        originalScaleX = Mathf.Abs(transform.localScale.x);

        // Ses Kaynağı Ayarları
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1.0f; // 3D ses
            audioSource.maxDistance = 15f;
        }
        idleSoundTimer = Random.Range(3f, 7f);

        // Oyuncuyu Bul
        if (player == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
                playerHealth = playerObject.GetComponent<PlayerHealth>();
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        // --- RASTGELE SES ---
        idleSoundTimer -= Time.deltaTime;
        if (idleSoundTimer <= 0)
        {
            if (idleSound != null && audioSource != null)
                audioSource.PlayOneShot(idleSound);
            
            idleSoundTimer = Random.Range(5f, 10f);
        }

        // --- MESAFE KONTROLÜ ---
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Yönünü her zaman oyuncuya çevir (Saldırsa da kovalasa da)
        FlipTowardsPlayer();

        if (distanceToPlayer < attackRange)
        {
            // Saldırı Menzilinde
            if (Time.time > lastAttackTime + attackCooldown)
            {
                Attack();
            }
            else
            {
                // Saldırı bekleme süresindeyse dursun
                StopChasing();
            }
        }
        else if (distanceToPlayer < detectionRange)
        {
            // Görüş Menzilinde -> Takip Et
            ChasePlayer();
        }
        else
        {
            // Uzaktaysa -> Dur
            StopChasing();
        }
    }

    void ChasePlayer()
    {
        isChasing = true;
        if (anim != null) anim.SetBool("isRunning", true);

        // Oyuncunun yönüne doğru hareket et
        // (Yüz çevirme işlemini FlipTowardsPlayer fonksiyonu yapıyor, burası sadece iter)
        float direction = (player.position.x > transform.position.x) ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    void StopChasing()
    {
        isChasing = false;
        if (anim != null) anim.SetBool("isRunning", false);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void Attack()
    {
        lastAttackTime = Time.time;
        
        // Saldırırken dur
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (anim != null) anim.SetBool("isRunning", false);
        
        // Animasyon
        if (anim != null) anim.SetTrigger("doAttack");

        // Ses
        if (attackSound != null && audioSource != null)
            audioSource.PlayOneShot(attackSound);

        // Hasar Ver
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
        }
    }

    // --- EN ÖNEMLİ KISIM: YÖN ÇEVİRME ---
    void FlipTowardsPlayer()
    {
        // Oyuncu sağımızda mı?
        bool playerIsOnRight = player.position.x > transform.position.x;

        float direction = 1f;

        if (playerIsOnRight)
        {
            // Oyuncu SAĞDA
            // Eğer resim doğuştan SOLA bakıyorsa (Mage), sağa dönmesi için -1 ile çarparız.
            // Eğer resim doğuştan SAĞA bakıyorsa (Zombi), sağa dönmesi için 1 kalır.
            direction = spriteFacesLeft ? -1f : 1f;
        }
        else
        {
            // Oyuncu SOLDA
            // Mage (Sola bakan) -> 1 (Normal)
            // Zombi (Sağa bakan) -> -1 (Ters)
            direction = spriteFacesLeft ? 1f : -1f;
        }

        // Scale'i güncelle (Yönü değiştir)
        transform.localScale = new Vector3(originalScaleX * direction, transform.localScale.y, transform.localScale.z);
    }
}