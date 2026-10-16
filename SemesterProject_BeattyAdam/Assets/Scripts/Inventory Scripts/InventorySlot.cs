using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    public Equip item;
    public Unit unit;
    public Slot slot;
    public Type type;

    public Equip testItem;
    

    public MenuScript menu;

    void Start()
    {
        menu = FindAnyObjectByType<MenuScript>(FindObjectsInactive.Include);
    }

    public void AddItem(Equip newItem)
    {
        item = newItem;

        icon.sprite = item.sprite;
        icon.enabled = true;
    }

    public void ClearSlot()
    {
        item = null;

        icon.sprite = null;
        icon.enabled = false;
    }

    public void OnClick()
    {
        if(unit != null || item != null)
        {
            menu.CreateMenu(unit, item, this);
        }
    }

    public enum Slot {Inventory, Armor, LHand, RHand, Accessory1, Accessory2, Accessory3};
    public enum Type {Item, Unit};
}
