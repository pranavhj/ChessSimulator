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

    int getDirectionOfMotion()
    {
        if (color == Color.Black)
            return 1;
        else
            return -1;
    }

    bool isOnStartingRow()
    {
        // White pawns start at row 6, Black at row 1
        if (color == Color.White) return getX() == 6;
        else return getX() == 1;
    }

    //gives final pt of possible moves for this particular piece.
    public override List<Coordinates2D> getPossibleMovesImpl(ChessBoardConfig board)
    {
        List<Coordinates2D> moves = new List<Coordinates2D>();
        int dir = getDirectionOfMotion();

        // Forward moves: 1 square always, 2 squares only from starting row
        int maxForward = isOnStartingRow() ? 2 : 1;
        for (int step = 1; step <= maxForward; step++)
        {
            Coordinates2D newLocation = new Coordinates2D(getX() + step * dir, getY());
            if (!helper.isLocationValid(newLocation) || board.getPieceAtCoordinates2D(newLocation) != null)
                break; // blocked — also stops the 2-square move if 1-square is blocked
            moves.Add(newLocation);
        }

        // Diagonal captures
        int[,] diagOffsets = new int[2, 2] { {1, 1}, {1, -1} };
        for (int i = 0; i < 2; i++)
        {
            Coordinates2D newLocation = new Coordinates2D(getX() + diagOffsets[i, 0] * dir, getY() + diagOffsets[i, 1]);
            if (!helper.isLocationValid(newLocation))
                continue;
            ChessPiece p = board.getPieceAtCoordinates2D(newLocation);
            if (p != null && color != p.getColor())
                moves.Add(newLocation);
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
