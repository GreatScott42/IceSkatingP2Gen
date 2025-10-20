using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Laberinto : MonoBehaviour
{
    // Start is called before the first frame update
    public int size;
    public int[,] grid;
    int end;
    void Start()
    {
        transform.position = new Vector3(5,5,-10);
        end = 0;
        size = 20;
        grid = new int[size, size];
        string log="";

        for (int i = 0;i<size;i++)
        {
            for (int j = 0; j < size; j++)
            {
                grid[i,j] = 1;                
            }            
        }

        Vector2 start = new(0, Random.Range(1, size - 2));
        Vector2 exit = new(Random.Range(1, size - 2),0);

        grid[(int)start.x, (int)start.y] = 2;
        grid[(int)exit.x, (int)exit.y] = 2;

        


        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                log += grid[i, j];
            }
            log += "\n";
        }

        File.WriteAllText(Application.dataPath + "/maze.txt", log);
    }

    // Update is called once per frame
    void Update()
    {
        //Vector3 pos = new Vector3(GameObject.Find("player").transform.position.x, GameObject.Find("player").transform.position.y,-10);
        //transform.position = pos;
    }
}
