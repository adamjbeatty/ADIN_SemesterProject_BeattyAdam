using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Tilemaps;

public class Tile : MonoBehaviour
{
    public Vector2Int pos;

    public Tile(Vector2Int pos)
    {
        this.pos = pos;
    }
}