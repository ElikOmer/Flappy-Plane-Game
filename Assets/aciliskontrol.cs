using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Yavaş geçiş (Coroutine) yapabilmek için bu kütüphane şart!

public class AcilisKontrol : MonoBehaviour
{
    CanvasGroup canvasGroup;

    void Start()
    {
        // Eklediğimiz Canvas Group bileşenini otomatik olarak bul ve hafızaya al
        canvasGroup = GetComponent<CanvasGroup>();
        
        // Yavaşça silikleşme senaryosunu başlat
        StartCoroutine(SiliklesVeGec());
    }

    IEnumerator SiliklesVeGec()
    {
        // 1. AŞAMA: Resim ekranda 2 saniye boyunca tam net (hareketsiz) kalsın
        yield return new WaitForSeconds(2f);

        // 2. AŞAMA: 1 saniye boyunca resmi yavaş yavaş silikleştir
        float siliklesmeSuresi = 1f;
        float gecenZaman = 0f;

        while (gecenZaman < siliklesmeSuresi)
        {
            gecenZaman += Time.deltaTime; // Zamanı akıt
            
            // Alpha (saydamlık) değerini 1'den (net) 0'a (görünmez) doğru yavaşça düşür
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, gecenZaman / siliklesmeSuresi);
            
            yield return null; // Bir sonraki ekran karesine (frame) kadar bekle
        }

        // 3. AŞAMA: Resim tamamen görünmez olduğunda asıl oyuna geçiş yap!
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}