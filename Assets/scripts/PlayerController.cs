using UnityEngine;

public class PlayerController : MonoBehaviour
{
    void Update()
    {
        // 1. ZIPLAMA
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * 5f; 
        }

        // 2. ROTASYON (Burun eğme)
        float aci = GetComponent<Rigidbody2D>().linearVelocity.y * 5f; 
        aci = Mathf.Clamp(aci, -90f, 45f); 
        transform.rotation = Quaternion.Euler(0, 0, aci);

        // 3. EKRAN DIŞINA ÇIKMA (Boşluğa düşme veya uzaya kaçma)
        if (transform.position.y > 5.5f || transform.position.y < -5.5f)
        {
            SkorYoneticisi.instance.OyunuBitir();
        }
    }

    // 4. BİNALARA ÇARPMA (İşte eksik olan veya bozulan kısım burasıydı!)
    void OnCollisionEnter2D(Collision2D temas)
    {
        SkorYoneticisi.instance.OyunuBitir();
    }
}