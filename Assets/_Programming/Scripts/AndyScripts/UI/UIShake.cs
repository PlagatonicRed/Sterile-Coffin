using UnityEngine;

public class UIShake : MonoBehaviour
{
    [SerializeField]
    private float shakeMultiplier = 1;

    private RectTransform rectTransform;

    private Vector3 originalPosition = new();

    private float shakeMagnitude = 0;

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
            Vector3 randomOffset = Random.insideUnitSphere * shakeMagnitude * shakeMultiplier;
            rectTransform.anchoredPosition = originalPosition + new Vector3(randomOffset.x, randomOffset.y, 0);
        }

        else
        {
            rectTransform.anchoredPosition = originalPosition;
        }      
    }

    public void SetShakeValue(float value)
    {
        shakeMagnitude = value;
    }

}
