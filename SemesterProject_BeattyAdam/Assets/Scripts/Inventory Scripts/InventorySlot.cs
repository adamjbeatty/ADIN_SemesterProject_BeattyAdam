using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    Equip item;
    Unit unit;
    public Slot slot;
    public Type type;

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
        switch (type)
        {
            case Type.Item:

                break;
            case Type.Unit:

                break;
        }
    }

    public enum Slot {Inventory, Armor, LHand, RHand, Accessory1, Accessory2, Accessory3};
    public enum Type {Item, Unit};
}
