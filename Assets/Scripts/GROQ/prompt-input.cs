using UnityEngine;
using UnityEngine.UI;

public class PromptInput : MonoBehaviour
{
    public InputField inputField;
    public static string CurrentPrompt;

    public void OnSubmit()
    {
        CurrentPrompt = inputField.text;
        Debug.Log("Prompt submitted: " + CurrentPrompt);
    }
}
