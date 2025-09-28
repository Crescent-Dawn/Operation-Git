// SpeechManager.cs
using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;
using System.Linq;

public class SpeechManager : MonoBehaviour
{
    [Header("Speech Recognition")]
    private KeywordRecognizer keywordRecognizer;
    private Dictionary<string, System.Action> actions = new Dictionary<string, System.Action>();
    
    [Header("Components")]
    [SerializeField] private EnvironmentGenerator environmentGenerator;
    [SerializeField] private DoorController doorController;
    
    // For Quest, we'll use Oculus Voice SDK instead
    private bool useOculusVoice = true;
    
    void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            InitializeOculusVoice();
        }
        else
        {
            InitializeWindowsSpeech();
        }
    }
    
    void InitializeWindowsSpeech()
    {
        // For testing in Editor
        actions.Add("open door", () => doorController.ToggleDoor());
        actions.Add("galaxy room", () => GenerateEnvironment("a galaxy with planets and stars"));
        actions.Add("forest room", () => GenerateEnvironment("a magical forest with glowing trees"));
        actions.Add("underwater room", () => GenerateEnvironment("an underwater scene with coral reefs"));
        
        keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray());
        keywordRecognizer.OnPhraseRecognized += RecognizedSpeech;
        keywordRecognizer.Start();
    }
    
    void InitializeOculusVoice()
    {
        // We'll implement Oculus Voice SDK integration
        Debug.Log("Oculus Voice SDK initialization required");
    }
    
    void RecognizedSpeech(PhraseRecognizedEventArgs speech)
    {
        actions[speech.text].Invoke();
    }
    
    void GenerateEnvironment(string prompt)
    {
        environmentGenerator.GenerateFromPrompt(prompt);
    }
}