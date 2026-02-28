using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class HorseImpl : ChessPiece
{
    public HorseImpl(Color color, Coordinates2D c)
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
                   {2,1},
                   {1,2},

                   {-2,1},
                   {-1,2},

                   {2,-1},
                   {1,-2},

                   {-2,-1},
                   {-1,-2},



                };

            int i = 0;

            while (i < 8)
            {
                Coordinates2D newLocation = new Coordinates2D(getX() + (movesArrDiag[i, 0]),
                                               getY() + (movesArrDiag[i, 1]));


                if (!helper.isLocationValid(newLocation))  //simple comparison of board dimen
                {
                    i++;

                    continue;
                }
                

                ChessPiece piece = board.getPieceAtCoordinates2D(newLocation);



                if (piece == null)
                {
                    //means no piece on it, then we can add it as a valid move, also check for next diagnal
                    moves.Add(newLocation);

                    i++;

                }
                else if (piece != null && piece.getColor() != getColor())
                {
                    //means there is a piece, and off opp color, we can move there and conquer it. but not move over it, so this direction is over
                    i++;

                    moves.Add(newLocation);
                    //TODO: conquer

                }

                else if (piece != null && piece.getColor() == getColor())
                {
                    //means there is a piece, and off same color, we cannot move there and in that direction
                    i++;


                }
            }
        }
        return moves;
    }


    public override string getConfigurationStringElement()
    {

        return getConfigurationStringColorElement() + "H";
    }


    public override ChessPiece Clone() 
    {
        return new HorseImpl(color,new Coordinates2D(coord.x,coord.y));
    }

}

