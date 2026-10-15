using Oculus.Voice;
using TMPro;
using UnityEngine;

public class VoiceTextDisplay : MonoBehaviour
{
    public AppVoiceExperience voiceExperience;
    public TMP_Text resultText;

    private void Start()
    {
        if (voiceExperience == null)
        {
            Debug.LogError("VOICE TEST: AppVoiceExperience is NOT assigned.");
            return;
        }

        if (resultText == null)
        {
            Debug.LogError("VOICE TEST: Result Text is NOT assigned.");
            return;
        }

        voiceExperience.VoiceEvents.OnStartListening.AddListener(
            OnListeningStarted);

        voiceExperience.VoiceEvents.OnStoppedListening.AddListener(
            OnListeningStopped);

        voiceExperience.VoiceEvents.OnPartialTranscription.AddListener(
            OnPartialText);

        voiceExperience.VoiceEvents.OnFullTranscription.AddListener(
            OnFullText);

        resultText.text = "Ready. Press the voice button.";

        Debug.Log("VOICE TEST: Event listeners registered.");
    }

    private void OnListeningStarted()
    {
        Debug.Log("VOICE TEST: Microphone listening started.");
        resultText.text = "Listening. Say Monday...";
    }
    private void OnListeningStopped()
    {
        Debug.Log("VOICE TEST: Listening stopped.");
    }

    private void OnPartialText(string text)
    {
        Debug.Log("VOICE TEST: Partial text = " + text);
        resultText.text = text;
    }

    private void OnFullText(string text)
    {
        Debug.Log("VOICE TEST: Final text = " + text);
        resultText.text = string.IsNullOrEmpty(text)
            ? "No transcription received."
            : text;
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
    }   
}
