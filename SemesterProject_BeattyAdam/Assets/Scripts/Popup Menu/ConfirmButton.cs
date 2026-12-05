using UnityEngine;

public class ConfirmButton : MenuButtonScript
{
    public override void OnClick()
    {
        if(menu.confirmType == "Destroy")
        {
            string slotToClear = null;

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

            if(slotToClear != null)
            {
                globaldata.EquipToUnit(null, slotToClear, EquipUI.Instance.selectedUnit);
            }

            globaldata.Inventory.Remove(menu.selectedSlot.item);
            menu.selectedSlot.ClearSlot();
            menu.CloseMenu();
        }
        else if(menu.confirmType == "Sell")
        {
            globaldata.currency += menu.selectedSlot.GetValue();
            globaldata.Inventory.Remove(menu.selectedSlot.item);
            ShopUI.Instance.AddSoldItem(menu.selectedSlot.item, menu.selectedSlot.valueMultiplier);
            menu.selectedSlot.ClearSlot();
            menu.CloseMenu();
        }
    }
}
