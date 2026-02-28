using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class QueenImpl : ChessPiece
{
    public QueenImpl(Color color, Coordinates2D c)
    {
        this.color = color;
        this.coord = c;
        
    }


    // Start is called before the first frame update

    //gives final pt of possible moves for this particular piece.
    public override List<Coordinates2D> getPossibleMovesImpl( ChessBoardConfig board)
    {
        //get where it is currently
        //GameObject prevSquare = getSqaureGameObjectFromChessCoord(transform.position);
        List<Coordinates2D> moves = new List<Coordinates2D>();

        {
            //if diag has piece can move there as well
            int[,] movesArrDiag = new int[8, 2]
                {
                   {0,1},
                   {-1,0},
                   {0,-1},
                   {1,0},


                   {1,1},
                   {-1,1},
                   {-1,-1},
                   {1,-1},

                };

            int i = 0;
            int counter = 1;
            while (i < 8)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + (movesArrDiag[i, 0] * counter),
                                               getY() + (movesArrDiag[i, 1] * counter));


                if (!helper.isLocationValid(newLocation))
                {
                    i++;
                    counter = 1;
                    continue;
                }

                ChessPiece piece = board.getPieceAtCoordinates2D(newLocation);
                if (piece == null)
                {
                    //means no piece on it, then we can add it as a valid move, also check for next diagnal
                    moves.Add(newLocation);
                    counter++;


                }
                else if (piece != null && piece.getColor() != getColor())
                {
                    //means there is a piece, and off opp color, we can move there and conquer it. but not move over it, so this direction is over
                    i++;
                    counter = 1;
                    moves.Add(newLocation);
                    //TODO: conquer

                }

                else if (piece != null && piece.getColor() == getColor())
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

        return getConfigurationStringColorElement() + "Q";
    }


    public override ChessPiece Clone()
    {
        return new QueenImpl(color, new Coordinates2D(coord.x, coord.y));
    }
}

