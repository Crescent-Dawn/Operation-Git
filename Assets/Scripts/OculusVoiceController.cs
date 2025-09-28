// OculusVoiceController.cs
 using UnityEngine;
 using Oculus.Voice;
 
 public class OculusVoiceController : MonoBehaviour
 {
     [SerializeField] private AppVoiceExperience appVoiceExperience;
     [SerializeField] private EnvironmentGenerator environmentGenerator;
     
     void Start()
     {
         appVoiceExperience.VoiceEvents.OnPartialTranscription.AddListener(OnPartialTranscription);
         appVoiceExperience.VoiceEvents.OnFullTranscription.AddListener(OnFullTranscription);
     }
     
     public void StartListening()
     {
         appVoiceExperience.Activate();
     }
     
     void OnPartialTranscription(string transcription)
     {
         Debug.Log($"Partial: {transcription}");
     }
     
     void OnFullTranscription(string transcription)
     {
         Debug.Log($"Final: {transcription}");
         ProcessVoiceCommand(transcription);
     }
     
     void ProcessVoiceCommand(string command)
     {
         if (command.ToLower().Contains("open") && command.ToLower().Contains("door"))
         {
             FindObjectOfType<DoorController>().ToggleDoor();
         }
         else
         {
             // Use the full command as environment prompt
             environmentGenerator.GenerateFromPrompt(command);
         }
     }
 }