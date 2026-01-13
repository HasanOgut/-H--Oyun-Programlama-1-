using UnityEngine;
using UnityEngine.Video;

public class BossCinematic : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    private GameObject currentBoss; // Ölen boss'u burada tutacağız

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        // Video bittiğinde ne olacağını ayarla
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    // Bu fonksiyonu Boss ölünce çağıracağız
    public void PlayCinematic(VideoClip clip, GameObject bossObj)
    {
        // 1. Ölen boss'u kaydet (Video bitince yok edeceğiz)
        currentBoss = bossObj;

        // 2. Videoyu yükle
        videoPlayer.clip = clip;

        // 3. Oyunu dondur (Zombiler dursun)
        Time.timeScale = 0f;

        // 4. Video oynatıcının saatini "Gerçek Zaman" yap (Yoksa oyun donunca video da donar!)
        videoPlayer.timeReference = VideoTimeReference.Freerun;

        // 5. Videoyu oynat
        videoPlayer.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        // 1. Oyunu devam ettir
        Time.timeScale = 1f;

        // 2. Boss'u yok et
        if (currentBoss != null)
        {
            Destroy(currentBoss);
        }

        // 3. Videoyu durdur (Ekrandan gitsin)
        videoPlayer.Stop();
        videoPlayer.clip = null; // Boşalt
    }
}