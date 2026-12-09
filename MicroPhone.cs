using UnityEngine;
using UnityEngine.Android;
using TMPro;

public class MicroPhone : MonoBehaviour
{
    public TMP_Text microphoneText;

    private AudioClip microphoneClip;
    private string microphoneName;
    private bool microphoneStarted;

    void Start()
    {
        CheckMicrophonePermission();
    }
    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !microphoneStarted)
        {
            CheckMicrophonePermission();
        }
    }
    void CheckMicrophonePermission()
    {
        if (!Permission.HasUserAuthorizedPermission(
            Permission.Microphone))
        {
            if (microphoneText != null)
                microphoneText.text = "Requesting microphone permission...";
            Permission.RequestUserPermission(Permission.Microphone);
            return;
        }
        StartMicrophone();
    }
    void StartMicrophone()
    {
        if (microphoneStarted)
            return;
        string[] devices = Microphone.devices;
        if (devices.Length == 0)
        {
            Debug.LogError("No microphone device found.");
            if (microphoneText != null)
                microphoneText.text = "No microphone found.";
            return;
        }
        microphoneName = devices[0];
        Debug.Log("Microphone found: " + microphoneName);
        microphoneClip = Microphone.Start(
            microphoneName, true, 10, 44100);
        if (microphoneClip == null)
        {
            Debug.LogError("Microphone failed to start.");
            if (microphoneText != null)
                microphoneText.text = "Microphone failed to start.";
            return;
        }
        microphoneStarted = true;
        Debug.Log("Microphone started successfully.");
        if (microphoneText != null)
            microphoneText.text = "Microphone started successfully.";
    }
    void OnDestroy()
    {
        if (microphoneStarted && !string.IsNullOrEmpty(microphoneName))
        {   
            if (Microphone.IsRecording(microphoneName)) 
                Microphone.End(microphoneName);
            if (Microphone.IsRecording(microphoneName))
                Debug.Log("Microphone started");
        }
    }
    public void StopMicrophone()
    {
        if (microphoneStarted && !string.IsNullOrEmpty(microphoneName))
        {
            if (Microphone.IsRecording(microphoneName))
                Microphone.End(microphoneName);
            microphoneStarted = false;
            Debug.Log("Microphone stopped.");
            if (microphoneText != null)
                microphoneText.text = "Microphone stopped.";
        }     
        if (microphoneStarted && !string.IsNullOrEmpty(microphoneName))
        {
            if(Microphone.IsRecording(microphoneName))
                Microphone.End(microphoneName);
            microphoneName = null;
            if(microphoneText != null)
                microphoneText.text = "Microphone stopped.";

            microphoneClip = null;
 
            if(Microphone.IsRecording(microphoneName))
                Microphone.End(microphoneName);
        }
    }    
}     
