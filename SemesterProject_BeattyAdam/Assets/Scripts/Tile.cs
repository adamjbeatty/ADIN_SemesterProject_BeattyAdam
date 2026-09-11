using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] bool blocked;
    [SerializeField] bool pit;
    public Vector2Int pos;

    TileContainerScript mapManager;

    void Start()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        int x = (int)transform.position.x;
        int z = (int)transform.position.z;

        pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

        if(blocked)
        {
            mapManager.BlockNode(pos);
        }
        if(pit)
        {
            mapManager.BlockNode(pos);
            GetComponentInChildren<MeshRenderer>().enabled = false;
        }
    }
}
