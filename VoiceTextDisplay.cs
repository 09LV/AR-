using Meta.WitAi.Requests;
using NUnit.Framework.Internal;
using Oculus.Voice;
using System.ComponentModel;
using TMPro;
using Unity.Android.Gradle;
using Unity.Mathematics;
using UnityEditor.Rendering;
using UnityEngine;

public class VoiceTextDisplay : MonoBehaviour
{
    public AppVoiceExperience voiceExperience;
    [Header("UI Text")]
    public TMP_Text resultText; 
    public TMP_Text statusText;

    public TMP_Text hello;
    private void Start()
    {
        if (voiceExperience == null)
        {
            Debug.LogError("VOICE TEST: AppVoiceExperience is not assigned.");
            return;
        }
         // (statusText != null)
        //statusText.text = "Ready. Press the voice button.";
        if (resultText != null)
            resultText.text = "";
        voiceExperience.VoiceEvents.OnStartListening.AddListener(
            OnListeningStarted);
        voiceExperience.VoiceEvents.OnStoppedListening.AddListener(
            OnListeningStopped);
        voiceExperience.VoiceEvents.OnPartialTranscription.AddListener(
            OnPartialText);
        voiceExperience.VoiceEvents.OnFullTranscription.AddListener(
            OnFullText);     
        Debug.Log("VOICE TEST: Event listeners registered.");
    }
    private void OnListeningStarted()
    {
        Debug.Log("VOICE TEST: Listening started.");
        if (statusText != null)
            statusText.text = "Listening... Speak now.";       
    }
    private void OnListeningStopped()
    {
        Debug.Log("VOICE TEST: Listening stopped.");
        if (statusText != null)
            statusText.text = "Listening stopped.";
    }
    private void OnPartialText(string text)
    {
        Debug.Log("VOICE TEST: Partial text = " + text);
        if (resultText != null)
            resultText.text = text;
    }
    private void OnFullText(string text)
    {
        Debug.Log("VOICE TEST: Final text = " + text);
        if (resultText != null)
        {
            resultText.text = string.IsNullOrEmpty(text)
                ? "No transcription received."
                : text;
            resultText.text = string.IsNullOrEmpty(text) ?
                "No transcription." : text;
            resultText.text = text;
        }
    }
    private void OnDestroy()
    {
        if (voiceExperience == null ||
            voiceExperience.VoiceEvents == null)
            return;
        voiceExperience.VoiceEvents.OnStartListening.RemoveListener(
            OnListeningStarted);
        voiceExperience.VoiceEvents.OnStoppedListening.RemoveListener(
            OnListeningStopped);
        voiceExperience.VoiceEvents.OnPartialTranscription.RemoveListener(
            OnPartialText);
        voiceExperience.VoiceEvents.OnFullTranscription.RemoveListener(
            OnFullText);
        voiceExperience = null;
        resultText = null;
        statusText = null;
        statusText = null;

        voiceExperience = null;

        voiceExperience.VoiceEvents.OnFullTranscription.RemoveListener(OnFullText);

        voiceExperience.gameObject.SetActive(false);

        voiceExperience = null;
        resultText = null;
        statusText = null;
        voiceExperience = null;



        
    }
}
                      //    public AppVoiceExperience voiceExperience;
                     //    public TMP_Text resultText;
                    //    public GamePlay gamePlayScript;
                   //    private void Start()
                  //    {
                 //        if (voiceExperience == null)
                //         {
               //            Debug.LogError("VOICE TEST: AppVoiceExperience is NOT assigned.");
              //            return;
             //        }
            //        if (resultText == null)
           //        {
          //            Debug.LogError("VOICE TEST: Result Text is NOT assigned.");
         //            return;
        //        }
       //        voiceExperience.VoiceEvents.OnStartListening.AddListener(
      //            OnListeningStarted);
     //       voiceExperience.VoiceEvents.OnStoppedListening.AddListener(
    //            OnListeningStopped);
   //        voiceExperience.VoiceEvents.OnPartialTranscription.AddListener(
  //            OnPartialText);
 //        voiceExperience.VoiceEvents.OnFullTranscription.AddListener(
                                //            OnFullText);
                               //        resultText.text = "Ready. Press the voice button.";
                              //        Debug.Log("VOICE TEST: Event listeners registered.");
                             //    }
                            //    private void OnListeningStarted()
                           //    {
                          //        Debug.Log("VOICE TEST: Microphone listening started.");
                         //        resultText.text = "Listening. Say Monday...";
                        //    }
                       //    private void OnListeningStopped()
                      //    {
                     //        Debug.Log("VOICE TEST: Listening stopped.");
                    //    }
                   //    private void OnPartialText(string text)
                  //    {
                 //        Debug.Log("VOICE TEST: Partial text = " + text);
                //        resultText.text = text;
               //    }
              //   private void OnFullText(string text)
             //    {
            //        Debug.Log("VOICE TEST: Final text = " + text);
           //        resultText.text = string.IsNullOrEmpty(text)
          //            ? "No transcription received."
         //            : text;
        //        if (gamePlayScript != null && !string.IsNullOrEmpty(text))
       //        {
      //            gamePlayScript.ProcessSpokenAnswer(text);
     //        }
    //    }
   //    private void OnDestroy()
  //    {
 //        if (voiceExperience == null ||
//            voiceExperience.VoiceEvents == null)
         //            return;
        //        voiceExperience.VoiceEvents.OnStartListening.RemoveListener(
       //            OnListeningStarted);
      //        voiceExperience.VoiceEvents.OnStoppedListening.RemoveListener(
     //            OnListeningStopped);
    //        voiceExperience.VoiceEvents.OnPartialTranscription.RemoveListener(
   //            OnPartialText);
  //        voiceExperience.VoiceEvents.OnFullTranscription.RemoveListener(
 //            OnFullText);
//    }   

