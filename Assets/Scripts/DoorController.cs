// DoorController.cs
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;
    
    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    
    void Start()
    {
        closedRotation = doorPivot.rotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }
    
    public void ToggleDoor()
    {
        isOpen = !isOpen;
        StartCoroutine(AnimateDoor());
    }
    
    System.Collections.IEnumerator AnimateDoor()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        while (Quaternion.Angle(doorPivot.rotation, targetRotation) > 0.1f)
        {
            doorPivot.rotation = Quaternion.Slerp(doorPivot.rotation, targetRotation, Time.deltaTime * openSpeed);
            yield return null;
        }
    }
}