using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockProperties : MonoBehaviour
{
    public bool blocked = false;
    
    public Coordinate unitPosition;

    public void setPosition(float x, float y){
        unitPosition = new Coordinate(x,y);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
