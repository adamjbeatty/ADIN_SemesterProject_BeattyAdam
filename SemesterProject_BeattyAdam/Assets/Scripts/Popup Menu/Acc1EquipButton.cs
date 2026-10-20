using UnityEngine;

public class Acc1EquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        Equip returnItem = globaldata.EquipToUnit(menu.selectedSlot.item,"Accessory1",EquipUI.Instance.selectedUnit);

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
