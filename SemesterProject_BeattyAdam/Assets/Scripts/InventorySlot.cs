using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    Equip item;
    public Slot slot;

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

    public enum Slot {Inventory, Armor, LHand, RHand, Accessory1, Accessory2, Accessory3};
}
