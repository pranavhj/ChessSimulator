using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class spawnBoard : MonoBehaviour
{
    List<List<GameObject>> squares = new List<List<GameObject>>();


    List<List<GameObject>> pieces = new List<List<GameObject>>();   //1st list whites, 2nd blacks
    

    public Sprite sprite;

    ChessBoardConfig board;
    



    // Start is called before the first frame update
    void Start()
    {
        Physics2D.queriesHitTriggers = true;
    }

    public void spawn() 
    {
        board = new ChessBoardConfig(ChessBoardConfig.readConfigurationFromFile());

        SpawnBoard();

        CreatePieces(board);
    }

    void SpawnBoard() 
    {
        bool evenCounter = true;
        List<char> letters = helper.getLetters();

        for (int i = 0; i < 8; i++)
        {
            evenCounter = !evenCounter;
            List<GameObject> tempList = new List<GameObject>();
            for (int j = 0; j < 8; j++)
            {

                GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tempList.Add(obj);
                obj.transform.position = new Vector3(j - 4, i - 4, 0);

                obj.name = "Square_" + (i + 1).ToString() + "" + (letters[j]);

                Square square = obj.AddComponent<Square>();

                MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();


                if (evenCounter == true)
                {
                    meshRenderer.material = Resources.Load<Material>("white");
                    evenCounter = false;
                    square.whiteOrBlack = true;
                }
                else
                {
                    meshRenderer.material = Resources.Load<Material>("black");

                    //meshRenderer.material.color = Color.black;
                    evenCounter = true;
                    square.whiteOrBlack = false;
                }

                SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            }

            squares.Add(tempList);
        }

        PieceGOImpl.setSquares(squares);
    }


    


    void CreatePieces(ChessBoardConfig board) 
    {
        List<GameObject> allGO = new List<GameObject>();


        List<GameObject> temp = new List<GameObject>();
        List<GameObject> temp1 = new List<GameObject>();

        string str = board.getCurrentConfiguration();
        
        string[] lines = str.Split("\n");

        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 7)
                continue;
            string line = lines[i];

            string[] pieces = line.Split(",");

            for (int j = 0; j < pieces.Length; j++)
            {
                if (j > 7)
                    continue;

                string piece = pieces[j];
                Color color = Color.Black;
                if (piece.Contains("-"))
                {

                }
                else if (piece.Contains("b"))
                {
                    color = Color.Black;
                }
                else if (piece.Contains("w"))
                {
                    color = Color.White;
                }
                else
                {
                    throw new System.Exception("bad configuration \n" + str + " i,j:" + i + " " + j + " piece:" + piece);
                }

                
                if (piece.Contains("P"))
                {
                    allGO.Add(spawnPiece(Piece.Pawn, helper.convertCoordinates2DToChessCoordinates(new Coordinates2D(i,j)), color));
                }
                else if (piece.Contains("B"))
                {
                    allGO.Add(spawnPiece(Piece.Bishop, helper.convertCoordinates2DToChessCoordinates(new Coordinates2D(i, j)), color));
                }
                else if (piece.Contains("H"))
                {
                    allGO.Add(spawnPiece(Piece.Horse, helper.convertCoordinates2DToChessCoordinates(new Coordinates2D(i, j)), color));
                }
                else if (piece.Contains("K"))
                {
                    allGO.Add(spawnPiece(Piece.King, helper.convertCoordinates2DToChessCoordinates(new Coordinates2D(i, j)), color));
                }
                else if (piece.Contains("Q"))
                {
                    allGO.Add(spawnPiece(Piece.Queen, helper.convertCoordinates2DToChessCoordinates(new Coordinates2D(i, j)), color));
                }
                else if (piece.Contains("R"))
                {
                    allGO.Add(spawnPiece(Piece.Rook, helper.convertCoordinates2DToChessCoordinates(new Coordinates2D(i, j)), color));
                }
            }
        }
        for (int i = 0; i < allGO.Count; i++) 
        {
            GameObject go = allGO[i];

            PieceGOImpl pc = go.GetComponent<PieceGOImpl>();

            if (pc.getColor() == Color.Black)
            {
                temp.Add(go);
            }
            else 
            {
                temp1.Add(go);
            }

        }

        pieces.Add(temp);
        pieces.Add(temp1);
        PieceGOImpl.setPieces(pieces);

    }



    

    //piece is enum, str is locn like 1a
    GameObject spawnPiece(Piece piece, string location, Color color) 
    {
        GameObject obj =null;
        if (piece == Piece.Pawn)
        {
            obj = new GameObject("Pawn");


            PieceGOImpl bp = obj.AddComponent<PieceGOImpl>();
            bp.setColor(color);
            bp.setConfiguration(board);
            obj.transform.position = helper.getLocationFromChessCoord(location);
            bp.moveToLocation(location, obj.transform.position);
            

            SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            if (color == Color.Black)
                spriteRenderer.sprite = Resources.Load<Sprite>("pawn_black");


            if (color == Color.White)
                spriteRenderer.sprite = Resources.Load<Sprite>("pawn_white");

            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            GameObject square = bp.getSqaureGameObjectFromChessCoord(obj.transform.position);
            square.GetComponent<Square>().setPieceOverSquare(obj);


        }
        else if (piece == Piece.Bishop)
        {
            obj = new GameObject("Bishop");

            PieceGOImpl bp = obj.AddComponent<PieceGOImpl>();
            bp.setColor(color);
            bp.setConfiguration(board);
            obj.transform.position = helper.getLocationFromChessCoord(location);
            bp.moveToLocation(location, obj.transform.position);

            SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            if (color == Color.Black)
                spriteRenderer.sprite = Resources.Load<Sprite>("bishop_black");


            if (color == Color.White)
                spriteRenderer.sprite = Resources.Load<Sprite>("bishop_white");

            //obj.transform.position = helper.getLocationFromChessCoord(location);
            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            GameObject square = bp.getSqaureGameObjectFromChessCoord(obj.transform.position);
            square.GetComponent<Square>().setPieceOverSquare(obj);


        }

        else if (piece == Piece.Horse)
        {
            obj = new GameObject("Horse");

            PieceGOImpl bp = obj.AddComponent<PieceGOImpl>();
            bp.setColor(color);
            bp.setConfiguration(board);
            obj.transform.position = helper.getLocationFromChessCoord(location);
            bp.moveToLocation(location, obj.transform.position);


            SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            if (color == Color.Black)
                spriteRenderer.sprite = Resources.Load<Sprite>("horse_black");


            if (color == Color.White)
                spriteRenderer.sprite = Resources.Load<Sprite>("horse_white");

            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            GameObject square = bp.getSqaureGameObjectFromChessCoord(obj.transform.position);
            square.GetComponent<Square>().setPieceOverSquare(obj);

        }


        else if (piece == Piece.King)
        {
            obj = new GameObject("King");

            PieceGOImpl bp = obj.AddComponent<PieceGOImpl>();
            bp.setColor(color);
            bp.setConfiguration(board);
            obj.transform.position = helper.getLocationFromChessCoord(location);
            bp.moveToLocation(location, obj.transform.position);

            SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            if (color == Color.Black)
                spriteRenderer.sprite = Resources.Load<Sprite>("king_black");


            if (color == Color.White)
                spriteRenderer.sprite = Resources.Load<Sprite>("king_white");

            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            GameObject square = bp.getSqaureGameObjectFromChessCoord(obj.transform.position);
            square.GetComponent<Square>().setPieceOverSquare(obj);

        }

        else if (piece == Piece.Queen)
        {
            obj = new GameObject("Queen");

            PieceGOImpl bp = obj.AddComponent<PieceGOImpl>();
            bp.setColor(color);
            bp.setConfiguration(board);
            obj.transform.position = helper.getLocationFromChessCoord(location);
            bp.moveToLocation(location, obj.transform.position);


            SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            if (color == Color.Black)
                spriteRenderer.sprite = Resources.Load<Sprite>("queen_black");


            if (color == Color.White)
                spriteRenderer.sprite = Resources.Load<Sprite>("queen_white");

            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            GameObject square = bp.getSqaureGameObjectFromChessCoord(obj.transform.position);
            square.GetComponent<Square>().setPieceOverSquare(obj);

        }

        else if (piece == Piece.Rook)
        {
            obj = new GameObject("Rook");

            PieceGOImpl bp = obj.AddComponent<PieceGOImpl>();
            bp.setColor(color);
            bp.setConfiguration(board);
            obj.transform.position = helper.getLocationFromChessCoord(location);
            bp.moveToLocation(location, obj.transform.position);

            SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();

            if (color == Color.Black)
                spriteRenderer.sprite = Resources.Load<Sprite>("rook_black");


            if (color == Color.White)
                spriteRenderer.sprite = Resources.Load<Sprite>("rook_white");

            obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            GameObject square = bp.getSqaureGameObjectFromChessCoord(obj.transform.position);
            square.GetComponent<Square>().setPieceOverSquare(obj);

        }
        return obj;
    }


    public ChessBoardConfig getChessConfig() 
    {
        return board;
    }

    public List<List<GameObject>> getPiecesGO() 
    {
        return pieces;
    }

    public GameObject getGOFromChessPiece(Coordinates2D c2d) 
    { 
        Vector3 c3d =  helper.convertCoordinates2DToVector3(c2d);
        GameObject squareGameObject = getSqaureGameObjectFromChessCoord(c3d);
        Square sq = squareGameObject.GetComponent<Square>();
        GameObject pcGO =  sq.getPieceOverSquare();
        return pcGO;
    }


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

    // Update is called once per frame
    void Update()
    {
       
    }
}
