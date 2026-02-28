using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.IO;
using System;

public enum Piece
{
    Horse,
    King,
    Queen,
    Bishop,
    Rook,
    Pawn
}




public enum Color
{
    White,
    Black


    
}








public static class helper
{
    public static List<char>  letters = null;

    public static List<char> getLetters() 
    {
        if (letters == null) 
        {
            letters = new  List<char>();
            letters.Add('a');
            letters.Add('b');
            letters.Add('c');
            letters.Add('d');
            letters.Add('e');
            letters.Add('f');
            letters.Add('g');
            letters.Add('h');
        }
        return letters;
    }

    public static Color not(Color c)
    {
        if (c == Color.White)
        {
            return Color.Black;
        }

        else
        {
            return Color.White;
        }
    }

    


    public static bool isLocationValid(Vector3 vect)
    {
        int x = (int)(Decimal.Round((Decimal)vect.x));

        int y = (int)(Decimal.Round((Decimal)vect.y));

        if (x > 3 || x < -4 || y > 3 || y < -4)
        {
            return false;
        }

        return true;
    }


    public static bool isLocationValid(Coordinates2D vect)
    {


        if (vect.x > 7 || vect.x < 0 ||vect.y > 7 || vect.y < 0)
        {
            return false;
        }

        return true;
    }



    public static float rootSquareDistance(Vector3 v1, Vector3 v2) 
    {
        return Mathf.Sqrt(Mathf.Pow(v2.x - v1.x, 2) +
                            Mathf.Pow(v2.y - v1.y, 2));
    }



    public static float rootSquareDistance(Coordinates2D v1, Coordinates2D v2)
    {
        return Mathf.Sqrt(Mathf.Pow(v2.x - v1.x, 2) +
                            Mathf.Pow(v2.y - v1.y, 2));
    }

    // Integer squared distance — avoids sqrt for threshold comparisons
    public static int squaredDistance(Coordinates2D v1, Coordinates2D v2)
    {
        int dx = v2.x - v1.x;
        int dy = v2.y - v1.y;
        return dx * dx + dy * dy;
    }




    public static void WriteString(string path, string str, bool overwrite)
    {
        string str1="";
        try
        {
            if (overwrite == true)
            {
                str1 = ReadString(path);
            }
        }
        catch (Exception e) 
        {
            Debug.Log(e);
        }


        //string path = "Assets/Resources/test.txt";
        //Write some text to the test.txt file
        StreamWriter writer = new StreamWriter(path, true);
        writer.WriteLine(str1 + "\n" + str);
        writer.Close();
        //Re-import the file to update the reference in the editor
        /*AssetDatabase.ImportAsset(path);
        TextAsset asset = Resources.Load("test");
        //Print the text from the file
        */
        //Debug.Log(asset.text);
    }



    public static string ReadString(string path)
    {
        //string path = "Assets/Resources/test.txt";
        //Read the text from directly from the test.txt file
        StreamReader reader = new StreamReader(path);
        string str=  reader.ReadToEnd();
        reader.Close();
        return str;
    }


    public static string convertCoordinates2DToChessCoordinates(Coordinates2D q) 
    {
        char letter = getLetters()[q.y];

        int number = 7 - q.x + 1;


        bool valid = isLocationValid(q);
        if (valid == false) 
        {
            throw new System.Exception("incorrect q for converion  " + q);
        }


        string str = number.ToString() + letter;

        return str;
    }


    //from -4 to 3 in x and y from the center
    //coord2d is 0-7 from top left 
    public static Coordinates2D ConvertVector3ToCoordinates2D(Vector3 v) 
    {
        int x = (int)(Decimal.Round((Decimal)v.x));

        int y = (int)(Decimal.Round((Decimal)v.y));

        int x1 = (int)Mathf.Abs(y - 3);
        int y1 = (int)(x + 4);
        return new Coordinates2D(x1, y1);
    }

    public static Vector3 convertCoordinates2DToVector3(Coordinates2D q)
    {
        string chess_coord=convertCoordinates2DToChessCoordinates(q);
        return getLocationFromChessCoord(chess_coord);
    }


    public static Coordinates2D convertChessCoordinatesTo2DCoordinates(string str)
    {
        Vector3 loc = getLocationFromChessCoord(str);

        Coordinates2D loc2d = ConvertVector3ToCoordinates2D(loc);

        return loc2d;
    }

    //input will be like 1a 2g, output will be location
    //yaxis has 1,2,3
    //x axis has a,b,c
    //-4,3 is loctn
    public static Vector3 getLocationFromChessCoord(string str)
    {
        int letterIdx = getLetters().IndexOf(str[1]);   //0-7
        int number = str[0] - '0';                  //1-8


        if (letterIdx > 7 || letterIdx < 0 || number > 8 || number < 0)
        {
            throw new System.Exception("Illegal argument:" + str);
        }

        return new Vector3(letterIdx - 4, number - 5, 1);
    }

    //from -4 to 3 
    public static string getChessCoordFromLocation(Vector3 vect)
    {
        int x = (int)(Decimal.Round((Decimal)vect.x));

        int y = (int)(Decimal.Round((Decimal)vect.y));

        char letter = getLetters()[x + 4];

        int number = (y + 5);


        if (x > 3 || x < -4 || y > 3 || y < -4)
        {
            throw new System.Exception("Illegal argument:" + vect.ToString());
        }


        string str = number.ToString() + letter;

        return str;
    }

    public static void DebugLogWithTS(string str) 
    {
        Debug.Log(System.DateTime.Now +": " + str);
    }

    public static void DebugLogWithTS(string str , int priorty)
    {
        Debug.Log(System.DateTime.Now + ": " + str);
    }

}


public class Coordinates2D
{
    public int x;
    public int y;

    public Coordinates2D(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public override string  ToString() 
    {
        return "x,y:" + x + "," + y;
    }

    public Coordinates2D Clone()
    {
        return new Coordinates2D(x,y);
    }
}




