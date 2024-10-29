using UnityEngine;

public class UIShake : MonoBehaviour
{
    public float shakeMagnitude = 0.1f;

    private RectTransform rectTransform;

    private Vector3 originalPosition = new();

    private void Awake()
    {
        // Get the RectTransform component of the UI element
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        if(shakeMagnitude > 0)
        {
            Vector3 randomOffset = Random.insideUnitSphere * shakeMagnitude;
            rectTransform.anchoredPosition = originalPosition + new Vector3(randomOffset.x, randomOffset.y, 0);
        }

        while(shakeMagnitude > 0)
        {

        }

        // Reset to the original position
        rectTransform.anchoredPosition = originalPosition;        
    }

}
