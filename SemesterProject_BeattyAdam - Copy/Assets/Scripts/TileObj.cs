using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.Text;
using UnityEngine.Tilemaps;

public class TileObj
{
    public Vector2Int pos;
    public bool walkable;
    public bool explored;
    public bool path;
    public TileObj priorTile;
   

    public TileObj(Vector2Int pos, bool walkable)
    {
        this.pos = pos;
        this.walkable = walkable;
    }
}