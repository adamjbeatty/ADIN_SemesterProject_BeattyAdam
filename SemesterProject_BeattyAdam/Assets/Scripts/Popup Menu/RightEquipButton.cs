using UnityEngine;

public class RightEquipButton : MenuButtonScript
{
    public override void OnClick()
    {

        Equip item = menu.selectedSlot.item;
        (Equip, bool) returnData = globaldata.EquipToSlot(item,menu.RHand , menu.selectedSlot.valueMultiplier, EquipUI.Instance.selectedUnit);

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
