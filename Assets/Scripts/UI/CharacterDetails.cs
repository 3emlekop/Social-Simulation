using Data;
using Entities;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(FadingAnimator))]
public class CharacterDetails : CharacterPreview
{
    [SerializeField] protected TextMeshProUGUI statsLabel;
    [SerializeField] protected TextMeshProUGUI moneyLabel;

    public override void Apply(CharacterData data)
    {
        base.Apply(data);
        statsLabel.text =
                $"Hunger: {data.hunger}\n" +
                $"Boredom: {data.boredom}\n" +
                $"Sociality: {data.sociality}";
        moneyLabel.text = $"${data.money}";
    }

    public void SetVivible(bool state)
    {
        if (state)
        {
            GetComponent<FadingAnimator>().FadeIn();
        }
        else
        {
            GetComponent<FadingAnimator>().FadeOut();
        }
    }

    public void Open()
    {
        SetVivible(true);
    }

    public void Close()
    {
        SetVivible(false);
    }
}
