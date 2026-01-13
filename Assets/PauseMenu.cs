using UnityEngine;
using UnityEngine.SceneManagement; // Sahne değişimi için şart

public class PauseMenu : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject pauseMenuPanel;
    
    // Oyunun durup durmadığını takip eden değişken
    public static bool isPaused = false;

    void Update()
    {
        // ESC tuşuna basılırsa
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame(); // Açıksa kapat
            }
            else
            {
                Pause(); // Kapalıysa aç
            }
        }
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false); // Paneli gizle
        Time.timeScale = 1f; // Zamanı normal hızına (1) getir
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuPanel.SetActive(true); // Paneli göster
        Time.timeScale = 0f; // Zamanı dondur (0)
        isPaused = true;
    }

    public void LoadMainMenu()
    {
        // Ana menüye dönerken zamanı tekrar açmazsak, menüde oyun donuk kalır!
        Time.timeScale = 1f; 
        SceneManager.LoadScene(0); // 0 numaralı sahne (Main Menu)
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Oyundan çıkıldı.");
    }
}