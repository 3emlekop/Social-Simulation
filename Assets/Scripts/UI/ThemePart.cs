using Constants;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ThemePart : Paintable
{
    [SerializeField] private bool useDefaults = true;
    [SerializeField] private bool inversed = false;
    [SerializeField] private Color lightColor = Color.white;
    [SerializeField] private Color darkColor = Color.gray;

    public override void ApplyTheme(bool isDark)
    {
        if (useDefaults)
        {
            if (inversed)
            {
                GetComponent<Image>().color = isDark ? Color.white : new(0.1f, 0.1f, 0.1f);
            }
            else
            {
                GetComponent<Image>().color = isDark ? new(0.1f, 0.1f, 0.1f) : Color.white;
            }
        }
        else
        {
            GetComponent<Image>().color = isDark ? darkColor : lightColor;
        }
    }
}