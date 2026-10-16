using UnityEngine;

public class RightEquipButton : MenuButtonScript
{
    public override void OnClick()
    {

        Equip returnItem = globaldata.EquipToUnit(menu.selectedSlot.item,"RHand",menu.selectedUnit);

        if(returnItem != null)
        {
            menu.selectedSlot.AddItem(returnItem);
        }
        else
        {
            menu.selectedSlot.ClearSlot();
        }
        menu.CloseMenu();
    }
}
