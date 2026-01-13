using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject settingsPanel;
    public GameObject howToPlayPanel;

    [Header("Ayarlar")]
    public Slider volumeSlider;

    void Start()
    {
        // Oyun açıldığında kayıtlı ses seviyesini hatırla (Yoksa 1 yani %100 yap)
        // PlayerPrefs: Oyuncunun ayarlarını bilgisayara kaydeder.
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        
        // Oyunun genel sesini ayarla
        AudioListener.volume = savedVolume;

        // Slider'ı o konuma getir
        if(volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float volume)
    {
        // 1. Oyunun genel sesini değiştir
        AudioListener.volume = volume;

        // 2. Bu ayarı sonsuza kadar sakla (Oyunu kapatıp açsa bile hatırlar)
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    // --- DİĞER FONKSİYONLARIN AYNEN KALSIN ---
    public void PlayGame() { SceneManager.LoadScene(1); }
    public void QuitGame() { Application.Quit(); }
    public void OpenSettings() { settingsPanel.SetActive(true); }
    public void CloseSettings() { settingsPanel.SetActive(false); }
    public void OpenHowToPlay() { howToPlayPanel.SetActive(true); }
    public void CloseHowToPlay() { howToPlayPanel.SetActive(false); }
}