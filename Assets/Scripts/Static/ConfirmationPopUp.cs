using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(FadingAnimator))]
public class ConfirmationPopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textField;
    [SerializeField] private TextButton confirmButton;
    [SerializeField] private TextButton cancelButton;

    private FadingAnimator fadingAnimator;
    private Action onConfirmAction;

    public static ConfirmationPopUp Instance { get; private set; }
    public bool Opened => fadingAnimator.Visible;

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
        confirmButton.OnClick.AddListener(Confirm);
        cancelButton.OnClick.AddListener(Cancel);
    }

    private void OnDestroy()
    {
        confirmButton.OnClick.RemoveListener(Confirm);
        cancelButton.OnClick.RemoveListener(Cancel);
    }

    public void Confirm()
    {
        onConfirmAction?.Invoke();
        fadingAnimator.FadeOut();
    }

    public void Cancel()
    {
        fadingAnimator.FadeOut();
    }

    public void Show(string text, Action onConfirm = null)
    {
        if (text == string.Empty)
        {
            return;
        }

        onConfirmAction = onConfirm;
        textField.text = text;
        cancelButton.gameObject.SetActive(onConfirmAction != null);
        fadingAnimator.FadeIn();
    }
}
