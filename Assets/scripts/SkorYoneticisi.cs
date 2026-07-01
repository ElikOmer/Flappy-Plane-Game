using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SkorYoneticisi : MonoBehaviour
{
    public static SkorYoneticisi instance; 
    public int skor = 0;
    public TextMeshProUGUI skorYazisi; 
    
    public GameObject gameOverEkrani; 
    public GameObject baslangicEkrani; // YENİ: Başlangıç menümüz için kutu

    void Awake()
    {
        instance = this; 
        
        // OYUN İLK AÇILDIĞINDA:
        Time.timeScale = 0f; // Zamanı BAŞTAN durdur (Uçak ve binalar donuk beklesin)
        
        if(baslangicEkrani != null) baslangicEkrani.SetActive(true); // Başlangıç menüsünü zorla aç
        if(gameOverEkrani != null) gameOverEkrani.SetActive(false);  // Game Over'ı zorla kapat
    }

    // YENİ: Başla butonuna basıldığında bu çalışacak
    public void OyunuBaslat()
    {
        baslangicEkrani.SetActive(false); // Menüyü ekrandan kaldır
        Time.timeScale = 1f; // Zamanı normal akışına döndür (Oyun başlasın!)
    }

    public void PuanKazan()
    {
        skor++; 
        skorYazisi.text = skor.ToString(); 
    }

    public void OyunuBitir()
    {
        gameOverEkrani.SetActive(true); 
        Time.timeScale = 0f; 
    }

    public void YenidenBaslat()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
    }
}