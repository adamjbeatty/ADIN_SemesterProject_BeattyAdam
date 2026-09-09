using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;

public class TileContainerScript : MonoBehaviour
{
    [SerializeField] Vector2Int gridSize;
    [SerializeField] int unitGridSize;
    public int UnitGridSize {get { return unitGridSize;}}
    Dictionary<Vector3Int, Tile> grid = new Dictionary<Vector3Int, Tile>();
    Dictionary<Vector3Int, Tile> Grid { get { return grid;}}



    void Awake()
    {
        for(int x = 0; x < gridSize.x; x++)
        {
            
        }
    }

    public Camera mainCamera;
    public Transform target; //last or currently hovered tile depending on context


    // Update is called once per frame
    void Update()
    {
        UnityEngine.Vector3 mousePosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        Ray castRay = mainCamera.ScreenPointToRay(mousePosition);

        //detects if and what the mouse is hovering
        RaycastHit collision;
        if(Physics.Raycast(castRay, out collision))
        {
            if(collision.transform.tag == "Tile")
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
    }
}
