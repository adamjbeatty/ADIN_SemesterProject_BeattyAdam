using System;
using UnityEngine;

[ExecuteAlways]

public class NameManager : MonoBehaviour
{
    public Vector2Int pos = new Vector2Int();
    TileContainerScript mapManager;

    private void Awake()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
    }

    void Update()
    {
        pos.x = Mathf.RoundToInt(transform.position.x);
        pos.y = Mathf.RoundToInt(transform.position.z);

        transform.name = pos.ToString();
    }
}
