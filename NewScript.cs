using UnityEngine;
using UnityEngine.UI;
using System.Collections; 

public class NewScript : MonoBehaviour
{
    public Button voiceButton;
    void Start()
    {
        gameObject.SetActive(false);
        voiceButton.onClick.AddListener(() => StartCoroutine(ActivateGameObject()));
        //Add a Listerner to the voicebutton
    }
    private IEnumerator ActivateGameObject()
    {
        gameObject.SetActive(true);
        yield return null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
