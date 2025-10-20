using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class genDungeon : MonoBehaviour
{
    // Start is called before the first frame update
    //private int[,] grid;
    private int size;
    private int walls;
    private GameObject door;
    private GameObject key;    
    private GameObject player;
    /*private Vector2Int playerPos;
    private Vector2Int keyPos;
    private Vector2Int doorPos;
    private Vector2Int playerPosOG;*/
    public GameObject wall;
    private bool hasKey;
    private bool win;
    private BFS solver;
    ////int hasSolution = 0;
    ////int hasNot = 0;
    //float distancePlayerKey;
    //float distanceKeyDoor;
    gridLvl currentLvl;
    int seed = 12345; 
    
    class gridLvl
    {
        public int[,] grid;
        public Vector2Int playerPos;
        public Vector2Int keyPos;
        public Vector2Int doorPos;
        public Vector2Int playerPosOG;
        public float distancePlayerKey;
        public float distanceKeyDoor;
        public float fitness;
        public gridLvl Clone()
        {
            gridLvl c = new gridLvl();
            c.grid = (int[,])this.grid.Clone();
            c.playerPos = this.playerPos;
            c.keyPos = this.keyPos;
            c.doorPos = this.doorPos;
            c.playerPosOG = this.playerPosOG;
            c.distancePlayerKey = this.distancePlayerKey;
            c.distanceKeyDoor = this.distanceKeyDoor;
            return c;
        }
    };
    gridLvl generateLvl()
    {
        int wallz = walls;
        gridLvl grid0 = new gridLvl();
        grid0.grid = new int[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (i == 0 || j == 0 || i == size - 1 || j == size - 1)
                {
                    grid0.grid[i, j] = 1;
                }
                else
                {
                    grid0.grid[i, j] = 0;
                }
            }
        }
        //1pared-2puerta-3llave-4jugador
        while (wallz > 0)
        {
            int c = Random.Range(1, size - 1);
            int d = Random.Range(1, size - 1);
            grid0.grid[c, d] = 1;
            wallz--;
        }
        int x = Random.Range(1, size - 2);
        int y = Random.Range(1, size - 2);
        grid0.grid[x, y] = 2;
        int a = Random.Range(1, size - 2);
        int b = Random.Range(1, size - 2);
        while (a == x || y == b)
        {
            a = Random.Range(1, size - 2);
            b = Random.Range(1, size - 2);
        }
        grid0.grid[a, b] = 3;
        int e = Random.Range(1, size - 2);
        int f = Random.Range(1, size - 2);
        while (a == e || y == f)
        {
            e = Random.Range(1, size - 2);
            f = Random.Range(1, size - 2);
        }
        grid0.grid[e, f] = 4;
        grid0.playerPos = new Vector2Int(e, f);
        grid0.keyPos = new Vector2Int(a, b);
        grid0.doorPos = new Vector2Int(x, y);
        grid0.playerPosOG = grid0.playerPos;
        grid0.distancePlayerKey = Vector2Int.Distance(grid0.playerPos, grid0.keyPos);
        grid0.distanceKeyDoor = Vector2Int.Distance(grid0.doorPos, grid0.keyPos);
        return grid0;
    }
    public TMP_InputField seed1;
    public TMP_InputField tama;
    public TMP_InputField paredees;
    public TMP_InputField stepss;
    int steps;

    void Start()
    {
        //Random.InitState(seed);
        
    }    
    public void empezar()
    {
        steps = int.Parse(stepss.text);
        int s = int.Parse(seed1.text);
        
        Random.InitState(s);
        win = false;
        hasKey = false;
        //10,20 20,140
        size = int.Parse(tama.text);
        walls = int.Parse(paredees.text);
        currentLvl = generateLvl();
        buildLvl(currentLvl.grid);
    }
    void buildLvl(int[,] grid)
    {
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {                
                if (grid[i, j] == 1)
                {
                    Instantiate(wall, new Vector3(i, j, 0), Quaternion.identity);
                }
                else if (grid[i, j] == 2)
                {
                    door = Instantiate(wall, new Vector3(i, j, 0), Quaternion.identity);
                    door.GetComponent<MeshRenderer>().material.color = Color.red;
                }
                else if (grid[i, j] == 3)
                {
                    key = Instantiate(wall, new Vector3(i, j, 0), Quaternion.identity);
                    key.GetComponent<MeshRenderer>().material.color = Color.yellow;
                }
                else if (grid[i, j] == 4)
                {
                    player = Instantiate(wall, new Vector3(i, j, 0), Quaternion.identity);
                    player.GetComponent<MeshRenderer>().material.color = Color.blue;
                    player.name = "player";
                }
            }            
        }
    }
    //muta posiciones jugador, llave y puerta
    gridLvl evolutionStrategy()
    {
        List<gridLvl> poblacion = new List<gridLvl>();
        int parents = 2;
        int children = 5; 
        for (int i = 0; i < parents; i++)
        {
            gridLvl padre = generateLvl();
            padre.fitness = Fitness(padre);
            poblacion.Add(padre);
        }

        List<gridLvl> offspring = new List<gridLvl>();
        for (int i = 0; i < children; i++)
        {
            gridLvl parent = poblacion[Random.Range(0,parents)];
            gridLvl child = genHillClimbing(parent);
            child.fitness = Fitness(child);
            offspring.Add(child);
        }
        poblacion.AddRange(offspring);
        gridLvl best = poblacion.OrderByDescending(x => x.fitness).First();
        Debug.Log("fitness evolution strategy");
        foreach (gridLvl a in poblacion)
        {
            Debug.Log(a.fitness);
        }
        Debug.Log("bestFitnessES" + best.fitness);
        
        return best;
    }
    //cambia muros
    IEnumerator delayTime(int seconds)
    {
        yield return new WaitForSeconds(seconds);
        rebuild(currentLvl);
    }
    gridLvl hillClimbing(gridLvl first)
    {
        float fitnessActual = Fitness(first);
        //List<gridLvl> vecinos = new List<gridLvl>();
        //List<float> fitnessVec = new List<float>();
        //Dictionary<float,gridLvl> vec = new Dictionary<float,gridLvl>();
        Debug.Log("hillClimbingFitnessFirst"+fitnessActual);
        List<KeyValuePair<float, gridLvl>> vec = new List<KeyValuePair<float, gridLvl>>();
        for (int i = 0; i < 10; i++)
        {
            gridLvl vecino;
            vecino = genHillClimbing(first);
            float f = Fitness(vecino);
            //vec.Add(Fitness(vecino),vecino);
            vec.Add(new KeyValuePair<float, gridLvl>(f, vecino));
        }
        float maxFitness = vec.Max(x => x.Key);
        gridLvl best = vec.First(x => x.Key == maxFitness).Value;
        Debug.Log("hillClimbingFitnessBest" + maxFitness);
        return maxFitness >= fitnessActual?best:first;
    }
    gridLvl genHillClimbing(gridLvl original)
    {
        gridLvl newGrid = original.Clone();
        for (int i=0;i<steps;i++)
        {
            Vector2Int wall = new Vector2Int(Random.Range(1, size - 1), Random.Range(1, size - 1));
            Vector2Int newWall = new Vector2Int(Random.Range(1, size - 1), Random.Range(1, size - 1));
            do
            {
                wall = new Vector2Int(Random.Range(1, size - 1), Random.Range(1, size - 1));
            } while (original.grid[wall.x, wall.y] != 1);
            do
            {
                newWall = new Vector2Int(Random.Range(1, size - 1), Random.Range(1, size - 1));
            } while (original.grid[newWall.x, newWall.y] != 0);

            newGrid.grid[wall.x, wall.y] = 0;
            newGrid.grid[newWall.x, newWall.y] = 1;
        }
        
        return newGrid;
    }
    void rebuild(gridLvl current)
    {
        foreach (GameObject a in GameObject.FindGameObjectsWithTag("Finish"))
        {
            Destroy(a);
        }
        buildLvl(current.grid);
    }
    float Fitness(gridLvl grid)
    {
        int hasSolution = 0;
        int hasNot = 0;
        for (int i = 0; i < 10; i++)
        {
            hasKey = false;
            win = false;
            if (Resolve(grid))
            {
                hasSolution++;
            }
            else
            {
                hasNot++;
            }
        }
        float solvable = hasSolution>0?30f:0f;
        float fitnessValue = (solvable + grid.distanceKeyDoor + grid.distancePlayerKey) / 50f;
        Debug.Log("Fitness:"+fitnessValue);
        return fitnessValue<0?0:fitnessValue;
    }
    bool Resolve(gridLvl grid)
    {        
        Dictionary<int, Vector2Int> moves = new Dictionary<int, Vector2Int>();
        int movesCount = 0;
        Vector2Int[] d =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };        
        while (grid.playerPos != grid.keyPos &&movesCount<100&&hasKey == false)
        {
            Vector2Int m = d[Random.Range(0, d.Length)];            
            MovePlayer(m,grid);
            moves.Add(movesCount, m);
            movesCount++;
        }
        while (grid.playerPos != grid.doorPos && movesCount < 300 && hasKey == true&&!win)
        {
            Vector2Int m = d[Random.Range(0, d.Length)];
            MovePlayer(m,grid);
            moves.Add(movesCount, m);
            movesCount++;
        }
        if (win)
        {            
            Debug.Log("Solucion");
            resetLvl(grid);
            return true;
        }
        else
        {
            Debug.Log("Solucion talvez");
            resetLvl(grid);                      
            return false;
        }        
    }
    
    void MovePlayer(Vector2Int dir, gridLvl grid)
    {
        while (grid.grid[grid.playerPos.x+dir.x, grid.playerPos.y+dir.y]!=1)
        {
            if (grid.grid[grid.playerPos.x + dir.x, grid.playerPos.y + dir.y] == 3)
            {
                grid.grid[grid.playerPos.x, grid.playerPos.y] = 0;
                grid.grid[grid.playerPos.x+dir.x, grid.playerPos.y+dir.y] = 4;
                grid.playerPos +=dir;
                player.transform.position = new Vector3(grid.playerPos.x, grid.playerPos.y, 0);
                hasKey = true;
                key.SetActive(false);
            }
            else if (grid.grid[grid.playerPos.x +dir.x, grid.playerPos.y+dir.y] == 2 && hasKey == true)
            {
                grid.grid[grid.playerPos.x, grid.playerPos.y] = 0;
                grid.grid[grid.playerPos.x + dir.x, grid.playerPos.y + dir.y] = 4;
                grid.playerPos +=dir;
                player.transform.position = new Vector3(grid.playerPos.x, grid.playerPos.y, 0);
                door.SetActive(false);
                win = true;                
            }
            else if (grid.grid[grid.playerPos.x + dir.x, grid.playerPos.y + dir.y] == 2 && hasKey == false)
            {
                break;
            }
            else if (grid.grid[grid.playerPos.x + dir.x, grid.playerPos.y + dir.y] == 0)
            {
                grid.grid[grid.playerPos.x, grid.playerPos.y] = 0;
                grid.grid[grid.playerPos.x + dir.x, grid.playerPos.y + dir.y] = 4;
                grid.playerPos += dir;
                player.transform.position = new Vector3(grid.playerPos.x, grid.playerPos.y, 0);
            }
            
        }
    }
    void resetLvl(gridLvl grid)
    {
        key.SetActive(true);
        door.SetActive(true);
        grid.grid[grid.playerPos.x, grid.playerPos.y] = 0;
        grid.playerPos = grid.playerPosOG;
        player.transform.position = new Vector3(grid.playerPos.x, grid.playerPos.y, 0);
        grid.grid[grid.playerPos.x, grid.playerPos.y] = 4;
        grid.grid[grid.keyPos.x, grid.keyPos.y] = 3;
        grid.grid[grid.doorPos.x, grid.doorPos.y] = 2;
        hasKey = false;
        win = false;
    }
    void newLvl()
    {
        SceneManager.LoadScene("SampleScene");
        var logEntries = System.Type.GetType("UnityEditor.LogEntries, UnityEditor.dll");
        MethodInfo clearMethod = logEntries.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        clearMethod.Invoke(null, null);
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            currentLvl = hillClimbing(currentLvl);
            StartCoroutine(delayTime(1));
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            currentLvl = evolutionStrategy();
            StartCoroutine(delayTime(1));
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            Resolve(currentLvl);
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            resetLvl(currentLvl);
        }
        if (win)
        {
            Debug.Log("GOLAZO");
            win = false;            
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            MovePlayer(Vector2Int.left,currentLvl);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            MovePlayer(Vector2Int.right,currentLvl);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            MovePlayer(Vector2Int.up,currentLvl);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            MovePlayer(Vector2Int.down,currentLvl);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            newLvl();
        }
            
    }
}
