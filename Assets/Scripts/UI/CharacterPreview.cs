using TMPro;
using Data;
using UnityEngine;
using UnityEngine.UI;
using Enums;

namespace Entities
{
    public class CharacterPreview : MonoBehaviour
    {
        [SerializeField] protected Image faceImage;
        [SerializeField] protected TextMeshProUGUI nameLabel;
        

        public Button.ButtonClickedEvent OnClick => GetComponent<Button>().onClick;

        public virtual void Apply(CharacterData data)
        {
            faceImage.sprite = ResourceLoader.Instance.GetSprite(data.age, (Gender)data.gender, data.spriteID);
            nameLabel.text = $"{data.name} {data.surname}";
        }
    }
}
