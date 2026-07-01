using UnityEngine;

public class BinaUretici : MonoBehaviour
{
    public GameObject binaPrefab;
    public GameObject puanCizgisiPrefab; // EKLENEN YENİ KISIM: Çizgi kalıbımız
    public float uretimSuresi = 2f;
    public float boslukMiktari = 3.5f;

    private float zamanlayici = 0f;
    private float binaYuksekligiDunya;

    void Start()
    {
        SpriteRenderer sr = binaPrefab.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            float pixelYukseklik = sr.sprite.rect.height;
            float ppu = sr.sprite.pixelsPerUnit;
            float baseYukseklikDunya = pixelYukseklik / ppu;
            binaYuksekligiDunya = baseYukseklikDunya * binaPrefab.transform.localScale.y;
        }
    }

    void Update()
    {
        if (zamanlayici > uretimSuresi)
        {
            float rastgeleMerkezY = Random.Range(-1f, 1f);

            // ALT BİNA
            Vector3 altKonum = new Vector3(transform.position.x, rastgeleMerkezY - (boslukMiktari / 2) - (binaYuksekligiDunya / 2), 0);
            Instantiate(binaPrefab, altKonum, Quaternion.identity);

            // ÜST BİNA
            Vector3 ustKonum = new Vector3(transform.position.x, rastgeleMerkezY + (boslukMiktari / 2) + (binaYuksekligiDunya / 2), 0);
            GameObject ustBina = Instantiate(binaPrefab, ustKonum, Quaternion.identity);
            Vector3 scale = ustBina.transform.localScale;
            scale.y *= -1;
            ustBina.transform.localScale = scale;

            // PUAN ÇİZGİSİ (Binaların tam ortasına üretiyoruz) - EKLENEN YENİ KISIM
            Vector3 cizgiKonum = new Vector3(transform.position.x, rastgeleMerkezY, 0);
            Instantiate(puanCizgisiPrefab, cizgiKonum, Quaternion.identity);

            zamanlayici = 0f;
        }

        zamanlayici += Time.deltaTime;
    }
}