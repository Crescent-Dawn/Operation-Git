// VRMovementController.cs
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 60f;
    
    private ActionBasedContinuousMoveProvider moveProvider;
    private ActionBasedContinuousTurnProvider turnProvider;
    
    void Start()
    {
        // Get or add movement providers
        moveProvider = GetComponent<ActionBasedContinuousMoveProvider>();
        if (!moveProvider)
        {
            moveProvider = gameObject.AddComponent<ActionBasedContinuousMoveProvider>();
        }
        
        turnProvider = GetComponent<ActionBasedContinuousTurnProvider>();
        if (!turnProvider)
        {
            turnProvider = gameObject.AddComponent<ActionBasedContinuousTurnProvider>();
        }
        
        // Configure settings
        moveProvider.moveSpeed = moveSpeed;
        turnProvider.turnSpeed = turnSpeed;
    }
}
