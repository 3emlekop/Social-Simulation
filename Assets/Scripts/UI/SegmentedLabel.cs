using TMPro;
using UnityEngine;

public class SegmentedLabel : MonoBehaviour
{
    [SerializeField] private string text;
    [SerializeField] private TMP_Text characterPrefab;

    private void Awake()
    {
        foreach(char character in text)
        {
            var newCharacter = Instantiate(characterPrefab, transform);
            newCharacter.text = character.ToString();

            if(newCharacter.text.ToLower() == "i")
            {
                newCharacter.rectTransform.sizeDelta = new Vector2(newCharacter.rectTransform.sizeDelta.x * 0.35f, newCharacter.rectTransform.sizeDelta.y);
            }
        }
    }
}
