using System.Collections;
using System.Collections.Generic;
using UnityEngine;





public abstract class ChessPiece 
{
    protected Color color;
    protected Coordinates2D coord;

  

    protected bool isKing = false;

    public ChessPiece()
    {

    }

    public Color getColor()
    {
        return color;
    }

    public int getX()
    {
        return coord.x;
    }

    public int getY()
    {
        return coord.y;
    }

    public Coordinates2D getCoord()
    {
        return coord;
    }

    public void setXY(int x, int y)
    {
        coord.x = x;
        coord.y = y;
    }


    public bool isPieceKing()
    {
        return isKing;
    }


    public abstract List<Coordinates2D> getPossibleMovesImpl( ChessBoardConfig board);

    public abstract string getConfigurationStringElement();

    public string getConfigurationStringColorElement()
    {
        if (color == Color.Black)
        {
            return "b";
        }
        else
        {
            return "w";
        }
    }


    public override string ToString() 
    {
        return "ChessPiece:" + color + " coord:" + coord + " isKing:" + isKing;
    }


    public abstract ChessPiece Clone();

    public string getConfigString() 
    {
        return getConfigurationStringElement() + helper.convertCoordinates2DToChessCoordinates(getCoord());
    }

}

