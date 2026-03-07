using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PokemonSpawner : MonoBehaviour
{
    [Header("Spawn Setup")]
    public GameObject pokemonPrefab;
    public Sprite[] pokemonSprites;
    public Sprite[] legendarySprites;
    public Tilemap floorTilemap;
    public Tilemap wallsTilemap;

    [Header("UI")]
    public GameUI ui;

    [Header("Spawn Settings")]
    public int maxPokemon = 3;
    public float legendaryChance = 0.08f;
    public int normalPoints = 1;
    public int legendaryPoints = 5;

    [Header("Legendary FX")]
    public AudioClip legendarySpawnSound;

    private readonly HashSet<Vector3Int> activeCells = new HashSet<Vector3Int>();
    private readonly Dictionary<Vector3Int, GameObject> cellToObj = new Dictionary<Vector3Int, GameObject>();
    private readonly Dictionary<Vector3Int, int> cellToPoints = new Dictionary<Vector3Int, int>();
    private readonly Dictionary<Vector3Int, bool> cellToLegendary = new Dictionary<Vector3Int, bool>();

    void Start()
    {
        FillToMax();
    }

    void Update()
    {
        FillToMax();
    }

    void FillToMax()
    {
        while (activeCells.Count < maxPokemon)
        {
            if (!TrySpawnOne())
                break;
        }
    }

    bool TrySpawnOne()
    {
        if (pokemonPrefab == null || floorTilemap == null) return false;

        BoundsInt bounds = floorTilemap.cellBounds;

        for (int i = 0; i < 500; i++)
        {
            Vector3Int cell = new Vector3Int(
                Random.Range(bounds.xMin, bounds.xMax),
                Random.Range(bounds.yMin, bounds.yMax),
                0
            );

            if (!floorTilemap.HasTile(cell)) continue;
            if (wallsTilemap != null && wallsTilemap.HasTile(cell)) continue;
            if (activeCells.Contains(cell)) continue;

            Vector3 worldPos = floorTilemap.GetCellCenterWorld(cell);
            GameObject p = Instantiate(pokemonPrefab, worldPos, Quaternion.identity);

            SpriteRenderer sr = p.GetComponent<SpriteRenderer>();
            bool isLegendary = Random.value < legendaryChance;

            if (sr != null)
            {
                if (isLegendary && legendarySprites != null && legendarySprites.Length > 0)
                    sr.sprite = legendarySprites[Random.Range(0, legendarySprites.Length)];
                else if (pokemonSprites != null && pokemonSprites.Length > 0)
                    sr.sprite = pokemonSprites[Random.Range(0, pokemonSprites.Length)];
            }

            int points = isLegendary ? legendaryPoints : normalPoints;

            if (isLegendary)
            {
                p.transform.localScale *= 1.15f;

                if (sr != null)
                    sr.color = new Color(1f, 0.95f, 0.65f, 1f);

                if (legendarySpawnSound != null && Camera.main != null)
                    AudioSource.PlayClipAtPoint(legendarySpawnSound, Camera.main.transform.position, 0.8f);

                if (p.GetComponent<LegendaryPulse>() == null)
                    p.AddComponent<LegendaryPulse>();
            }

            activeCells.Add(cell);
            cellToObj[cell] = p;
            cellToPoints[cell] = points;
            cellToLegendary[cell] = isLegendary;
            return true;
        }

        return false;
    }

    public bool TryCollectAtCell(Vector3Int cell, out Sprite collectedSprite, out int points)
    {
        collectedSprite = null;
        points = 0;

        if (!activeCells.Contains(cell)) return false;

        activeCells.Remove(cell);

        bool isLegendary = false;
        if (cellToLegendary.TryGetValue(cell, out bool storedLegendary))
        {
            isLegendary = storedLegendary;
            cellToLegendary.Remove(cell);
        }

        if (cellToObj.TryGetValue(cell, out GameObject obj))
        {
            if (obj != null)
            {
                SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    collectedSprite = sr.sprite;

                    if (ui != null && collectedSprite != null)
                        ui.RegisterCatch(collectedSprite.name, isLegendary);
                }

                PickupFX fx = obj.GetComponent<PickupFX>();

                if (fx != null)
                    fx.PlayAndDestroy();
                else
                    Destroy(obj);
            }

            cellToObj.Remove(cell);
        }

        if (cellToPoints.TryGetValue(cell, out int storedPoints))
        {
            points = storedPoints;
            cellToPoints.Remove(cell);
        }

        return true;
    }
}