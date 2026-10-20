using UnityEngine;

public class LeftEquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        Equip returnItem = globaldata.EquipToUnit(menu.selectedSlot.item,"LHand",EquipUI.Instance.selectedUnit);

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
