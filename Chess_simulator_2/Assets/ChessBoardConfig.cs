using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System.Text;
using System;


//represents configuration

public class ChessBoardConfig
{
    List<List<ChessPiece>> board;       //ChessPiece for board, empty means null, //full 2d 8x8

    Dictionary<Color, List<ChessPiece>> allPieces = new Dictionary<Color, List<ChessPiece>>();       //ChessPiece for board, empty means null, //full 2d 8x8

    ChessPiece bking = null, wking = null; Dictionary<Color, ChessPiece> dictKings = new Dictionary<Color, ChessPiece>();
    

    StringBuilder configuration_str ;  // we will maintain this during all operations. The format of this is 2chars,2chars,....(8times)\r\n2chars,....

    String emptyConfigurationStr;

    String configuration_str_cache;



    
    //wKing and bKing already there
    //lets try to find all others

    List<ChessPiece> whitePawns = new List<ChessPiece>();
    ChessPiece whiteQueen = null;
    ChessPiece whiteHorse1 = null, whiteHorse2 = null;
    ChessPiece whiteBishop1 = null, whiteBishop2 = null;
    ChessPiece whiteRook1 = null, whiteRook2 = null;


    List<ChessPiece> blackPawns = new List<ChessPiece>();
    ChessPiece blackQueen = null;
    ChessPiece blackHorse1 = null, blackHorse2 = null;
    ChessPiece blackBishop1 = null, blackBishop2 = null;
    ChessPiece blackRook1 = null, blackRook2 = null;


    //no piece means ( -) other pieces could be (bP) (wK)

    //empty chess board
    public ChessBoardConfig()
    {
        createEmptyBoard();
    }


    public ChessBoardConfig(string str) //chess board with pieces from configuration 
    {
        createEmptyBoard();
        configuration_str = new StringBuilder(str);
        //helper.DebugLogWithTS("Size of the configuration string at begining is  " + configuration_str.Length);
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
                if (piece[1].Equals('-'))
                {

                }
                else if (piece[0].Equals('b'))
                {
                    color = Color.Black;
                }
                else if (piece[0].Equals('w'))
                {
                    color = Color.White;
                }
                else
                {
                    throw new System.Exception("bad configuration \n" + str + " i,j:" + i + " " + j + " piece:" + piece);
                }

                ChessPiece pc = null;
                if (piece[1].Equals('P'))
                {
                    pc = new PawnImpl(color, new Coordinates2D(i, j));
                    if (color == Color.Black)
                        blackPawns.Add(pc);
                    else
                        whitePawns.Add(pc);
                }
                else if (piece[1].Equals('B'))
                {
                    pc = new BishopImpl(color, new Coordinates2D(i, j));
                    if (color == Color.Black)
                    {
                        if (blackBishop1 == null)
                            blackBishop1 = pc;
                        else
                            blackBishop2 = pc;
                    }
                    else
                    {
                        if (whiteBishop1 == null)
                            whiteBishop1 = pc;
                        else
                            whiteBishop2 = pc;
                    }
                }
                else if (piece[1].Equals('H'))
                {
                    pc = new HorseImpl(color, new Coordinates2D(i, j));
                    if (color == Color.Black)
                    {
                        if (blackHorse1 == null)
                            blackHorse1 = pc;
                        else
                            blackHorse2 = pc;
                    }
                    else
                    {
                        if (whiteHorse1 == null)
                            whiteHorse1 = pc;
                        else
                            whiteHorse2 = pc;
                    }
                }
                else if (piece[1].Equals('K'))
                {
                    pc = new KingImpl(color, new Coordinates2D(i, j));
                }
                else if (piece[1].Equals('Q'))
                {
                    pc = new QueenImpl(color, new Coordinates2D(i, j));
                    if (color == Color.Black)
                    {
                        blackQueen = pc;
                    }
                    else
                    {
                        whiteQueen = pc;
                    }
                }
                else if (piece[1].Equals('R'))
                {
                    pc = new RookImpl(color, new Coordinates2D(i, j));
                    if (color == Color.Black)
                    {
                        if (blackRook1 == null)
                            blackRook1 = pc;
                        else
                            blackRook2 = pc;
                    }
                    else
                    {
                        if (whiteRook1 == null)
                            whiteRook1 = pc;
                        else
                            whiteRook2 = pc;
                    }
                }

                addPiece(pc);
            }






