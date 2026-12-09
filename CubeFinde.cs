using UnityEngine;

public class CubeFinde : MonoBehaviour
{
    public GameObject redCube;
    public GameObject blueCube;
    public void ProcessVoiceCommand(string spokenText)
    {
        if (string.IsNullOrWhiteSpace(spokenText))
        {
            return;
        }
        string command = spokenText.ToLowerInvariant();
        if(command.Contains("red"))
        {
            SelectCube(redCube);
        }
        if (command.Contains("blue"))
        {
            SelectCube(blueCube);
        }
    }
    private void SelectCube(GameObject cube)
    {
        if (cube == null)
        {
            Debug.LogWarning("Cube reference is null.");
            return;
        }
        cube.transform.localScale = Vector3.one * 1.2f ;
    }
}
