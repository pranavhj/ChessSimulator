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

    const int max_counter = 8;
    public override List<Coordinates2D> getPossibleMovesImpl(ChessBoardConfig board)
    {
        List<Coordinates2D> moves = new List<Coordinates2D>();

        int[,] movesArr = new int[max_counter, 2]
        {
            { 0,  1},
            {-1,  0},
            { 0, -1},
            { 1,  0},
            { 1,  1},
            {-1,  1},
            {-1, -1},
            { 1, -1},
        };

        for (int i = 0; i < max_counter; i++)
        {
            Coordinates2D newLocation = new Coordinates2D(
                getX() + movesArr[i, 0],
                getY() + movesArr[i, 1]);

            if (!helper.isLocationValid(newLocation)) continue;

            ChessPiece p = board.getPieceAtCoordinates2D(newLocation);
            if (p == null || p.getColor() != getColor())
                moves.Add(newLocation);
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


