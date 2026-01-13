using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Piyon Düşmanlar")]
    public GameObject zombiePrefab;   // Zombi
    public GameObject monsterPrefab;  // Canavar

    [Header("Zamanlama")]
    public float spawnInterval = 1.0f; // İSTEĞİN: Saniyede bir doğsun

    [Header("Mesafe Ayarları")]
    public float minSpawnDistance = 5f;  // En Yakın: Dibinde doğma mesafesi
    public float maxSpawnDistance = 30f; // En Uzak: Ekran dışı doğma mesafesi
    public float spawnY = -0.78f;        // Zemin yüksekliği

    private float timer;
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f; 
        }
    }

    void SpawnEnemy()
    {
        // 1. YÖN: %50 ihtimalle Sağ (1), %50 ihtimalle Sol (-1)
        float direction = (Random.value > 0.5f) ? 1f : -1f;
        
        // 2. MESAFE: Min ve Max arasında rastgele bir sayı seç
        // Örnek: Bazen 6. metrede (yakın), bazen 25. metrede (uzak) doğacak.
        float randomDistance = Random.Range(minSpawnDistance, maxSpawnDistance);

        // Pozisyonu hesapla (Kamera X + (Mesafe * Yön))
        float spawnX = cam.position.x + (randomDistance * direction);
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        // 3. TÜR: %50 ihtimalle Zombi, %50 ihtimalle Canavar
        GameObject enemyToSpawn;
        if (monsterPrefab != null && Random.value > 0.5f)
            enemyToSpawn = monsterPrefab;
        else
            enemyToSpawn = zombiePrefab;

        Instantiate(enemyToSpawn, spawnPos, Quaternion.identity);
    }
}