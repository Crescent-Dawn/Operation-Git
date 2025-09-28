// VoiceActivator.cs
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VoiceActivator : MonoBehaviour
{
    [SerializeField] private OculusVoiceController voiceController;
    private XRBaseController controller;
    
    void Start()
    {
        controller = GetComponent<XRBaseController>();
    }
    
    void Update()
    {
        // Press trigger to activate voice
        if (controller.activateInteractionState.activatedThisFrame)
        {
            voiceController.StartListening();
        }
    }
}