using UnityEngine;

public class BinaHareketi : MonoBehaviour
{
    public float hiz = 0.01f; // Binanın sola kayma hızı

    void Update()
    {
        // Binayı her karede sola doğru kaydırır
        transform.position += Vector3.left * hiz * Time.deltaTime;

        // Bilgisayarı yormamak ve oyunun kasmaması için ekrandan çıkan binaları siliyoruz
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}