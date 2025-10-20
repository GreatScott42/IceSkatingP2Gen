using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HillClimber : MonoBehaviour
{
    // Start is called before the first frame update
    int[,] m;
    void Start()
    {
        m = GameObject.Find("laberinto").GetComponent<prim>().getMaze();
        //Vector2Int start = new Vector2Int(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
