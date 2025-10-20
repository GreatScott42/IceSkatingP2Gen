using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class prim : MonoBehaviour
{
    public int width = 21;
    public int height = 21;

    private int[,] maze;
    private List<Vector2Int> walls = new List<Vector2Int>();

    public GameObject wll;

    public Stack<Vector2Int> posiblesCaminos = new Stack<Vector2Int>();

    Vector2Int s = new(0, 5);
    Vector2Int e = new(20, 10);
    void Start()
    {
        maze = GenerateMaze(width, height);
        PrintMaze(maze);
    }
    public int[,] getMaze()
    {
        return maze;
    }

    int[,] GenerateMaze(int w, int h)
    {
        
        int[,] m = new int[w, h];
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                m[x, y] = 1;

        
        Vector2Int start = new Vector2Int(Random.Range(1, w - 1), Random.Range(1, h - 1));
        if (start.x % 2 == 0) start.x--;
        if (start.y % 2 == 0) start.y--;

        //primer celda
        m[start.x, start.y] = 0;
        AddWalls(start, m, w, h);

        // Algoritmo de Prim
        while (walls.Count > 0)
        {
            int randIndex = Random.Range(0, walls.Count);
            Vector2Int wall = walls[randIndex];
            walls.RemoveAt(randIndex);

            Vector2Int opposite = GetOppositeCell(wall, m);

            if (IsInside(opposite, w, h) && m[opposite.x, opposite.y] == 1)
            {
                m[wall.x, wall.y] = 0;         // abrir la pared
                m[opposite.x, opposite.y] = 0; // abrir la celda opuesta
                AddWalls(opposite, m, w, h);
            }
        }

        //start
        m[0, 5] = 0;
        //exit
        m[20, 10] = 0;

        return m;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            HillClimer(maze);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    void HillClimer(int[,] m)
    {
        //
        //hillClimbing
        //                
        Instantiate(wll, new(0, 0, 5), Quaternion.identity).GetComponent<MeshRenderer>().material.color = Color.red;
        
        int valorActual = Fitness(s, e);
        Vector2Int[] posiblesMovs =
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };
        List<Vector2Int> vecinos = new List<Vector2Int>();
        foreach (var d in posiblesMovs)
        {
            //cerrar callejones sin salida
            Vector2Int posibleVec = new Vector2Int(s.x, s.y) + d;
            if (IsInside(posibleVec, 21, 21) && m[posibleVec.x, posibleVec.y] == 0)
            {                
                vecinos.Add(posibleVec);
                //
                posiblesCaminos.Push(posibleVec);
                Debug.Log("camino:"+posibleVec);
            } else if (IsInside(posibleVec, 21, 21))
            {
                m[posibleVec.x, posibleVec.y] = 1;
            }
        }
        Dictionary<int, Vector2Int> valoresVecinos = new Dictionary<int, Vector2Int>();
        foreach (Vector2Int d in vecinos)
        {

            int fit = Fitness(d, e);
            
            if (!valoresVecinos.ContainsKey(fit))
            {
                valoresVecinos.Add(fit, d);
            }
            //valoresVecinos.Add(Fitness(d, e), d);
        }
        Debug.Log("mejor valor inicial:0,5, fitness:" + valorActual);
        Debug.Log("mejor valor final:" + valoresVecinos.Keys.Min());
        int menor = valoresVecinos.Keys.Min();
        Vector2Int menorV = valoresVecinos[menor];

        Instantiate(wll, new(menorV.x, 0, menorV.y), Quaternion.identity).GetComponent<MeshRenderer>().material.color = Color.blue;

        //menorV = posiblesCaminos.Pop();

        if (valorActual>menor)
        {
            s = menorV;
        }
        else
        {

            Vector2Int[] direcciones = {
                Vector2Int.up,
                Vector2Int.down,
                Vector2Int.left,
                Vector2Int.right
            };
            menorV = menorV + direcciones[Random.Range(0, direcciones.Length)];
            if (IsInside(menorV, 21, 21) && m[menorV.x, menorV.y] == 0)
            {
                s = menorV;
            }

        }

    }

    int Fitness(Vector2Int pos, Vector2Int exit)
    {
        return (int)Vector2Int.Distance(exit,pos);
    }

    void AddWalls(Vector2Int cell, int[,] m, int w, int h)
    {
        Vector2Int[] dirs = {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };

        foreach (var d in dirs)
        {
            Vector2Int wallPos = cell + d;
            if (IsInside(wallPos, w, h) && m[wallPos.x, wallPos.y] == 1 && !walls.Contains(wallPos))
            {
                walls.Add(wallPos);
            }
        }
    }

    Vector2Int GetOppositeCell(Vector2Int wall, int[,] m)
    {        
        if (wall.x % 2 == 0)
            return m[wall.x - 1, wall.y] == 0 ? new Vector2Int(wall.x + 1, wall.y) : new Vector2Int(wall.x - 1, wall.y);
        else
            return m[wall.x, wall.y - 1] == 0 ? new Vector2Int(wall.x, wall.y + 1) : new Vector2Int(wall.x, wall.y - 1);
    }

    bool IsInside(Vector2Int pos, int w, int h)
    {
        return pos.x > 0 && pos.x < w - 1 && pos.y > 0 && pos.y < h - 1;
    }

    void PrintMaze(int[,] m)
    {
        string output = "";
        string finalMaze = "";
        for (int y = height - 1; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                if (m[x,y]==1)
                {
                    Instantiate(wll,new Vector3(x,0,y),Quaternion.identity);
                }
                output += m[x, y] == 1 ? "1" : "0";
                finalMaze += m[x, y] == 1 ? "|":" ";
            }
            output += "\n";
            finalMaze += "\n";
        }
        Debug.Log(output);
        output += "\n" + finalMaze;
        File.WriteAllText(Application.dataPath + "/Primmaze.txt", output);
    }
}
