using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{
    [Header("Tilemaps")]
    public Tilemap floorTilemap;
    public Tilemap wallsTilemap;

    [Header("Systems")]
    public PokemonSpawner spawner;
    public SnakeTail tail;
    public GameUI ui;

    [Header("Movement")]
    public float moveInterval = 0.25f;

    private Vector3Int currentCell;
    public Vector3Int currentDirection = Vector3Int.zero;
    private float moveTimer = 0f;

    void Start()
    {
        currentCell = floorTilemap.WorldToCell(transform.position);
        transform.position = floorTilemap.GetCellCenterWorld(currentCell);
    }

    void Update()
    {
        if (ui != null && ui.IsLocked) return;

        HandleInput();

        if (currentDirection == Vector3Int.zero) return;

        moveTimer += Time.deltaTime;

        if (moveTimer >= moveInterval)
        {
            moveTimer = 0f;
            MoveOneStep();
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            currentDirection = Vector3Int.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            currentDirection = Vector3Int.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            currentDirection = Vector3Int.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            currentDirection = Vector3Int.right;
    }

    void MoveOneStep()
    {
        Vector3Int targetCell = currentCell + currentDirection;

        if (floorTilemap != null && !floorTilemap.HasTile(targetCell))
            return;

        if (wallsTilemap != null && wallsTilemap.HasTile(targetCell))
            return;

        Vector3Int previousCell = currentCell;
        currentCell = targetCell;
        transform.position = floorTilemap.GetCellCenterWorld(currentCell);

        if (tail != null)
        {
            bool hitTail = tail.OnPlayerMoved(previousCell, currentCell);

            if (hitTail)
            {
                if (ui != null)
                    ui.ShowLose();

                return;
            }
        }

        if (spawner != null)
        {
            Sprite collectedSprite;
            bool collected = spawner.TryCollectAtCell(currentCell, out collectedSprite);

            if (collected && tail != null)
            {
                tail.AddSegment(currentCell, collectedSprite);
            }
        }
    }
}