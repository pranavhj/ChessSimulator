using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Square : MonoBehaviour
{

    public GameObject pieceOverSquare;
    public bool whiteOrBlack;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void setPieceOverSquare(GameObject obj) 
    {
        pieceOverSquare = obj;
    }

    public GameObject getPieceOverSquare() 
    {
        return pieceOverSquare;
    }


}
