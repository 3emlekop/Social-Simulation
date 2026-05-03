using UnityEngine;

public class WaveAnimator : MonoBehaviour
{
    [SerializeField] private float amplitude = 1f;
    [SerializeField] private float waveWidth = 1f;
    [SerializeField] private float speed = 1f;

    private Transform[] childTransforms;
    private Vector3 currentPos = Vector3.zero;

    private void Start()
    {
        childTransforms = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            childTransforms[i] = transform.GetChild(i);
        }
    }

    private void Update()
    {
        for (int i = 0; i < childTransforms.Length; i++)
        {
            currentPos.x = childTransforms[i].localPosition.x;
            currentPos.y = Mathf.Sin(Time.time * speed + i * waveWidth) * amplitude;
            childTransforms[i].localPosition = currentPos;
        }
    }
}
