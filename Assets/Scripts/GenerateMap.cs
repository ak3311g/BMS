using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateMap : MonoBehaviour
{ 
    public GameObject gameObjectCube;
    private GameObject mapArena;
    public GameObject[,] gridTiles = new GameObject[10, 10];

    void Awake(){
        mapArena = GameObject.Find("GameArena");
    }

    // Start is called before the first frame update
    void Start()
    {
        for(int i=0;i<10;i++){
            for(int j=0;j<10;j++){
                Vector3 position    = new Vector3(i, 0, j);
                Quaternion rotation = new Quaternion(1, 1, 1, 1);
                
                GameObject cube = Instantiate(gameObjectCube, position, rotation) as GameObject;
                cube.transform.parent = mapArena.transform;
                gridTiles[i,j] = cube;

                // Change more properties here, for example:
                BlockProperties blockProps = cube.GetComponent<BlockProperties>();
                if(blockProps != null){
                    blockProps.setPosition(i,j);
                }
            }
        }
    }
}
