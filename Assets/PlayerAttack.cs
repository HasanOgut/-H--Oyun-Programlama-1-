using System.Collections.Generic; // Listeleri kullanmak için gerekli
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Saldırı Ayarları")]
    public Transform attackPoint;     // Vuruşun merkezi
    public float attackRange = 0.8f;  // Vuruşun yarıçapı
    public LayerMask enemyLayers;     // Hangi katmanlara (Enemy) vurabiliriz

    [Header("Hasar ve Güçlenme")]
    public int baseDamage = 10;       // Başlangıç hasarı
    public int damagePerKill = 2;     // Her öldürülen düşman başına eklenecek hasar

    [Header("Zamanlama")]
    public float attackDuration = 1.0f; // Saldırının ne kadar süreceği

    [Header("Sesler")]
    public AudioClip attackSound;     // Kılıç savurma sesi
    private AudioSource audioSource;

    // Bileşenler
    private Animator anim;

    // Durum Değişkenleri
    private float attackTimer;
    private bool isAttacking;
    
    // Bu vuruşta hasar alan düşmanları takip eden liste
    private List<Collider2D> hitEnemiesThisSwing;

    void Start()
    {
        anim = GetComponent<Animator>();
        isAttacking = false;
        attackTimer = 0f;
        
        // Listeyi başlat
        hitEnemiesThisSwing = new List<Collider2D>();

        // AudioSource'u al veya yoksa ekle
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // ----- SALDIRI BAŞLATMA -----
        if (Input.GetKeyDown(KeyCode.W) && !isAttacking)
        {
            Attack();
        }

        // ----- SALDIRI SÜRECİ -----
        if (isAttacking)
        {
            // HATA ALDIĞIN KISIM BURASIYDI:
            // Artık aşağıda bu fonksiyon tanımlı olduğu için hata vermeyecek.
            PerformAttackDamage();

            // Zamanlayıcıyı geriye say
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                isAttacking = false; // Süre bitti, saldırı bitti
            }
        }
    }

    void Attack()
    {
        isAttacking = true;
        attackTimer = attackDuration; 

        // Yeni bir saldırı başladığı için "vurulanlar listesini" temizle
        hitEnemiesThisSwing.Clear();

        // Sesi çal
        if (attackSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
        
        // Animasyonu tetikle
        if(anim != null)
        {
            anim.SetTrigger("doAttack");
        }
    }

    // --- İŞTE EKSİK OLAN FONKSİYON BUYDU ---
    void PerformAttackDamage()
    {
        // 1. Güncel Hasarı Hesapla
        int currentDamage = baseDamage;
        
        PlayerInventory inventory = GetComponent<PlayerInventory>();
        if (inventory == null) inventory = GetComponentInParent<PlayerInventory>();
        
        if (inventory != null)
        {
            currentDamage += inventory.killCount * damagePerKill;
        }
        
        // 2. Alanı Tara
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // 3. Vurulanları Kontrol Et
        foreach(Collider2D enemy in hitEnemies)
        {
            // Eğer bu düşmana BU SALDIRIDA daha önce vurmadıysak...
            if (!hitEnemiesThisSwing.Contains(enemy))
            {
                EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
                if(enemyHealth != null)
                {
                    // Hasarı ver
                    enemyHealth.TakeDamage(currentDamage);
                    Debug.Log(enemy.name + " hasar aldı! Vurulan Hasar: " + currentDamage);
                }

                // Düşmanı listeye ekle (Bu savuruşta bir daha hasar almasın)
                hitEnemiesThisSwing.Add(enemy);
            }
        }
    }

    // Editörde saldırı menzilini kırmızı çizgiyle görmek için
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}