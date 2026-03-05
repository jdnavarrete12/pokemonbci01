using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PokemonSpawner : MonoBehaviour
{
    public GameObject pokemonPrefab;
    public Tilemap floorTilemap;

    public GameUI ui;

    public int maxPokemon = 3;

    private readonly HashSet<Vector3Int> activeCells = new HashSet<Vector3Int>();
    private readonly Dictionary<Vector3Int, GameObject> cellToObj = new Dictionary<Vector3Int, GameObject>();

    void Start() => FillToMax();
    void Update() => FillToMax();

    void FillToMax()
    {
        while (activeCells.Count < maxPokemon)
        {
            if (!TrySpawnOne()) break;
        }
    }

    bool TrySpawnOne()
    {
        if (pokemonPrefab == null || floorTilemap == null) return false;

        BoundsInt b = floorTilemap.cellBounds;

        for (int i = 0; i < 500; i++)
        {
            var cell = new Vector3Int(Random.Range(b.xMin, b.xMax), Random.Range(b.yMin, b.yMax), 0);

            if (!floorTilemap.HasTile(cell)) continue;
            if (activeCells.Contains(cell)) continue;

            Vector3 worldPos = floorTilemap.GetCellCenterWorld(cell);
            GameObject p = Instantiate(pokemonPrefab, worldPos, Quaternion.identity);

            activeCells.Add(cell);
            cellToObj[cell] = p;
            return true;
        }

        return false;
    }

    public bool TryCollectAtCell(Vector3Int cell)
    {
        if (!activeCells.Contains(cell)) return false;

        activeCells.Remove(cell);

        if (cellToObj.TryGetValue(cell, out GameObject obj))
        {
            if (obj != null)
            {
                PickupFX fx = obj.GetComponent<PickupFX>();

                if (fx != null)
                {
                    fx.PlayAndDestroy();
                }
                else
                {
                    Destroy(obj);
                }
            }

            cellToObj.Remove(cell);
        }

        if (ui != null) ui.AddPokemon(1);

        return true;
    }
}