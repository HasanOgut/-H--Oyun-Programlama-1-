using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    void Awake()
    {
        // Eğer daha önce yaratılmış bir Müzik Kutusu varsa, yenisini yok et.
        // (Böylece menüye tekrar döndüğünde müzikler üst üste binmez)
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            // İlk kez yaratılıyorsa, bunu "Ölümsüz" ilan et.
            instance = this;
            DontDestroyOnLoad(gameObject); // SİHİRLİ KOD BURASI
        }
    }
}