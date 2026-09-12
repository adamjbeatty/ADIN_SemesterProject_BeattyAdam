using UnityEngine;

public class Unit : MonoBehaviour
{
    
    public Vector2Int pos;
    TileContainerScript mapManager;

    void Start()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        int x = (int)transform.position.x;
        int z = (int)transform.position.z;

        pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

        mapManager.AllTiles[pos].walkable = false;
    }
}
