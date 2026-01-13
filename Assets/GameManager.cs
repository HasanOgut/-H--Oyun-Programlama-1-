using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi (Restart) için gerekli

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel; // Game Over ekranımız

    // Oyuncu öldüğünde bu fonksiyonu çağıracağız
    public void GameOver()
    {
        Debug.Log("Oyun Bitti!");
        
        // Game Over ekranını aç
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    // "Tekrar Dene" butonuna bu fonksiyonu bağlayacağız
    public void RestartGame()
    {
        // Şu anki sahneyi (bölümü) yeniden yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}