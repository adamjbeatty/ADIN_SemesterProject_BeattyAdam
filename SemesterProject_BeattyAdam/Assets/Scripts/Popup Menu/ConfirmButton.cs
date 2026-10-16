using UnityEngine;

public class ConfirmButton : MenuButtonScript
{
    public override void OnClick()
    {
        if(menu.confirmType == "Destroy")
        {
            globaldata.Inventory.Remove(menu.selectedSlot.item);
            menu.selectedSlot.ClearSlot();
            menu.CloseMenu();
        }
    }
}