            /*//white pawns
             * 
             * List<ChessPiece> whitePawns = new List<ChessPiece>();
    ChessPiece whiteQueen = null;
    ChessPiece whiteHorse1 = null, whiteHorse2 = null;
    ChessPiece whiteBishop1 = null, whiteBishop2 = null;
    ChessPiece whiteRook1 = null, whiteRook2 = null;
            for (int i = 0; i < whitePieces.Count; i++)
            {
                if (whitePieces[i] == null)
                    continue;
                if (whitePieces[i].getConfigurationStringElement().Equals("wP"))
                {
                    whitePawns.Add(whitePieces[i]);
                }
                else if (whitePieces[i].getConfigurationStringElement().Equals("wQ"))
                {
                    whiteQueen = whitePieces[i];
                }
                else if (whitePieces[i].getConfigurationStringElement().Equals("wB"))
                {
                    if (whiteBishop1 == null)
                        whiteBishop1 = whitePieces[i];
                    else
                        whiteBishop2 = whitePieces[i];
                }
                else if (whitePieces[i].getConfigurationStringElement().Equals("wR"))
                {
                    if (whiteRook1 == null)
                        whiteRook1 = whitePieces[i];
                    else
                        whiteRook2 = whitePieces[i];
                }
                else if (whitePieces[i].getConfigurationStringElement().Equals("wH"))
                {
                    if (whiteHorse1 == null)
                        whiteHorse1 = whitePieces[i];
                    else
                        whiteHorse2 = whitePieces[i];
                }
                else if (whitePieces[i].getConfigurationStringElement().Equals("wK"))
                {
                }
                else
                    throw new Exception("Wrong piece detected in ");



            }



            List<ChessPiece> blackPawns = new List<ChessPiece>();
            ChessPiece blackQueen = null;
            ChessPiece blackHorse1 = null, blackHorse2 = null;
            ChessPiece blackBishop1 = null, blackBishop2 = null;
            ChessPiece blackRook1 = null, blackRook2 = null;


            //black pawns
            for (int i = 0; i < blackPieces.Count; i++)
            {
                if (blackPieces[i] == null)
                    continue;
                if (blackPieces[i].getConfigurationStringElement().Equals("bP"))
                {
                    blackPawns.Add(blackPieces[i]);
                }
                else if (blackPieces[i].getConfigurationStringElement().Equals("bQ"))
                {
                    blackQueen = blackPieces[i];
                }
                else if (blackPieces[i].getConfigurationStringElement().Equals("bB"))
                {
                    if (blackBishop1 == null)
                        blackBishop1 = blackPieces[i];
                    else
                        blackBishop2 = blackPieces[i];
                }
                else if (blackPieces[i].getConfigurationStringElement().Equals("bR"))
                {
                    if (blackRook1 == null)
                        blackRook1 = blackPieces[i];
                    else
                        blackRook2 = blackPieces[i];
                }
                else if (blackPieces[i].getConfigurationStringElement().Equals("bH"))
                {
                    if (blackHorse1 == null)
                        blackHorse1 = blackPieces[i];
                    else
                        blackHorse2 = blackPieces[i];
                }
                else if (blackPieces[i].getConfigurationStringElement().Equals("bK"))
                {
                }
                else
                    throw new Exception("Wrong piece detected in ");



            }*/





        }

        //calculateHeuristic();
    }


   



    private void createEmptyBoard()
    {
        board = new List<List<ChessPiece>>();
        for (int i = 0; i < 8; i++)
        {
            List<ChessPiece> temp = new List<ChessPiece>();
            for (int j = 0; j < 8; j++)
            {
                temp.Add(null);
            }
            board.Add(temp);
        }

        //configuration_str = new StringBuilder( helper.ReadString("Assets\\Resources\\configurationEmpty.txt"));
    }

    public string getCurrentConfiguration()
    {
        if (configuration_str_cache.Length > 200)//valid
            return configuration_str_cache;
        else
        {
            configuration_str_cache = configuration_str.ToString();
            return configuration_str_cache;
        }

    }


    public static string readConfigurationFromFile() 
    {
        return helper.ReadString("Assets\\Resources\\configuration.txt");
    }

    public static void writeConfigurationToFile(string configuration)
    {
        helper.WriteString("Assets\\Resources\\configuration.txt", configuration, false);
    }

    
    void addPiece(ChessPiece p)
    {
        if (p != null)
        {
            board[p.getX()][p.getY()] = p;
            if (allPieces.ContainsKey(p.getColor()))
            {
                allPieces[p.getColor()].Add(p);
                //edit configuration str to reflect this, coord 2d starts from topleft like image
                setConfigurationString(p.getCoord(), p.getConfigurationStringElement());



            }
            else
            {
                allPieces[p.getColor()] = new List<ChessPiece>();
                allPieces[p.getColor()].Add(p);

                
                setConfigurationString(p.getCoord(), p.getConfigurationStringElement());
            }
        }
        else 
        {

        }
    }


    public List<ChessPiece> getOppositonPieces(Color color)
    {
        if (color == Color.Black)
        {
            return allPieces[Color.White]; //all white
        }
        else
        {
            return allPieces[Color.Black]; //all black
        }
    }

    public List<ChessPiece> getMyPieces(Color color)
    {
        return allPieces[color]; 
    }

    void setConfigurationString(Coordinates2D coord, string str) 
    {
        if (str.Length != 2)
            throw new System.Exception(" conf str len is not 2" + str + " " + str.Length);

        int x = coord.x;
        int y = coord.y;

        int index = (26 * x) + (3 * y);
        //we have to update index and index+1



        //String code = "";

        try
        {
           //TODO: figure out why sometimes config has kings but config_str does not
            configuration_str[index] = str[0];
            configuration_str[index + 1] = str[1];
        }
        catch (Exception e) 
        {
            Debug.Log(e.Message + " error in setConfigurationString, index was " + index);
        }
        //edit configuration str to reflect this

        configuration_str_cache = "";//because the String builder has changed it will be restored in the next get call
    }

    //we expect this has been called correctly, no handling in here
    //also takes care of conquer at configuration level
    //we clear movesCache
    public void setPieceLocation(ChessPiece pc, Coordinates2D newLocation, bool realOrFake, bool skipWinCheck = false)//real means we are really moving the piece, only then we want to check for a win, if not and its just a way of getting moves, we will not check
    {
        //helper.DebugLogWithTS("setPieceLocation called, " + pc + " " + newLocation);

        ChessPiece newLocationChessPiece = getPieceAtCoordinates2D(newLocation);


        if (pc.isPieceKing()) 
        {
            //something wierd is happening for bp
            //helper.DebugLogWithTS(" ");
        }

        if (newLocationChessPiece == null)
        {//no piece ther we can move it easily
            //helper.DebugLogWithTS("setPieceLocation called, " + pc.getCoord() + " " + newLocation + "easy case");
            board[pc.getX()][pc.getY()] = null;
            if(realOrFake)          //we only want to change config if we know its a real move
                setConfigurationString(pc.getCoord(), " -");  //set old coord to empty
            board[newLocation.x][newLocation.y] = pc;
            pc.setXY(newLocation.x, newLocation.y);
            if (realOrFake)         //we only want to change config if we know its a real move
                setConfigurationString(pc.getCoord(), pc.getConfigurationStringElement());   //set new coord to elem


            //calculateHeuristic();

            if (realOrFake)
            {
                if (!skipWinCheck)
                    checkForWin(pc.getColor());
            }

        }

        else if(newLocationChessPiece.getColor() != pc.getColor())
        {//there is a piece, we have to conquer it first then move it
            //helper.DebugLogWithTS("setPieceLocation called, " + pc.getCoord() + " " + newLocation + "hard case");
            if (newLocationChessPiece.isPieceKing()) 
            {
                //we are removing king, this should never happen
                throw new Exception("This happens when king has no where to go, hence other team won");
            }
            board[newLocationChessPiece.getX()][newLocationChessPiece.getY()] = null;
            List<ChessPiece> sameColorPieces = allPieces[newLocationChessPiece.getColor()];
            for (int i = 0; i < sameColorPieces.Count; i++) 
            {
                if (sameColorPieces[i] == newLocationChessPiece) 
                {
                    sameColorPieces[i] = null;
                }
            }
            if (realOrFake)
                setConfigurationString(newLocationChessPiece.getCoord(), " -");
            
            //now we have removed the piece from all memory in this set of configuration, now we will move it.

            setPieceLocation(pc, newLocation, realOrFake, skipWinCheck);//this will go into 1st if now

        }

    }

    public Heuristic getHeuristic(Color colorToMove)
    {
        return calculateHeuristicImpl(colorToMove);
    }

    //we will cacl heuristic for both sides
    private Heuristic calculateHeuristicImpl(Color colorToMove)
    {
        /*
        f(p) = 200(K - K')
       + 9(Q - Q')
       + 5(R - R')
       + 3(B - B' + N-N')
       + 1(P - P')
       - 0.5(D - D' + S-S' + I - I')
       + 0.1(M - M') + ...

KQRBNP = number of kings, queens, rooks, bishops, knights and pawns
D, S, I = doubled, blocked and isolated pawns
M = Mobility(the number of legal moves)*/

        


        List<Coordinates2D> whiteKingMoves = new List<Coordinates2D>();
        if(wking != null)
            whiteKingMoves = getPossibleMoves(wking, true);


        List<Coordinates2D> blackKingMoves = new List<Coordinates2D>();
        if (bking != null)
            blackKingMoves = getPossibleMoves(bking, true);

        List<Coordinates2D> whiteQueenMoves = new List<Coordinates2D>();
        if (whiteQueen != null)
            whiteQueenMoves = getPossibleMoves(whiteQueen, true);

        List<Coordinates2D> blackQueenMoves = new List<Coordinates2D>();
        if (blackQueen != null)
            blackQueenMoves = getPossibleMoves(blackQueen, true);

        List<Coordinates2D> whitePawnMoves = new List<Coordinates2D>();
        for (int i = 0; i < whitePawns.Count; i++)
        {
            if (whitePawns[i] != null)
                whitePawnMoves.AddRange(getPossibleMoves(whitePawns[i], true));
        }

        List<Coordinates2D> blackPawnMoves = new List<Coordinates2D>();
        for (int i = 0; i < blackPawns.Count; i++)
        {
            if (blackPawns[i] != null)
                blackPawnMoves.AddRange(getPossibleMoves(blackPawns[i], true));
        }


        List<Coordinates2D> blackBishopMoves = new List<Coordinates2D>();
        if (blackBishop1 != null) 
        {
            blackBishopMoves.AddRange(getPossibleMoves(blackBishop1, true));
        }
        if (blackBishop2 != null)
        {
            blackBishopMoves.AddRange(getPossibleMoves(blackBishop2, true));
        }

        List<Coordinates2D> whiteBishopMoves = new List<Coordinates2D>();
        if (whiteBishop1 != null)
        {
            whiteBishopMoves.AddRange(getPossibleMoves(whiteBishop1, true));
        }
        if (whiteBishop2 != null)
        {
            whiteBishopMoves.AddRange(getPossibleMoves(whiteBishop2, true));
        }



        List<Coordinates2D> blackRookMoves = new List<Coordinates2D>();
        if (blackRook1 != null)
        {
            blackRookMoves.AddRange(getPossibleMoves(blackRook1, true));
        }
        if (blackRook2 != null)
        {
            blackRookMoves.AddRange(getPossibleMoves(blackRook2, true));
        }
        List<Coordinates2D> whiteRookMoves = new List<Coordinates2D>();
        if (whiteRook1 != null)
        {
            whiteRookMoves.AddRange(getPossibleMoves(whiteRook1, true));
        }
        if (whiteRook2 != null)
        {
            whiteRookMoves.AddRange(getPossibleMoves(whiteRook2, true));
        }




        List<Coordinates2D> blackHorseMoves = new List<Coordinates2D>();
        if (blackHorse1 != null)
        {
            blackHorseMoves.AddRange(getPossibleMoves(blackHorse1, true));
        }
        if (blackHorse2 != null)
        {
            blackHorseMoves.AddRange(getPossibleMoves(blackHorse2, true));
        }
        List<Coordinates2D> whiteHorseMoves = new List<Coordinates2D>();
        if (whiteHorse1 != null)
        {
            whiteHorseMoves.AddRange(getPossibleMoves(whiteHorse1, true));
        }
        if (whiteHorse2 != null)
        {
            whiteHorseMoves.AddRange(getPossibleMoves(whiteHorse2, true));
        }

        // --- Material counts (piece presence, not move count) ---
        int wK = wking       != null ? 1 : 0;
        int bK = bking       != null ? 1 : 0;
        int wQ = whiteQueen  != null ? 1 : 0;
        int bQ = blackQueen  != null ? 1 : 0;
        int wR = (whiteRook1   != null ? 1 : 0) + (whiteRook2   != null ? 1 : 0);
        int bR = (blackRook1   != null ? 1 : 0) + (blackRook2   != null ? 1 : 0);
        int wB = (whiteBishop1 != null ? 1 : 0) + (whiteBishop2 != null ? 1 : 0);
        int bB = (blackBishop1 != null ? 1 : 0) + (blackBishop2 != null ? 1 : 0);
        int wN = (whiteHorse1  != null ? 1 : 0) + (whiteHorse2  != null ? 1 : 0);
        int bN = (blackHorse1  != null ? 1 : 0) + (blackHorse2  != null ? 1 : 0);
        int wP = 0;
        for (int p = 0; p < whitePawns.Count; p++) if (whitePawns[p] != null) wP++;
        int bP = 0;
        for (int p = 0; p < blackPawns.Count; p++) if (blackPawns[p] != null) bP++;

        // --- Mobility counts (reuse already-computed move lists) ---
        int wMoves = whiteKingMoves.Count + whiteQueenMoves.Count + whiteRookMoves.Count
                   + whiteBishopMoves.Count + whiteHorseMoves.Count + whitePawnMoves.Count;
        int bMoves = blackKingMoves.Count + blackQueenMoves.Count + blackRookMoves.Count
                   + blackBishopMoves.Count + blackHorseMoves.Count + blackPawnMoves.Count;

        // Terminal detection: checkmate or stalemate
        if (colorToMove == Color.White && wMoves == 0)
        {
            bool inCheck = isKingUnderAttack(Color.White, false).Count > 0;
            return new Heuristic(inCheck ? -100000 : 0);
        }
        if (colorToMove == Color.Black && bMoves == 0)
        {
            bool inCheck = isKingUnderAttack(Color.Black, false).Count > 0;
            return new Heuristic(inCheck ? 100000 : 0);
        }

        int score = 200 * (wK - bK)
                  +   9 * (wQ - bQ)
                  +   5 * (wR - bR)
                  +   3 * (wB - bB)
                  +   3 * (wN - bN)
                  +   1 * (wP - bP)
                  + (int)(0.1f * (wMoves - bMoves));

        return new Heuristic(score);
    }

    

    //TODO: add caching
    Dictionary<Color,ChessPiece> findKings()
    {
        

        if (bking != null &&  wking != null)
        {
            dictKings[Color.Black] = bking;
            dictKings[Color.White] = wking;

            return dictKings;
        }

        List<ChessPiece> blackPieces = getOppositonPieces(Color.White);

        

        List<ChessPiece> whitePieces = getMyPieces(Color.White);




        //find white king
        for (int i = 0; i < whitePieces.Count; i++)
        {
            if (whitePieces[i] != null &&  whitePieces[i].isPieceKing())
            {
                wking = whitePieces[i]; break;
            }
        }
        if (wking == null)
        {
            helper.DebugLogWithTS("Impossible event, king cannot be found white");
        }


        //find opp king
        for (int i = 0; i < blackPieces.Count; i++)
        {
            if (blackPieces[i]!=null && blackPieces[i].isPieceKing())
            {
                bking = blackPieces[i]; break;
            }
        }
        if (bking == null)
        {
            helper.DebugLogWithTS("Impossible event, king cannot be found black");
        }


        dictKings[Color.Black] = bking;
        dictKings[Color.White] = wking;

        return dictKings;
    }




    public List<Coordinates2D> getPossibleMoves(ChessPiece p, bool checkKingUnderAttack)
    {
 
        if (checkKingUnderAttack == false)
        {//means we dont want to check , can assume king is sagfe
            return p.getPossibleMovesImpl( this);
        }

        List<Coordinates2D> moves =  p.getPossibleMovesImpl( this);

        List<Coordinates2D> movesReturn = new List<Coordinates2D>();

        //helper.DebugLogWithTS("getPossibleMoves() " + p + checkKingUnderAttack + moves.Count);

        //check whether move puts king under attack, if so its not valid
        for (int i = 0; i < moves.Count; i++)
        {

            //ChessBoardConfig newBoard = this.DeepCopy();
            //helper.DebugLogWithTS("getPossibleMoves() " + p + " " + checkKingUnderAttack + " " + moves.Count + " i " + i);

            ChessPiece pTemp = this.getPieceAtCoordinates2D(moves[i]);  //store piece at loctn of move for later revival

            Coordinates2D oldPCoords = p.getCoord().Clone();

            //ChessPiece pNewBoard = this.getPieceAtCoordinates2D(p.getCoord());

            if (pTemp != null   &&  pTemp.isPieceKing()) 
            {
                //if the move has king on it, we win, no need to check if king is under attack
                //we already know this is a valid move
                movesReturn.Add(moves[i]);
                continue;

            }


            this.setPieceLocation(p, moves[i], false); //if there is a piece there it will try to remove it from board and allPieces,so pTemp will be removed

            if (pTemp != null)
                pTemp.setXY(-1, -1);//set it to bad value so does not get used


            Dictionary<Coordinates2D, ChessPiece> dictNew = this.isKingUnderAttack(p.getColor(), false);
            //this.checkForWin(p.getColor());


            this.setPieceLocation(p, oldPCoords,false);  //set p back

            if (pTemp != null)//set ptemp back
            {
                pTemp.setXY(moves[i].x, moves[i].y);
                this.addPiece(pTemp);
                this.setPieceLocation(pTemp, moves[i],false);
                
            }
            
            if (dictNew.Count == 0)
            {//if king is no more under attack after this move its a valid move.
                movesReturn.Add(moves[i]);
            }
            
        }

        return movesReturn;
    }
   

    


    //returns all objects that the king is under attack from
    //for checking mate args
    //dict has posn that piece is attacking from and GO of piece that is attacking
    public Dictionary< Coordinates2D, ChessPiece> isKingUnderAttack(Color color, bool needAllInfo)
    {
        //get all opp color pieces
        //check their next moves, if any of them puts king under attack put in array


        Dictionary<Coordinates2D, ChessPiece> dict = new Dictionary<Coordinates2D, ChessPiece>();

        List<ChessPiece> oppPieces = getOppositonPieces(color);

        List<ChessPiece> samePieces = getMyPieces(color);

        Dictionary<Color, ChessPiece>  kings = findKings();

        for (int i = 0; i < oppPieces.Count; i++)
        {
            if (oppPieces[i] == null)
                continue;

            Coordinates2D kingLocationTemp = null;

            try
            {
                kingLocationTemp = kings[color].getCoord();

            }
            catch (Exception e) 
            {
                  helper.DebugLogWithTS("Kings not found" + e.Message);
            }

            List<Coordinates2D> moves = getPossibleMoves(oppPieces[i],false);

            if (moves == null)
                continue;


            //optimiztion
            if (oppPieces[i].getConfigurationStringElement().Equals("P")    && helper.squaredDistance(kingLocationTemp, oppPieces[i].getCoord()) > 4)
                continue;
            //pawn can never put king under attack if it is very far away


            if (oppPieces[i].getConfigurationStringElement().Equals("K")  && helper.squaredDistance(kingLocationTemp, oppPieces[i].getCoord()) > 4)
                continue;
            //king can never put king under attack if it is very far away


            if (oppPieces[i].getConfigurationStringElement().Equals("B")  &&   Mathf.Pow(kingLocationTemp.x - oppPieces[i].getX(),2)- Mathf.Pow(kingLocationTemp.y - oppPieces[i].getY(), 2) > 2        )
                continue;
            //bishop can never put king under attack if its dx and dy are not similar



            if (oppPieces[i].getConfigurationStringElement().Equals("R") &&
                (kingLocationTemp.x - oppPieces[i].getX()) != 0 &&
                (kingLocationTemp.y - oppPieces[i].getY()) != 0)
                continue;
            //rook can never put king under attack if neither dx nor dy is zero (not on same rank or file)



            for (int j = 0; j < moves.Count; j++)
            {

                if (moves[j] == null || kingLocationTemp == null)
                {
                    Debug.Log("Wierd...." + moves[j] + " k " + kingLocationTemp);
                    throw new Exception("somehow something is null");
                }

                if (moves[j].x == kingLocationTemp.x && moves[j].y == kingLocationTemp.y)
                {
                    //add to dict what position attack come from and what piece is making attack.
                    dict.Add(oppPieces[i].getCoord(), oppPieces[i]);
                    if (needAllInfo == false)
                        return dict;

                }
            }

        }


        return dict;

    }


    public ChessPiece getPieceAtCoordinates2D(Coordinates2D q) 
    {
        return board[q.x][q.y];
    }



    public ChessBoardConfig DeepCopy()
    {
        ChessBoardConfig copy = new ChessBoardConfig();

        // Copy config string directly — no re-parsing
        string configStr = getCurrentConfiguration();
        copy.configuration_str = new StringBuilder(configStr);
        copy.configuration_str_cache = configStr;

        // Clone every live piece and wire it into board + individual refs
        foreach (Color color in allPieces.Keys)
        {
            List<ChessPiece> srcList = allPieces[color];
            List<ChessPiece> dstList = new List<ChessPiece>(srcList.Count);
            copy.allPieces[color] = dstList;

            for (int idx = 0; idx < srcList.Count; idx++)
            {
                ChessPiece src = srcList[idx];
                if (src == null) { dstList.Add(null); continue; }

                ChessPiece dst = ClonePiece(src);
                dstList.Add(dst);
                copy.board[dst.getX()][dst.getY()] = dst;
                copy.RegisterPieceRef(dst);
            }
        }

        return copy;
    }

    private static ChessPiece ClonePiece(ChessPiece p)
    {
        Color c = p.getColor();
        Coordinates2D coord = new Coordinates2D(p.getX(), p.getY());
        char type = p.getConfigurationStringElement()[1];
        switch (type)
        {
            case 'P': return new PawnImpl(c, coord);
            case 'B': return new BishopImpl(c, coord);
            case 'H': return new HorseImpl(c, coord);
            case 'K': return new KingImpl(c, coord);
            case 'Q': return new QueenImpl(c, coord);
            case 'R': return new RookImpl(c, coord);
            default: throw new Exception("ClonePiece: unknown type " + type);
        }
    }

    private void RegisterPieceRef(ChessPiece p)
    {
        char type = p.getConfigurationStringElement()[1];
        if (p.getColor() == Color.White)
        {
            switch (type)
            {
                case 'K': wking        = p; break;
                case 'Q': whiteQueen   = p; break;
                case 'P': whitePawns.Add(p); break;
                case 'R': if (whiteRook1   == null) whiteRook1   = p; else whiteRook2   = p; break;
                case 'B': if (whiteBishop1 == null) whiteBishop1 = p; else whiteBishop2 = p; break;
                case 'H': if (whiteHorse1  == null) whiteHorse1  = p; else whiteHorse2  = p; break;
            }
        }
        else
        {
            switch (type)
            {
                case 'K': bking        = p; break;
                case 'Q': blackQueen   = p; break;
                case 'P': blackPawns.Add(p); break;
                case 'R': if (blackRook1   == null) blackRook1   = p; else blackRook2   = p; break;
                case 'B': if (blackBishop1 == null) blackBishop1 = p; else blackBishop2 = p; break;
                case 'H': if (blackHorse1  == null) blackHorse1  = p; else blackHorse2  = p; break;
            }
        }
    }


    public bool checkForWin(Color color) 
    {
        //need to check if king of opp is safe or not
        //either king should have a valid move or some piece from opposition should(If there is a valid move that means king is safe)
        Dictionary<Coordinates2D, ChessPiece> oppKingUnderAttack = isKingUnderAttack(helper.not(color), true);

        if (oppKingUnderAttack != null && oppKingUnderAttack.Count > 0)
        {//means king under attack

            //now we will check all opp pieces, if any of them has a valid move means game still on

            List<ChessPiece> oppPieces =getOppositonPieces(color);

            for (int i = 0; i < oppPieces.Count; i++)
            {
                if (oppPieces[i] == null)
                    continue;

                List<Coordinates2D> moves = getPossibleMoves(oppPieces[i], true);

                if (moves.Count > 0)
                {
                    //atleast one valid move found
                    return true;
                }

            }

            //if it reaches here means no valid moves in opp were found, means we won the match.....
            helper.DebugLogWithTS(color + " wins");

            return false;
        }

        return true;
    }

}

public class Heuristic 
{
    int value = 0;
    public Heuristic(int h) 
    {
        value = h;
    }
    public int getValue() 
    {
        return value;
    }
}

