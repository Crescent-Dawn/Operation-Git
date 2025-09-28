using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public SkyboxGenerator skyboxGen;

    public void OnDoorOpened()
    {
        string prompt = PromptInput.CurrentPrompt;
        if (!string.IsNullOrEmpty(prompt))
        {
            skyboxGen.GenerateSkybox(prompt);
        }
    }
}
