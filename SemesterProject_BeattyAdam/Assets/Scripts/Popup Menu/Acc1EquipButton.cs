using UnityEngine;

public class Acc1EquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        (Equip, bool) returnData = globaldata.EquipToSlot(menu.selectedSlot.item, menu.Accessory1 , menu.selectedSlot.valueMultiplier, EquipUI.Instance.selectedUnit);

        if(returnData.Item2)
        {
            globaldata.Inventory.Remove(menu.selectedSlot.item);
            print($"Removing: {menu.selectedSlot.item}");

            if(returnData.Item1 != null)
            {
                menu.selectedSlot.AddItem(returnData.Item1);
                globaldata.Inventory.Add(returnData.Item1);
                print($"Adding: {returnData.Item1}");
            }
            else
            {
                menu.selectedSlot.ClearSlot();
            }
        }
        menu.CloseMenu();
    }
}
