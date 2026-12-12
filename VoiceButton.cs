using Oculus.Voice;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
 
public class VoiceButton : MonoBehaviour
{
    public AppVoiceExperience voiceExperience;
    public Button voiceButton;
    public TMP_Text buttonText;   
    public void StartListening()
    {
        // Change button text
        buttonText.text = "Listening.";
        // Start Voice SDK 
        voiceExperience.ActivateImmediately();
    }
    public void ResetButton()
    {
        Button button = GetComponent<Button>(); 
        buttonText.text = "Voice Button";

        voiceButton.interactable = true;
        button.interactable = false;
        
    } 
}
      