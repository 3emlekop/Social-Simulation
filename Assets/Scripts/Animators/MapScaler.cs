using System.Collections;
using UnityEngine;

public class MapScaler : MonoBehaviour
{
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2.0f;

    private Transform mapTransform;
    private Coroutine currentCoroutine;
    private float mouseScrollDelta = 0;

    private void Awake()
    {
        mapTransform = transform;
    }

    private void Update()
    {
        mouseScrollDelta = Input.mouseScrollDelta.y;
        if(mouseScrollDelta > 0)
        {
            ScalePlus();
        }
        if(mouseScrollDelta < 0)
        {
            ScaleMinus();
        }
    }

    public void ScalePlus()
    {
        if(currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(ScaleCoroutine(Mathf.Clamp(mapTransform.localScale.x + 0.25f, minScale, maxScale)));
    }

    public void ScaleMinus()
    {
        if(currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(ScaleCoroutine(Mathf.Clamp(mapTransform.localScale.x - 0.25f, minScale, maxScale)));
    }

    private IEnumerator ScaleCoroutine(float scale)
    {
        while(Mathf.Abs(mapTransform.localScale.x - scale) > 0.01f)
        {
            mapTransform.localScale = Vector3.Lerp(mapTransform.localScale, Vector3.one * scale, Time.deltaTime * 3);
            yield return null;
        }
        mapTransform.localScale = Vector3.one * scale;
    }
}
