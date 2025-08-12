using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public ObstacleData obstacleData;
    public GenerateMap generateMap;

    public float tileSize = 1f;

    void Update()
    {
        for (int row = 0; row < 10; row++)
        {
            for (int col = 0; col < 10; col++)
            {
                int index = row * 10 + col;
                Renderer tileRenderer = generateMap.gridTiles[row, col].GetComponent<Renderer>();

                if (obstacleData.obstacles[index])
                    tileRenderer.material.color = Color.red; // blocked
            }
        }
    }
}
