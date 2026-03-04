using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{
    [Header("Tilemaps")]
    public Tilemap floorTilemap;     // walkable cells (must be painted)
    public Tilemap wallsTilemap;     // blocked cells (must be painted)
    public PokemonSpawner spawner;   // spawns + collects

    private Vector3Int currentCell;

    void Start()
    {
        // Start on the nearest floor cell center
        currentCell = floorTilemap.WorldToCell(transform.position);
        transform.position = floorTilemap.GetCellCenterWorld(currentCell);

        // Try collect immediately in case spawn is on start cell
        if (spawner != null) spawner.TryCollectAtCell(currentCell);
    }

    void Update()
    {
        Vector3Int dir = Vector3Int.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) dir = Vector3Int.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) dir = Vector3Int.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) dir = Vector3Int.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) dir = Vector3Int.right;

        if (dir == Vector3Int.zero) return;

        Vector3Int targetCell = currentCell + dir;

        // Must be walkable
        if (floorTilemap != null && !floorTilemap.HasTile(targetCell))
            return;

        // Must not be a wall
        if (wallsTilemap != null && wallsTilemap.HasTile(targetCell))
            return;

        // Move to cell center
        currentCell = targetCell;
        transform.position = floorTilemap.GetCellCenterWorld(currentCell);

        // Collect if pokemon exists on this cell
        if (spawner != null) spawner.TryCollectAtCell(currentCell);
    }
}