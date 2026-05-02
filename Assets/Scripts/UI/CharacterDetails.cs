using Data;
using Entities;
using UnityEngine;

[RequireComponent(typeof(FadingAnimator))]
public class CharacterDetails : CharacterPreview
{
    new public void Apply(CharacterData data)
    {
        base.Apply(data);

        NameText = $"{data.Name} {data.Surname}";
    }

    public void SetVivible(bool state)
    {
        if(state)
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
