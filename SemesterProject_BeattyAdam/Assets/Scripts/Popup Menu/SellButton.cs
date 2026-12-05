using UnityEngine;

public class SellButton : MenuButtonScript
{
    public override void OnClick()
    {
        menu.BeginConfirmation("Sell");
        gameObject.SetActive(false);
    }
}
