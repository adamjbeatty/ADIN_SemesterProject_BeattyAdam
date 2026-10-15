using UnityEngine;

public class MenuButtonScript : MonoBehaviour
{
    public Type type;
    public InventorySlot selectedSlot;
    public bool isApplied;
    
    public GlobalData globaldata;

    void Awake()
    {
        globaldata = GlobalData.Instance;
    }

    public enum Type {Unit, Item};
}
