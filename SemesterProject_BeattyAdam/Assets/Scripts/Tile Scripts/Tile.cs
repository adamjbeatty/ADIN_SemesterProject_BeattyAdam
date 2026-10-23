using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] bool blocked;
    public Vector2Int pos;

    public bool playerStart;
    public bool enemyStart;

    TileContainerScript mapManager;

    void Awake()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        int x = (int)transform.position.x;
        int z = (int)transform.position.z;

        pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

        if(blocked)
        {
            mapManager.BlockNode(pos);
        }
    }

    void Start()
    {
        
    }
}
