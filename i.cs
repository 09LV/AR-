
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;
using UnityEngine.Rendering;


public class i : MonoBehaviour
{
    public Image indicatorLight;
    public TMP_Text statusText;
    public TMP_Text volumeText;

    private AudioClip microphoneClip;
    private string microphoneDevice;
    private bool isRecording;
    private float[] samples = new float[128];

    void Start()
    {
        SetIndicator(Color.green,"Microphone idle");
    }
    public void ToggleRecording()
    {
        if (isRecording)
        {
            StopMicrophone();
            return;
        }
        if (!Permission.HasUserAuthorizedPermission(
            Permission.Microphone))
        {
            Permission.RequestUserPermission(
                Permission.Microphone);

            SetIndicator(Color.green,
                "Allow microphone permission, then press again");
            return;
        }
        StartMicrophone();
    }
    void StartMicrophone()
    {
        string[] devices = Microphone.devices;

        if (devices.Length == 0)
        {
            SetIndicator(Color.green, "No microphone found");
            Debug.LogError("MIC TEST: No microphone device found.");        
               return;
        }
        microphoneDevice = devices[0];

        microphoneClip = Microphone.Start(microphoneDevice, true, 10, 44100);
        if (microphoneClip == null)
        {
            SetIndicator(Color.green, "Microphone failed to start");       
            Debug.LogError("MIC TEST: Microphone.Start failed.");
            return;

        }

        isRecording = true; 
        SetIndicator(Color.red, "Recording - speak now");
        Debug.Log("MIC TEST: Recording started.");
    }
    void Update()
    {
        if (!isRecording || microphoneClip == null)
            return;

        int position = Microphone.GetPosition(microphoneDevice);

        if (position < samples.Length)
            return;

        int samplePosition = position - samples.Length;

        if (!microphoneClip.GetData(samples, samplePosition))
            return;

        float sum = 0f;

        for (int i = 0; i < samples.Length; i++)
            sum += samples[i] * samples[i];

        float rms = Mathf.Sqrt(sum / samples.Length);

        if (volumeText != null)
            volumeText.text = "Mic level: " + rms.ToString("F3");
    }
    void StopMicrophone()
    {
        if (!string.IsNullOrEmpty(microphoneDevice) &&
            Microphone.IsRecording(microphoneDevice))
        {
            Microphone.End(microphoneDevice);
        }

        isRecording = false;
        microphoneClip = null;

        if (volumeText != null)
            volumeText.text = "Mic level: 0.000";

        SetIndicator(Color.green, "Microphone idle");
        Debug.Log("MIC TEST: Recording stopped.");
    }

    void SetIndicator(Color color, string message)
    {
        if (indicatorLight != null)
            indicatorLight.color = color;

        if (statusText != null)
            statusText.text = message;
    }
    void OnDestroy()
    {
        if (isRecording && !string.IsNullOrEmpty(microphoneDevice))
        {
            if (Microphone.IsRecording(microphoneDevice))
                Microphone.End(microphoneDevice);
        }
    }
}
