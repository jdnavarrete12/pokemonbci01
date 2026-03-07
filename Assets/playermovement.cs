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
    public int tailPenalty = 3;

    [Header("Tail Collision Accessibility")]
    public float tailHitCooldown = 2f;
    public int scorePenalty = 2;
    public AudioClip tailHitSound;

    private Vector3Int currentCell;
    public Vector3Int currentDirection = Vector3Int.zero;
    private float moveTimer = 0f;

    private float tailCooldownTimer = 0f;

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        currentCell = floorTilemap.WorldToCell(transform.position);
        transform.position = floorTilemap.GetCellCenterWorld(currentCell);

        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalColor = sr.color;
    }

    void Update()
    {
        if (ui != null && ui.IsLocked) return;

        HandleKeyboardInput();

        if (tailCooldownTimer > 0f)
        {
            tailCooldownTimer -= Time.deltaTime;
            UpdateCooldownVisual();
        }
        else
        {
            ResetCooldownVisual();
        }

        if (currentDirection == Vector3Int.zero) return;

        moveTimer += Time.deltaTime;

        if (moveTimer >= moveInterval)
        {
            moveTimer = 0f;
            MoveOneStep();
        }
    }

    void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            TrySetDirection(Vector3Int.up);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            TrySetDirection(Vector3Int.down);
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            TrySetDirection(Vector3Int.left);
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            TrySetDirection(Vector3Int.right);
    }

    public void TrySetDirection(Vector3Int newDirection)
    {
        if (currentDirection != Vector3Int.zero && currentDirection + newDirection == Vector3Int.zero)
            return;

        currentDirection = newDirection;
    }

    void MoveOneStep()
    {
        Vector3Int targetCell = currentCell + currentDirection;

        if (floorTilemap != null && !floorTilemap.HasTile(targetCell))
            return;

        if (wallsTilemap != null && wallsTilemap.HasTile(targetCell))
            return;

        // Tail collision = penalty, with cooldown protection
        if (tail != null && tail.ContainsCell(targetCell))
        {
            if (tailCooldownTimer <= 0f)
            {
                tail.RemoveSegments(tailPenalty);

                if (ui != null)
                    ui.RemoveScore(scorePenalty);

                if (tailHitSound != null && Camera.main != null)
                    AudioSource.PlayClipAtPoint(tailHitSound, Camera.main.transform.position, 0.9f);

                tailCooldownTimer = tailHitCooldown;
            }

            return;
        }

        Vector3Int previousCell = currentCell;
        currentCell = targetCell;
        transform.position = floorTilemap.GetCellCenterWorld(currentCell);

        if (tail != null)
            tail.Advance(previousCell);

        if (spawner != null)
        {
            Sprite collectedSprite;
            int points;
            bool collected = spawner.TryCollectAtCell(currentCell, out collectedSprite, out points);

            if (collected)
            {
                if (ui != null)
                    ui.AddScore(points);

                if (tail != null)
                    tail.AddSegment(currentCell, collectedSprite);
            }
        }
    }

    void UpdateCooldownVisual()
    {
        if (sr == null) return;

        // Stronger red-white flashing
        float pulse = Mathf.Abs(Mathf.Sin(Time.time * 18f));
        Color flashColor = Color.Lerp(new Color(1f, 0.2f, 0.2f, 1f), Color.white, pulse);
        sr.color = flashColor;
    }

    void ResetCooldownVisual()
    {
        if (sr == null) return;
        sr.color = originalColor;
    }
}