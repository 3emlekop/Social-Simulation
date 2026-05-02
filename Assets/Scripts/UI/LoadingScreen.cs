using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(FadingAnimator))]
public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Sprite[] loadingSprites;
    [SerializeField] private Image picture;
    [SerializeField] private Slider slider;

    public static LoadingScreen Instance { get; private set; }

    public FadingAnimator FadingAnimator { get; private set; }
    public float SliderValue
    {
        get => slider.value;
        set
        {
            slider.value = Mathf.Clamp01(value);
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        FadingAnimator = GetComponent<FadingAnimator>();
        SliderValue = 1;
    }

    private void Start()
    {
        FadingAnimator.FadeOut(RandomizePicture);
        picture.sprite = loadingSprites[SceneLoader.Instance.currentLoadingScreen];
    }

    private void RandomizePicture()
    {
        SceneLoader.Instance.currentLoadingScreen = (byte)Random.Range(0, loadingSprites.Length);
        picture.sprite = loadingSprites[SceneLoader.Instance.currentLoadingScreen];
    }
}
