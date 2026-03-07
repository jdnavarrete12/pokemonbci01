using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SnakeTail : MonoBehaviour
{
    public GameObject segmentPrefab;
    public Tilemap floorTilemap;

    private readonly List<Vector3Int> segmentCells = new List<Vector3Int>();
    private readonly List<Transform> segmentObjects = new List<Transform>();

    public bool ContainsCell(Vector3Int cell)
    {
        return segmentCells.Contains(cell);
    }

    public void Advance(Vector3Int previousPlayerCell)
    {
        if (segmentCells.Count == 0) return;

        for (int i = segmentCells.Count - 1; i > 0; i--)
        {
            segmentCells[i] = segmentCells[i - 1];
        }

        segmentCells[0] = previousPlayerCell;
        RefreshVisuals();
    }

    public void AddSegment(Vector3Int playerCell, Sprite spriteToUse)
    {
        Vector3Int spawnCell = playerCell;

        if (segmentCells.Count > 0)
            spawnCell = segmentCells[segmentCells.Count - 1];

        segmentCells.Add(spawnCell);

        Vector3 worldPos = floorTilemap.GetCellCenterWorld(spawnCell);
        GameObject seg = Instantiate(segmentPrefab, worldPos, Quaternion.identity);

        SpriteRenderer sr = seg.GetComponent<SpriteRenderer>();
        if (sr != null && spriteToUse != null)
            sr.sprite = spriteToUse;

        segmentObjects.Add(seg.transform);
        RefreshVisuals();
    }

    public void RemoveSegments(int count)
    {
        int removeCount = Mathf.Min(count, segmentCells.Count);

        for (int i = 0; i < removeCount; i++)
        {
            int lastIndex = segmentCells.Count - 1;

            segmentCells.RemoveAt(lastIndex);

            if (segmentObjects[lastIndex] != null)
                Destroy(segmentObjects[lastIndex].gameObject);

            segmentObjects.RemoveAt(lastIndex);
        }

        RefreshVisuals();
    }

    void RefreshVisuals()
    {
        for (int i = 0; i < segmentObjects.Count; i++)
        {
            if (segmentObjects[i] != null)
            {
                segmentObjects[i].position = floorTilemap.GetCellCenterWorld(segmentCells[i]);
            }
        }
    }
}