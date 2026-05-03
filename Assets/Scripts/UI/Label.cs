namespace UI
{
    using TMPro;
    using UnityEngine;

    [RequireComponent(typeof(TMP_Text))]
    public class Label : Paintable
    {
        [SerializeField] private bool inverted;
        [SerializeField] private string dataEntry;

        public override void Refresh()
        {
            base.Refresh();

            GetComponent<TMP_Text>().text = ResourceLoader.GetStaticTextData(dataEntry).TranslatedData;
        }

        public override void ApplyTheme(bool isDark)
        {
            if (inverted)
            {
                GetComponent<TMP_Text>().color = isDark ? Color.black : Color.white;
            }
            else
            {
                GetComponent<TMP_Text>().color = isDark ? Color.white : Color.black;
            }
        }
    }
}
