using System.Numerics;
using UnityEngine;

public class TileScript : MonoBehaviour
{

    public Camera mainCamera;
    public Transform target; //last or currently hovered tile depending on context

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UnityEngine.Vector3 mousePosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        Ray castRay = mainCamera.ScreenPointToRay(mousePosition);

        //detects if and what the mouse is hovering
        RaycastHit collision;
        if(Physics.Raycast(castRay, out collision))
        {
            //detects if hovered tile is diferent than last hovered tile
            if(target != collision.transform && target != null)
            {
                //lowers no longer hovered tiles
                target.position = new UnityEngine.Vector3(target.position.x, 0f, target.position.z);
            }

            //sets target to current tile
            target = collision.transform;
            target.position = new UnityEngine.Vector3(target.position.x, .25f, target.position.z);
        }
        else
        {
            if(target != null)
            {
                //raises hovered tile
                target.position = new UnityEngine.Vector3(target.position.x, 0f, target.position.z);
                target = null;
            }
        }
        //clicking
        if(target != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame)
        {
            //makes tile red on click
            target.GetComponent<MeshRenderer>().material.color = Color.red;
        }
        
    }
}
