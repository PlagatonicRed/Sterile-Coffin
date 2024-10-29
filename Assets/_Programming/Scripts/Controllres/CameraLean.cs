using UnityEngine;

public class CameraLean : MonoBehaviour
{
    [Header("Lean Settings")]

        [SerializeField, Tooltip("maximum angle to lean in degrees")] 
        private float leanAngle = 15f; 

        [SerializeField, Tooltip("Speed at which the player leans")] 
        private float leanSpeed = 5f;

    private Quaternion originalRotation;
    private Quaternion targetRotation;

    void Start()
    {
        originalRotation = transform.localRotation;
        targetRotation = originalRotation;
    }

    void Update()
    {
        Camera.main.transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * leanSpeed);
    }


    public void LeanCamera(float direction)
    {
        direction = Mathf.Clamp(direction, -1f, 1f);

        if (direction == 0)
        {
            targetRotation = originalRotation;
        }
        else
        {
            float targetLeanAngle = leanAngle * direction;
            targetRotation = originalRotation * Quaternion.Euler(0, 0, targetLeanAngle);
        }
    }
}
