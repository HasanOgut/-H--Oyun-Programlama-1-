using UnityEngine;
using TMPro; 

public class PlayerInventory : MonoBehaviour
{
    [Header("Ayarlar")]
    public int currentParts = 0;
    public int killCount = 0; 
    public int requiredParts = 100;

    [Header("UI Bağlantıları")]
    public TextMeshProUGUI partsText; // Mevcut Parça Yazısı
    public TextMeshProUGUI killText;  // YENİ: Kill Sayacı Yazısı

    void Start()
    {
        UpdateUI();
    }

    public void CollectPart()
    {
        currentParts++;
        UpdateUI();
    }

    // GÜNCELLENDİ: Artık içeriye "amount" (miktar) alıyor.
    public void AddKill(int amount)
    {
        killCount += amount;
        Debug.Log("Toplam Güç Puanı: " + killCount);
        UpdateUI();
    }

    void UpdateUI()
    {
        // Parça Sayacı
        if (partsText != null)
        {
            partsText.text = "Pieces: " + currentParts + " / " + requiredParts;
        }

        // YENİ: Kill Sayacı
        if (killText != null)
        {
            killText.text = "Power: " + killCount; // "Power" yazdım çünkü hasar artırıyor
        }
    }
}