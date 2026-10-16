using UnityEngine;

public class DestroyButton : MenuButtonScript
{
    public override void OnClick()
    {
        menu.BeginConfirmation("Destroy");
        gameObject.SetActive(false);
    }
}
