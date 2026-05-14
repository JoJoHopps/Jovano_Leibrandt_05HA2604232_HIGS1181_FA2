using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth = 12;
    public int gridHeight = 12;
    public float cellSize = 1f;

    [Header("Spawning")]
    public GameObject enemyPrefab;
    public int numberOfEnemies = 5;
    public GameObject playerObject;
    public int safeZoneRadius = 3;

    // Minimum distance between enemies in cells
    public int enemySpacing = 2;

    private List<Vector2Int> occupiedCells = new List<Vector2Int>();

    void Start()
    {
        PlaceEnemies();
    }

    void PlaceEnemies()
    {
        // Mark player safe zone
        Vector2Int playerCell = WorldToGrid(playerObject.transform.position);

        for (int x = -safeZoneRadius; x <= safeZoneRadius; x++)
        {
            for (int y = -safeZoneRadius; y <= safeZoneRadius; y++)
            {
                Vector2Int safeCell = new Vector2Int(
                    playerCell.x + x,
                    playerCell.y + y
                );

                if (IsInsideGrid(safeCell) && !occupiedCells.Contains(safeCell))
                {
                    occupiedCells.Add(safeCell);
                }
            }
        }

        // Place enemies
        int placed = 0;
        int attempts = 0;
        int maxAttempts = 300;

        while (placed < numberOfEnemies && attempts < maxAttempts)
        {
            attempts++;

            int randomX = Random.Range(0, gridWidth);
            int randomY = Random.Range(0, gridHeight);
            Vector2Int randomCell = new Vector2Int(randomX, randomY);

            // Check if this cell is free
            if (!occupiedCells.Contains(randomCell))
            {
                // Place the enemy
                Vector3 worldPos = GridToWorld(randomCell);
                Instantiate(enemyPrefab, worldPos, Quaternion.identity);

                // Mark the enemy cell AND all cells around it as occupied
                // This stops other enemies spawning right next to it
                for (int x = -enemySpacing; x <= enemySpacing; x++)
                {
                    for (int y = -enemySpacing; y <= enemySpacing; y++)
                    {
                        Vector2Int blockedCell = new Vector2Int(
                            randomCell.x + x,
                            randomCell.y + y
                        );

                        if (IsInsideGrid(blockedCell) &&
                            !occupiedCells.Contains(blockedCell))
                        {
                            occupiedCells.Add(blockedCell);
                        }
                    }
                }

                placed++;
                Debug.Log("Enemy placed at: " + worldPos);
            }
        }

        Debug.Log("Total enemies placed: " + placed);
    }

    // Checks if a cell is inside the grid boundaries
    bool IsInsideGrid(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < gridWidth &&
               cell.y >= 0 && cell.y < gridHeight;
    }

    Vector3 GridToWorld(Vector2Int cell)
    {
        float x = (cell.x - gridWidth / 2f) * cellSize + cellSize / 2f;
        float y = (cell.y - gridHeight / 2f) * cellSize + cellSize / 2f;
        return new Vector3(x, y, 0);
    }

    Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / cellSize + gridWidth / 2f);
        int y = Mathf.FloorToInt(worldPos.y / cellSize + gridHeight / 2f);
        return new Vector2Int(x, y);
    }
}