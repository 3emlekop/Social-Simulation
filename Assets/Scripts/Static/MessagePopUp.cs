using TMPro;
using UnityEngine;

[RequireComponent(typeof(FadingAnimator))]
public class MessagePopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textField;

    private FadingAnimator fadingAnimator;

    public static MessagePopUp Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }

        fadingAnimator = GetComponent<FadingAnimator>();
    }

    public void Show(string text)
    {
        if (text != string.Empty)
        {
            textField.text = text;
        }

        fadingAnimator.FadeIn();
        Timer.Create(transform, fadingAnimator.FadeOut, 2f, false);
    }
}
