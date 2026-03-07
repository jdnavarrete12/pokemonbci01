using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PokemonSpawner : MonoBehaviour
{
    [Header("Spawn Setup")]
    public GameObject pokemonPrefab;
    public Sprite[] pokemonSprites;
    public Tilemap floorTilemap;
    public Tilemap wallsTilemap;

    [Header("UI")]
    public GameUI ui;

    [Header("Spawn Settings")]
    public int maxPokemon = 3;

    private readonly HashSet<Vector3Int> activeCells = new HashSet<Vector3Int>();
    private readonly Dictionary<Vector3Int, GameObject> cellToObj = new Dictionary<Vector3Int, GameObject>();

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
            if (sr != null && pokemonSprites != null && pokemonSprites.Length > 0)
            {
                sr.sprite = pokemonSprites[Random.Range(0, pokemonSprites.Length)];
            }

            activeCells.Add(cell);
            cellToObj[cell] = p;
            return true;
        }

        return false;
    }

    public bool TryCollectAtCell(Vector3Int cell, out Sprite collectedSprite)
    {
        collectedSprite = null;

        if (!activeCells.Contains(cell)) return false;

        activeCells.Remove(cell);

        if (cellToObj.TryGetValue(cell, out GameObject obj))
        {
            if (obj != null)
            {
                SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null)
                    collectedSprite = sr.sprite;

                PickupFX fx = obj.GetComponent<PickupFX>();

                if (fx != null)
                    fx.PlayAndDestroy();
                else
                    Destroy(obj);
            }

            cellToObj.Remove(cell);
        }

        if (ui != null)
            ui.AddPokemon(1);

        return true;
    }
}