using System;
using UnityEngine;
using System.Collections;
using UnityEngine.Events;

[RequireComponent(typeof(CanvasGroup))]
public class FadingAnimator : MonoBehaviour
{
    public UnityAction OnFadeOut { get; set; }

    [SerializeField] private bool visibleOnStart = true;
    [SerializeField][Range(0, 1)] private float scaleCoefficient = 1f;
    [SerializeField] private float fadingSpeed = 0.5f;

    public bool Visible { get; private set; } = false;

    private CanvasGroup canvasGroup;
    private Transform objectTransform;
    private Coroutine currentCoroutine;
    private Vector3 startScale;
    private Action endAction;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        objectTransform = transform;
        startScale = objectTransform.localScale;

        if (visibleOnStart == false)
        {
            FadeOutInstantly();
        }
    }

    public void FadeIn()
    {
        FadeIn(null);
    }

    public void FadeIn(Action endAction = null)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        this.endAction = endAction;
        if (gameObject.activeInHierarchy)
        {
            currentCoroutine = StartCoroutine(FadeInRoutine());
        }
        else
        {
            FadeInInstantly();
        }
    }

    public void FadeOut()
    {
        FadeOut(null);
    }

    public void FadeOut(Action endAction = null)
    {
        OnFadeOut?.Invoke();

        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        this.endAction = endAction;
        if (gameObject.activeInHierarchy)
        {
            currentCoroutine = StartCoroutine(FadeOutRoutine());
        }
        else
        {
            FadeOutInstantly();
        }
    }

    public void FadeInInstantly()
    {
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        objectTransform.localScale = startScale;
        canvasGroup.alpha = 1;
        Visible = true;
    }

    public void FadeOutInstantly()
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        objectTransform.localScale = startScale * scaleCoefficient;
        canvasGroup.alpha = 0;
    }

    private IEnumerator FadeInRoutine()
    {
        if (canvasGroup.alpha >= 1)
        {
            yield break;
        }

        objectTransform.localScale = startScale * scaleCoefficient;

        while (canvasGroup.alpha < 1 - (0.05f * fadingSpeed))
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 1, fadingSpeed * Time.unscaledDeltaTime * 50);
            objectTransform.localScale = Vector3.Lerp(objectTransform.localScale, startScale, fadingSpeed * Time.unscaledDeltaTime * 50);
            yield return null;
        }

        objectTransform.localScale = startScale;
        canvasGroup.alpha = 1;

        endAction?.Invoke();
        endAction = null;
        currentCoroutine = null;

        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        Visible = true;
    }

    private IEnumerator FadeOutRoutine()
    {
        if (canvasGroup.alpha <= 0)
        {
            FadeOutInstantly();
            yield break;
        }

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        objectTransform.localScale = startScale;

        while (canvasGroup.alpha > 0.05f * fadingSpeed)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 0, fadingSpeed * Time.unscaledDeltaTime * 50);
            objectTransform.localScale = Vector3.Lerp(objectTransform.localScale, objectTransform.localScale * scaleCoefficient, fadingSpeed * Time.unscaledDeltaTime * 50);
            yield return null;
        }

        objectTransform.localScale = startScale * scaleCoefficient;
        canvasGroup.alpha = 0;

        endAction?.Invoke();
        endAction = null;
        currentCoroutine = null;
        Visible = false;
    }
}
