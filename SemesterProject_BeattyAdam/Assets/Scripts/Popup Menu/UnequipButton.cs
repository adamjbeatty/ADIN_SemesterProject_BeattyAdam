using UnityEngine;

public class UnequipButton : MenuButtonScript
{
    public override void OnClick()
    {
        //Inventory, Armor, LHand, RHand, Accessory1, Accessory2, Accessory3
        string slotToClear = "";

        switch(menu.selectedSlot.slot)
        {
            case InventorySlot.Slot.Armor:
                slotToClear = "Armor";
                break;
            case InventorySlot.Slot.LHand:
                slotToClear = "LHand";
                break;
            case InventorySlot.Slot.RHand:
                slotToClear = "RHand";
                break;
            case InventorySlot.Slot.Accessory1:
                slotToClear = "Accessory1";
                break;
            case InventorySlot.Slot.Accessory2:
                slotToClear = "Accessory2";
                break;
            case InventorySlot.Slot.Accessory3:
                slotToClear = "Accessory3";
                break;
        }

        Equip returnItem = globaldata.EquipToUnit(null, slotToClear, EquipUI.Instance.selectedUnit);

        InventoryUI.Instance.FirstOpenSlot().AddItem(returnItem);
        globaldata.Inventory.Add(returnItem);

        menu.CloseMenu();
    }
}
