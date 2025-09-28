using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private bool isOpen = false;
    
    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isAnimating = false;
    
    void Start()
    {
        // Store the initial rotation as "closed"
        if (doorPivot == null)
        {
            Debug.LogError("Door Pivot is not assigned! Please assign it in the inspector.");
            return;
        }
        
        closedRotation = doorPivot.rotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
        
        Debug.Log("Door Controller initialized successfully!");
    }
    
    // This method will be called by other scripts or UI buttons
    public void ToggleDoor()
    {
        if (isAnimating) return; // Prevent multiple calls during animation
        
        isOpen = !isOpen;
        StartCoroutine(AnimateDoor());
        
        Debug.Log($"Door is now: {(isOpen ? "Opening" : "Closing")}");
    }
    
    // Public method to specifically open the door
    public void OpenDoor()
    {
        if (!isOpen && !isAnimating)
        {
            isOpen = true;
            StartCoroutine(AnimateDoor());
        }
    }
    
    // Public method to specifically close the door
    public void CloseDoor()
    {
        if (isOpen && !isAnimating)
        {
            isOpen = false;
            StartCoroutine(AnimateDoor());
        }
    }
    
    private IEnumerator AnimateDoor()
    {
        isAnimating = true;
        
        // Play appropriate sound
        PlayDoorSound();
        
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        Quaternion startRotation = doorPivot.rotation;
        
        float animationTime = 0f;
        float totalTime = 1f / openSpeed;
        
        while (animationTime < totalTime)
        {
            animationTime += Time.deltaTime;
            float progress = animationTime / totalTime;
            
            // Use smooth curve for more natural movement
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);
            
            doorPivot.rotation = Quaternion.Slerp(startRotation, targetRotation, smoothProgress);
            
            yield return null;
        }
        
        // Ensure final position is exact
        doorPivot.rotation = targetRotation;
        isAnimating = false;
        
        Debug.Log($"Door animation completed. Door is now {(isOpen ? "Open" : "Closed")}");
    }
    
    private void PlayDoorSound()
    {
        if (doorAudioSource == null) return;
        
        AudioClip soundToPlay = isOpen ? openSound : closeSound;
        if (soundToPlay != null)
        {
            doorAudioSource.PlayOneShot(soundToPlay);
        }
    }
    
    // Method to check door state from other scripts
    public bool IsDoorOpen()
    {
        return isOpen;
    }
    
    // Method to check if door is currently animating
    public bool IsDoorAnimating()
    {
        return isAnimating;
    }
}