using System.Collections;
using Unity.Android.Gradle;
using UnityEngine;
using UnityEngine.UI;

public class GamePlay : MonoBehaviour
{  
    public Button englishButton;

    [Header("Card")]
    public GameObject card1;
    public GameObject card2;
    // public GameObject card3;

    [Header("Clips")]
    public AudioClip dayClip;
    // public AudioClip dateClip;
   // public AudioClip monthClip;
  // public AudioClip yearClip;

    public AudioSource audioSource;
    //public VoiceButton voiceButtonScript; 
    [Header("Text")]
    public TMPro.TextMeshProUGUI day;
    public TMPro.TextMeshProUGUI date;
    public TMPro.TextMeshProUGUI month;
    public TMPro.TextMeshProUGUI year;

    private Color whiteColor = Color.white;
    private Color yellowColor = new Color32(255, 123, 0, 255);  

                  

    //private string currentTaragetAnsw er = "";
   //private bool isWaitingForCorrectAnswer = false;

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
        // date.color = whiteColor;78
       // month.color = whiteColor;
      // year.color = whiteColor;

        yield return new WaitForSeconds(1f);
        day.color = yellowColor;
        audioSource.PlayOneShot(dayClip);

         // yield return new WaitForSeconds(5f);
        // yield return new WaitForSeconds(1f);
       // day.color = whiteColor;
      //  date.color = yellowColor;
     //  audioSource.PlayOneShot(dateClip);
    // yield return new WaitForSeconds(5f);
         // date.color = whiteColor;
        // month.color = yellowColor;
       // audioSource.PlayOneShot(monthClip);
      //yield return new WaitForSeconds(6f);
     // month.color = whiteColor;
    // year.color = yellowColor;
          //audioSource.PlayOneShot(yearClip);
         // yield return new WaitForSeconds(7f);  
        // card2.SetActive(false);
       // card3.SetActive(true);
      // yield return new WaitForSeconds(1f);
     // TMPro.TextMeshProUGUI[] texts = card3.GetComponentsInChildren<TMPro.TextMeshProUGUI>();
    }
} 
            //IEnumerator WaitForPlayerSpeech(string expectedAnswer)
           //{
          //    currentTaragetAnswer = expectedAnswer.ToLower().Trim();
         //    isWaitingForCorrectAnswer = true;
        //    if(voiceButtonScript != null)
       //    {
      //        voiceButtonScript.StartListening();
     //    }
    //    while (isWaitingForCorrectAnswer)
   //    {
  //        yield return null;
 //    }
//}
           //public void ProcessSpokenAnswer(string spokenText)
          //{
         //    if (!isWaitingForCorrectAnswer) return;
        //    string cleanSpoken = spokenText.ToLower().Trim();
       //    if(cleanSpoken.Contains(currentTaragetAnswer))
      //    {
     //        Debug.Log($"QUIZ MATCH SUCCESS: Player said matching phrase for '{currentTaragetAnswer}'."); 
    //        isWaitingForCorrectAnswer = false; 
   //    }
  //    else
 //    {
//        Debug.Log($"QUIZ MATCH SUCCESS: Player said '{currentTaragetAnswer}'."); Debug.Log($"QUIZ MATCH MISSED: Player said '{cleanSpoken}', expected '{currentTaragetAnswer}'. Listening again...");
     //        if(voiceButtonScript != null)
    //        {
   //            voiceButtonScript.StartListening();
  //        }
 //    }
//   }
 