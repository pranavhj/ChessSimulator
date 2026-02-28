using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class KingImpl : ChessPiece
{
    public KingImpl(Color color, Coordinates2D c)
    {
        this.color = color;
        this.coord = c;
        this.isKing = true;
    }

    const int max_counter = 4;
    public override List<Coordinates2D> getPossibleMovesImpl( ChessBoardConfig board)
    {
        //get where it is currently
        //GameObject prevSquare = getSqaureGameObjectFromChessCoord(transform.position);
        List<Coordinates2D> moves = new List<Coordinates2D>();

        {
            //if diag has piece can move there as well
            int[,] movesArrDiag = new int[max_counter, 2]
                {
                   {0,1},
                   {-1,0},
                   {0,-1},
                   {1,0},


                   //{1,1},
                  // {-1,1},
                   //{-1,-1},
                  // {1,-1},

                };

            int i = 0;
            int counter = 1;
            while (i < max_counter)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + (movesArrDiag[i, 0] * counter),
                                               getY() + (movesArrDiag[i, 1] * counter));


                if (!helper.isLocationValid(newLocation))
                {
                    i++;
                    counter = 1;
                    continue;
                }

                

                ChessPiece p = board.getPieceAtCoordinates2D(newLocation);




                if (p == null)
                {
                    //means no piece on it, then we can add it as a valid move, also check for next diagnal
                    moves.Add(newLocation);
                    counter = 1;
                    i++;

                }
                else if (p != null && p.getColor() != getColor())
                {
                    //means there is a piece, and off opp color, we can move there and conquer it. but not move over it, so this direction is over
                    i++;
                    counter = 1;
                    moves.Add(newLocation);
                    //TODO: conquer

                }

                else if (p != null && p.getColor() == getColor())
                {
                    //means there is a piece, and off same color, we cannot move there and in that direction
                    i++;
                    counter = 1;

                }
            }
        }
        return moves;
    }


    public override string getConfigurationStringElement()
    {

        return getConfigurationStringColorElement() + "K";
    }

    public override ChessPiece Clone()
    {
        return new KingImpl(color, new Coordinates2D(coord.x, coord.y));
    }

}


