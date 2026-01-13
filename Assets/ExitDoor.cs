using UnityEngine;
using UnityEngine.SceneManagement; // Sahne değişimi için şart

public class ExitDoor : MonoBehaviour
{
    [Header("Görseller")]
    public Sprite lockedSprite; 
    public Sprite openSprite;   

    [Header("UI Ayarları")]
    public GameObject winPanel; // Eskiden Text'ti, şimdi Panel oldu!

    [Header("Ayarlar")]
    public int requiredParts = 100;

    private SpriteRenderer spriteRenderer;
    private bool isOpen = false;
    private PlayerInventory playerInventory;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (lockedSprite != null) spriteRenderer.sprite = lockedSprite;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) playerInventory = player.GetComponent<PlayerInventory>();

        // GÜVENLİ KOD: Eğer panel bağlıysa kapat, bağlı değilse hata verme
        if(winPanel != null) 
        {
            winPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("WinPanel bağlı değil! Ama oyun çökmesin diye devam ediyorum.");
        }
    }

    void Update()
    {
        if (isOpen || playerInventory == null) return;

        if (playerInventory.currentParts >= requiredParts) 
        {
            UnlockDoor();
        }
    }

    void UnlockDoor()
    {
        isOpen = true;
        if (openSprite != null) spriteRenderer.sprite = openSprite;
        Debug.Log("KAPI AÇILDI!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isOpen)
        {
            GameWin();
        }
    }

    void GameWin()
    {
        
        
        if (winPanel != null && winPanel)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogWarning("Win Panel referansı yok veya obje silinmiş!");
        }

        
    }

    // --- YENİ: BUTONUN ÇALIŞTIRACAĞI FONKSİYON ---
    public void BackToMenu()
    {
        Time.timeScale = 1f; // Önce zamanı tekrar başlat (Yoksa menü donuk kalır)
        SceneManager.LoadScene(0); // 0 Numaralı sahneye (Ana Menü) dön
    }
}