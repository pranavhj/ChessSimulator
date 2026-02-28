using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PawnImpl : ChessPiece
{
    public PawnImpl(Color color, Coordinates2D c)
    {
        this.color = color;
        this.coord = c;
    }


    bool firstMovedone = false;

    int[,] moves = new int[1, 2]
    {
       {0,1}

    };



    int getDirectionOfMotion()
    {
        if (color == Color.Black)
        {
            return 1;
        }
        else
        {
            return -1;
        }
    }


    //gives final pt of possible moves for this particular piece.
    public override List<Coordinates2D> getPossibleMovesImpl( ChessBoardConfig board)
    {
        //get where it is currently
        //GameObject prevSquare = getSqaureGameObjectFromChessCoord(transform.position);



        List<Coordinates2D> moves = new List<Coordinates2D>();

        if (!firstMovedone)
        {//can move 1 or 2 ahead


            //here y will be multiplied by direction of motion based on color
            int[,] movesArr = new int[2, 2]
                {
                   {1,0},
                   {2,0},//this is rows,colms
                };


            for (int i = 0; i < movesArr.GetLength(0); i++)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + movesArr[i, 0] * getDirectionOfMotion(),
                                                              getY() + (movesArr[i, 1]));


                if (helper.isLocationValid(newLocation) && board.getPieceAtCoordinates2D(newLocation) == null)  //means there is no piece at the postiion we plan to jump to , hence it is valid for y
                {
                    moves.Add(newLocation);
                }
                else
                    break;
                //if 0,1 did not work 0,2 will also not. This is for case of a opp color right in front hence we avoid it

            }






            //if diag has piece can move there as well


            int[,] movesArrDiag = new int[2, 2]
                {
                   {1,1},
                   {1,-1},



                };

            for (int i = 0; i < movesArrDiag.GetLength(0); i++)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + (movesArrDiag[i, 0] * getDirectionOfMotion()),
                                                getY() + (movesArrDiag[i, 1]));


                if (!helper.isLocationValid(newLocation))
                    continue;

                ChessPiece p = board.getPieceAtCoordinates2D(newLocation);


                //new loctn should be valid
                // if diag then it should have a piece on it, and piece should be of opp color
                if (p != null && color != p.getColor())  //means there is  piece at the postiion we plan to jump to , hence it is valid for diag
                {
                    moves.Add(newLocation);
                }

            }


            //firstMovedone = true;
        }
        else
        {

            //can move 1 


            //here y will be multiplied by direction of motion based on color
            int[,] movesArr = new int[1, 2]
                {
                   {1,0},

                };


            for (int i = 0; i < movesArr.GetLength(0); i++)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + (movesArr[i, 0] * getDirectionOfMotion()),
                                                getY() + (movesArr[i, 1]));


                if (helper.isLocationValid(newLocation) && board.getPieceAtCoordinates2D(newLocation) == null)  //means there is no piece at the postiion we plan to jump to , hence it is valid for y
                {
                    moves.Add(newLocation);
                }
                else
                    break;
            }






            //if diag has piece can move there as well


            int[,] movesArrDiag = new int[2, 2]
                {
                   {1,1},
                   {1,-1},



                };

            for (int i = 0; i < movesArrDiag.GetLength(0); i++)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + (movesArrDiag[i, 0] * getDirectionOfMotion()),
                                               getY() + (movesArrDiag[i, 1]));


                if (!helper.isLocationValid(newLocation))
                    continue;

                ChessPiece p = board.getPieceAtCoordinates2D(newLocation);




                //new loctn should be valid
                // if diag then it should have a piece on it, and piece should be of opp color
                if (helper.isLocationValid(newLocation) && p != null && color != p.getColor())  //means there is  piece at the postiion we plan to jump to , hence it is valid for diag
                {
                    moves.Add(newLocation);
                    //TODO: conquer
                }

            }




        }


        return moves;
    }

    public override string getConfigurationStringElement()
    {

        return getConfigurationStringColorElement() + "P";
    }

    public override ChessPiece Clone()
    {
        return new PawnImpl(color, new Coordinates2D(coord.x, coord.y));
    }

}

