using UnityEngine;

public abstract class MenuButtonScript : MonoBehaviour
{
    public Type type;
    public bool isApplied;
    
    public GlobalData globaldata;
    public MenuScript menu;

    void Start()
    {
        globaldata = GlobalData.Instance;
        menu = FindAnyObjectByType<MenuScript>(FindObjectsInactive.Include);
    }

    public abstract void OnClick();

    public enum Type {Unit, Item};
}
