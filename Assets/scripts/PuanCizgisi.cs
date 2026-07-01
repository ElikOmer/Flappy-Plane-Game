using UnityEngine;

public class PuanCizgisiKodu : MonoBehaviour
{
    // Bir şey bu görünmez çizginin içinden geçtiğinde bu kod çalışır (Is Trigger açık olduğu için)
    void OnTriggerEnter2D(Collider2D temasEden)
    {
        // Eğer içinden geçen nesnenin adı "Player" ise (uçağımız) puan ver
        if (temasEden.gameObject.name == "Player")
        {
            SkorYoneticisi.instance.PuanKazan();
        }
    }
}