using TMPro;
using Data;
using Enums;
using UnityEngine;
using UnityEngine.UI;

namespace Entities
{
    [RequireComponent(typeof(Button))]
    public class CharacterPreview : MonoBehaviour
    {
        [SerializeField] protected Image faceImage;
        [SerializeField] protected TextMeshProUGUI nameText;
        [SerializeField] protected TextMeshProUGUI hungerText;
        [SerializeField] protected TextMeshProUGUI boredomText;
        [SerializeField] protected TextMeshProUGUI socialityText;
        [SerializeField] protected TextMeshProUGUI moneyText;

        public string NameText
        {
            set => nameText.text = value;
        }
        public float HungerText
        {
            set => hungerText.text = $"Hunger: {value}";
        }
        public float BoredomText
        {
            set => boredomText.text = $"Boredom: {value}";
        }
        public float SocialityText
        {
            set => socialityText.text = $"Sociality: {value}";
        }
        public int MoneyText
        {
            set => moneyText.text = $"Money: {value}";
        }
        public Button.ButtonClickedEvent OnClick => GetComponent<Button>().onClick;

        public void Apply(CharacterData data)
        {
            faceImage.sprite = data.Sprite;
            NameText = data.Name;
            HungerText = data.Hunger;
            BoredomText = data.Boredom;
            SocialityText = data.Sociality;
            MoneyText = data.Money;
        }
    }
}
