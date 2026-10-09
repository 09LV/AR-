using NUnit.Framework.Constraints;
using System;
using System.Collections;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.UI;


public class GamePlay : MonoBehaviour
{
    public Button englishButton;

    [Header("Card")]
    public GameObject card1;
    public GameObject card2;
    public GameObject card3;

    [Header("Clips")]
    public AudioClip dayClip;
    public AudioClip dateClip;
    public AudioClip monthClip;
    public AudioClip yearClip;
    public GameObject GameObject;

    public AudioSource audioSource;

    [Header("Text")]
    public TMPro.TextMeshProUGUI day;
    public TMPro.TextMeshProUGUI date;
    public TMPro.TextMeshProUGUI month;
    public TMPro.TextMeshProUGUI year;

    private Color whiteColor = Color.white;
    private Color yellowColor = new Color32(255, 123, 0, 255);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        englishButton.onClick.AddListener(OnEnglishButtonClick);
    }
    public void OnEnglishButtonClick()
    {
        card1.SetActive(false);
        card2.SetActive(true);

        StartCoroutine(Dealy());
    }
    IEnumerator Dealy()
    {
        day.color = whiteColor;
        date.color = whiteColor;
        month.color = whiteColor;
        year.color = whiteColor;

        yield return new WaitForSeconds(1f); 

        day.color = yellowColor;
        audioSource.PlayOneShot(dayClip);

        yield return new WaitForSeconds(5f);

        day.color = whiteColor;
        date.color = yellowColor;
        audioSource.PlayOneShot(dateClip);

        yield return new WaitForSeconds(5f);

        date.color = whiteColor;
        month.color = yellowColor;
        audioSource.PlayOneShot(monthClip);

        yield return new WaitForSeconds(6f);

        month.color = whiteColor;
        year.color = yellowColor;
        audioSource.PlayOneShot(yearClip);

        yield return new WaitForSeconds(7f);

        card2.SetActive(false);
        card3.SetActive(true);
    }

    
}


      