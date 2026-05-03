using UnityEngine;

public abstract class Paintable : MonoBehaviour
{
    protected void Awake()
    {
        SaveParser.OnGlobalDataSaved.AddListener(Refresh);
    }

    protected void Start()
    {
        Refresh();
    }

    protected void OnDestroy()
    {
        SaveParser.OnGlobalDataSaved.RemoveListener(Refresh);
    }

    public virtual void Refresh()
    {
        ApplyTheme(SceneLoader.Instance.GlobalData.darkMode);
    }

    public abstract void ApplyTheme(bool isDark);
}