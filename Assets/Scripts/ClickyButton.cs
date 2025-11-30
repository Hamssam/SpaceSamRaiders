using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // 👈 SAHNE GEÇİŞİ İÇİN GEREKLİ

public class ClickyButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Image _img;
    [SerializeField] private Sprite _default, _pressed;
    [SerializeField] private AudioClip _compressClip, _uncompressClip;
    [SerializeField] private AudioSource _source;

    // 🔹 SAHNE ADINI BURADAN DEĞİŞTİREBİLİRSİN
    [SerializeField] private string sceneToLoad = "Scene01";

    public void OnPointerDown(PointerEventData eventData)
    {
        _img.sprite = _pressed;
        _source.PlayOneShot(_compressClip);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _img.sprite = _default;
        _source.PlayOneShot(_uncompressClip);
    }

    public void IwasClicked()
    {
        Debug.Log("Clicked!");

        // 🔹 SAHNE GEÇİŞİ BURADA GERÇEKLEŞİYOR
        SceneManager.LoadScene(sceneToLoad);
    }
}
