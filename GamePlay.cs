using System.Collections;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;    
     

public class GamePlay : MonoBehaviour
{
    public Button englishButton;
    //public Button malayalamButton;
    public GameObject card1;

    public GameObject card2;

    public AudioClip audioClip;
    //public GameObject card3;

    [Header("Text")]

    public TMPro.TextMeshProUGUI day;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        englishButton.onClick.AddListener(OnEnglishButtonClick);
        //malayalamButton.onClick.AddListener(OnMalayalamButtonClick);
        //greenSquare.onClick.AddListener(OnGreenSquareClick);
    }
    // Update is called once per frame
    void Update()
    {
        if(card2)
        {
            StartCoroutine(Dealy());
            day.color = new Color32(255, 123, 0, 255);
        }    
    }
    public void OnEnglishButtonClick()
    {
        card1.SetActive(false);
        card2.SetActive(true);
    }
    IEnumerator Dealy()
    {
        yield return new WaitForSeconds(0.5f);
    }
    public void OnMalayalamButtonClick()
    {
        card1.SetActive(false);
        card2.SetActive(true);
    }


}
