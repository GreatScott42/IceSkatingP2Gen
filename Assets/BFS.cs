using System.Collections.Generic;
using UnityEngine;

public class BFS : MonoBehaviour
{
    // 0 = camino libre, 1 = muro
    private int[,] grid = new int[10, 10]
    {
        {0,0,1,0,0,0,1,0,0,0},
        {1,0,1,0,1,0,1,0,1,0},
        {0,0,0,0,1,0,0,0,1,0},
        {0,1,1,0,0,1,1,0,0,0},
        {0,0,0,0,0,0,0,1,1,0},
        {1,1,1,1,1,1,0,0,0,0},
        {0,0,0,0,0,1,0,1,0,1},
        {0,1,1,1,0,0,0,1,0,0},
        {0,0,0,1,0,1,0,0,0,1},
        {0,1,0,0,0,0,0,1,0,0}
    };

    //public Vector2Int start = new Vector2Int(0, 0);
    //public Vector2Int exit = new Vector2Int(9, 9);

    void Start()
    {
        
    }

    public void Resolve(Vector2Int start, Vector2Int exit)
    {
        List<Vector2Int> path = BFS_(start, exit);
        if (path != null)
        {
            Debug.Log("Camino encontrado:");
            foreach (var p in path)
                Debug.Log(p);
        }
        else
        {
            Debug.Log("No existe camino.");
        }
    }

    List<Vector2Int> BFS_(Vector2Int start, Vector2Int goal)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        bool[,] visited = new bool[rows, cols];
        Dictionary<Vector2Int, Vector2Int> parent = new Dictionary<Vector2Int, Vector2Int>();

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(start);
        visited[start.x, start.y] = true;

        // Posibles movimientos (arriba, abajo, izquierda, derecha)
        Vector2Int[] directions = {
            new Vector2Int(1,0), new Vector2Int(-1,0),
            new Vector2Int(0,1), new Vector2Int(0,-1)
        };

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            if (current == goal)
                return ReconstruirCamino(parent, start, goal);

            foreach (var dir in directions)
            {
                Vector2Int neighbor = current + dir;

                if (neighbor.x >= 0 && neighbor.x < rows &&
                    neighbor.y >= 0 && neighbor.y < cols &&
                    grid[neighbor.x, neighbor.y] == 0 &&
                    !visited[neighbor.x, neighbor.y])
                {
                    visited[neighbor.x, neighbor.y] = true;
                    parent[neighbor] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }
        return null;
    }

    List<Vector2Int> ReconstruirCamino(Dictionary<Vector2Int, Vector2Int> parent, Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = goal;
        path.Add(current);

        while (current != start)
        {
            current = parent[current];
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
}
