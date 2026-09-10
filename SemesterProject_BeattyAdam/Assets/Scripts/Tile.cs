using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Tilemaps;

public class Tile : MonoBehaviour
{
    public Vector2Int pos;
    public bool walkable;
    public bool explored;
    public bool path;
    public Tile priorTile;

    public Tile(Vector2Int pos, bool walkable)
    {
        this.pos = pos;
        this.walkable = walkable;
    }
}