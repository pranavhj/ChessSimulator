using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceGOImpl : MonoBehaviour
{
    private static List<List<GameObject>> squares;    //so that we can change colors
    public BoxCollider2D collider2D1 = null;
    protected Color color;

    Material material_selected;


    private static List<List<GameObject>> pieces;


    List<Coordinates2D> movesCache;

    private bool pickUp = false;
    private Vector3 pickUpLocation;

    private ChessBoardConfig _configuration;

    protected ChessBoardConfig configuration
    {
        get => _configuration;
        set
        {
            if (value == null)
            {
                helper.DebugLogWithTS("Found null setter");
            }
            _configuration = value;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        helper.DebugLogWithTS("Adding 2d collider to " + gameObject.name);

        collider2D1 = gameObject.AddComponent<BoxCollider2D>();

        helper.DebugLogWithTS("setting trigger 2d collider to " + gameObject.name);
        collider2D1.isTrigger = true;

        material_selected = Resources.Load<Material>("black_selected");


    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void setColor(Color color)
    {
        this.color = color;
    }


    private void OnMouseExit()
    {

       

        //helper.DebugLogWithTS("OnMouseExit " + gameObject.name + "clicked " + this.color + gameObject.name + "  " + color);


        List<Coordinates2D> moves = movesCache;

        //make sqaures change color;

        if (moves == null)
            return;

        for (int i = 0; i < moves.Count; i++)
        {
            GameObject squareGO = getSqaureGameObjectFromChessCoord(helper.convertCoordinates2DToVector3(moves[i]));

            MeshRenderer meshRenderer = squareGO.GetComponent<MeshRenderer>();

            Square square = squareGO.GetComponent<Square>();

            if (!square.whiteOrBlack)
                meshRenderer.material = Resources.Load<Material>("black");
            else if (square.whiteOrBlack)
                meshRenderer.material = Resources.Load<Material>("white");

        }

        //helper.DebugLogWithTS("OnMouseExit " + gameObject.name + "clicked done" + gameObject.name + "  " + color);
    }


    private void OnMouseExitFromCode()
    {
/*
        if (CurrentColor.getCurrentColor() == color)
        {
            helper.DebugLogWithTS("OnMouseExit getCurrentColor== color   CurrentColor " + CurrentColor.getCurrentColor());
            return;
        }*/

        OnMouseExit();
    }



    private void OnMouseUp()
    {

        if (CurrentColor.getCurrentColor() != color)
        {
            //helper.DebugLogWithTS("OnMouseUp getCurrentColor!= color   CurrentColor " + CurrentColor.getCurrentColor() +" "+ gameObject.name + "  " + color) ;
            return;
        }

        //helper.DebugLogWithTS("GameObject OnMouseUp " + gameObject.name + "clicked");

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        bool newGoodPositionFound = false;

        for (int i = 0; movesCache!= null && i < movesCache.Count; i++) 
        {
            Vector3 moveV3d = helper.convertCoordinates2DToVector3(movesCache[i]);

            //helper.DebugLogWithTS("OnMouseUp i, moveV3d, pickUpLoc, mouse " + i + " " + moveV3d + " " + pickUpLocation + " " + mousePosition + " "+ helper.rootSquareDistance(mousePosition, moveV3d) + " " + helper.rootSquareDistance(mousePosition, pickUpLocation) + " " + gameObject.name + "  " + color);
            if (   helper.rootSquareDistance(mousePosition,moveV3d) < helper.rootSquareDistance(mousePosition, pickUpLocation)   &&    helper.rootSquareDistance(mousePosition, moveV3d)<0.25) 
            {

                //helper.DebugLogWithTS(" OnMouseUp  newGoodPositionFound == true " + new Vector3(moveV3d.x, moveV3d.y, 1) + " " + gameObject.name + "  " + color);
                moveToLocation(helper.getChessCoordFromLocation(new Vector3(moveV3d.x, moveV3d.y, 1)), pickUpLocation);
                
                newGoodPositionFound = true;
                

                 


                break;
            }
        }

        if (newGoodPositionFound == false) 
        {
            //helper.DebugLogWithTS(" OnMouseUp  newGoodPositionFound == false " + new Vector3((int)pickUpLocation.x, (int)pickUpLocation.y, 1) + " " + gameObject.name + "  " + color);
            moveToLocation(helper.getChessCoordFromLocation(new Vector3(pickUpLocation.x, pickUpLocation.y, 1)),  pickUpLocation);
        }
        pickUp = false;
        
        OnMouseExitFromCode();

        movesCache = null;

    }


    private void OnMouseDrag()
    {
        //helper.DebugLogWithTS("GameObject OnMouseDrag " + gameObject.name + "clicked");

        if (CurrentColor.getCurrentColor() != color)
        {
            //helper.DebugLogWithTS("OnMouseDrag getCurrentColor!= color   CurrentColor " + CurrentColor.getCurrentColor());
            return;
        }
        if (pickUp == true)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            gameObject.transform.position = new Vector3(mousePosition.x, mousePosition.y, 1);

            //helper.DebugLogWithTS("GameObject OnMouseDrag " + mousePosition);
        }
    }


    private void OnMouseDown()
    {

        if (CurrentColor.getCurrentColor() != color)
        {
            // helper.DebugLogWithTS("OnMouseDown getCurrentColor!= color   CurrentColor " + CurrentColor.getCurrentColor() + " " + gameObject.name + "  " + color);
            return;
        }
        //helper.DebugLogWithTS("GameObject OnMouseDown " + gameObject.name + "clicked");

        
        

        if (pickUp == false)
        {
            pickUp = true;
            pickUpLocation = gameObject.transform.position;
            //Try
            pickUpLocation = helper.getLocationFromChessCoord(helper.getChessCoordFromLocation(pickUpLocation));//try to convert to center square location

            Coordinates2D posn2D = helper.ConvertVector3ToCoordinates2D(transform.position);

            //helper.DebugLogWithTS("GameObject OnMouseDown pickUp false " + gameObject.name + "clicked "+ posn2D);
            if(configuration == null)
                helper.DebugLogWithTS("Null pointer detected" + " " + gameObject.name + "  " + color);

            ChessPiece currentPiece = configuration.getPieceAtCoordinates2D(posn2D);

            if (currentPiece == null)
            {
                helper.DebugLogWithTS("Null pointer detected" + " " + gameObject.name + "  " + color);
                return;
            }

            helper.DebugLogWithTS("GameObject OnMouseDown pickUp false " + gameObject.name + "clicked " + posn2D + currentPiece.getColor() + " " + currentPiece.getX() + " " + currentPiece.getY());

            List<Coordinates2D> moves = configuration.getPossibleMoves(currentPiece, true);

            //helper.DebugLogWithTS("OnMouseDown moves found "+ moves.Count + " " + gameObject.name + "  " + color);


            movesCache = moves;

            

            //make sqaures change color;
            if (moves == null)
                return;
            for (int i = 0; i < moves.Count; i++)
            {
                GameObject square = getSqaureGameObjectFromChessCoord(helper.convertCoordinates2DToVector3(moves[i]));

                MeshRenderer meshRenderer = square.GetComponent<MeshRenderer>();
                meshRenderer.material = Resources.Load<Material>("black_selected");
            }

            

        }
    }


    


    //sets squares correctly
    //handles conquer in game level

    //TODO: need logic of checking if there is another piece there, if so conquer it
    public  Vector3 moveToLocation(string location, Vector3 oldLocation)
    {
        //helper.DebugLogWithTS("moveToLocation called in PieceImpl " + " " + gameObject.name + "  " + color);

        ChessPiece pieceAtNewLocation = configuration.getPieceAtCoordinates2D(helper.convertChessCoordinatesTo2DCoordinates(location));

        //first condition tells is that the piece we found from config is not the same piece we are handling
        if (pieceAtNewLocation != null &&  helper.rootSquareDistance( helper.ConvertVector3ToCoordinates2D(gameObject.transform.position) , pieceAtNewLocation.getCoord())<0.25   //condition says piece has been dragged to new posn
            && pieceAtNewLocation.getColor() == getColor()) //we will not move if the new loc has piece of same color
        {
            //helper.DebugLogWithTS("moveToLocation, same color or piece detected" + " " + gameObject.name + "  " + color);
            return gameObject.transform.position;
        }


        GameObject prevSquare = null;
        try  //there is a chance that prev square is invalid initially
        {

            prevSquare = getSqaureGameObjectFromChessCoord(oldLocation);

        }
        catch (Exception e) 
        {
            helper.DebugLogWithTS("moveToLocation prevSquare was null for :" + new Vector3(((int)transform.position.x),
                ((int)transform.position.y),
                ((int)transform.position.z) )
                + " " + gameObject.name + "  " + color);
        }

        GameObject square = getSqaureGameObjectFromChessCoord(helper.getLocationFromChessCoord(location));

        GameObject gameObjectOverNewLocation = square.GetComponent<Square>().getPieceOverSquare();

        if (gameObjectOverNewLocation != null    &&  gameObjectOverNewLocation!=gameObject) 
        {//conquer
            helper.DebugLogWithTS("moveToLocation Conquer in moveToLocaiton conquering the piece " + gameObjectOverNewLocation.name + " " + gameObjectOverNewLocation.transform.position + " " + gameObject.name + "  " + color);
           
            gameObjectOverNewLocation.transform.position = new Vector3(0, 0, 0);
            Destroy(gameObjectOverNewLocation);
            square.GetComponent<Square>().setPieceOverSquare(null);

            
        }

        this.gameObject.transform.position = helper.getLocationFromChessCoord(location);
        
        
            
        //set sqaure to have what piece is above it
        //also set prev location to null
        //GameObject square = getSqaureGameObjectFromChessCoord(transform.position);




        if (prevSquare != null)
            prevSquare.GetComponent<Square>().setPieceOverSquare(null);


        square.GetComponent<Square>().setPieceOverSquare(gameObject);


        //move piece from prevSquare.transform.position to helper.get...(location)
        //only set if it is actially different
        ChessPiece pc = configuration.getPieceAtCoordinates2D(helper.ConvertVector3ToCoordinates2D(prevSquare.transform.position));

        //helper.DebugLogWithTS("moveToLocation 303" + pc + " " + gameObject.name + "  " + color);



        if (helper.rootSquareDistance(oldLocation, square.transform.position) > 0.5)
        {
            //helper.DebugLogWithTS("moveToLocation 311" + pc + " " + gameObject.name + "  " + color);
            configuration.setPieceLocation(pc, helper.convertChessCoordinatesTo2DCoordinates(location), true);
            //helper.DebugLogWithTS("moveToLocation 313" + pc + " " + gameObject.name + "  " + color);
            CurrentColor.ChangeCurrentColor();
            //helper.DebugLogWithTS("moveToLocation 315" + pc + " " + gameObject.name + "  " + color);
            //helper.DebugLogWithTS("CurrentColor.ChangeCurrentColor() " + CurrentColor.getCurrentColor() + " " + gameObject.name + "  " + color);

        }



        






        return gameObject.transform.position;
    }

    //location =  1a
    public GameObject getSqaureGameObjectFromChessCoord(Vector3 vect) 
    {

        string location = helper.getChessCoordFromLocation(vect);

        if (squares == null)
            return null;

        for (int i = 0; i < squares.Capacity; i++) 
        {
            for (int j = 0; j < squares[i].Capacity; j++) 
            {
                GameObject sq = squares[i][j];

                if (sq.name.Contains(location)) 
                {
                    return sq;
                }

            }
        }


        throw new System.Exception("Illegal argument for getSqaureGameObjectFromChessCoord location:" + location);
    }


    


    public Color getColor() 
    {
        return color;
    }


    




    public void setConfiguration(ChessBoardConfig b) 
    {
        this.configuration = b;
    }

    public static void setSquares(List<List<GameObject>> sq) 
    {
        squares = sq;
    }

    public static void setPieces(List<List<GameObject>> pcs) 
    {
        pieces = pcs;
    }
    


}
