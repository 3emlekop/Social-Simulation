using UnityEngine;

public class BackgroundAnimator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float radius = 50f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float smoothTime = 0.5f;

    private Vector2 startPosition;
    private Vector2 targetPosition;
    private Vector2 currentVelocity;

    private void Start()
    {
        startPosition = GetComponent<RectTransform>().anchoredPosition;
        targetPosition = startPosition;
    }

    private void Update()
    {
        RectTransform rectTransform = GetComponent<RectTransform>();

        if (Vector2.Distance(rectTransform.anchoredPosition, targetPosition) < 1f)
        {
            targetPosition = startPosition + Random.insideUnitCircle * radius;
        }

        rectTransform.anchoredPosition = Vector2.SmoothDamp(
            rectTransform.anchoredPosition, 
            targetPosition, 
            ref currentVelocity, 
            smoothTime
        );
    }
}