using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCordinator : MonoBehaviour
{
    // Start is called before the first frame update

    GameObject cameraGO;// = GameObject.Find("Main Camera");
    spawnBoard board;

    Color oppositionPlayerColor;
    int runOnlyOnce = 5;int run = 0;
    TreeNode mainRoot = null;

    Color currentColorCache = Color.White;


    Dictionary<string, TreeNode> TreeNodeCache = new Dictionary<string, TreeNode>();
    private int reps = 16;

    void Start()
    {
        //lets assume 1st player is always white and our player....

        cameraGO = GameObject.Find("Main Camera");
        board = cameraGO.AddComponent<spawnBoard>();
        board.spawn();
        currentColorCache = Color.Black; // always start with white moves.
        oppositionPlayerColor = Color.White;

        
    }

    // Update is called once per frame
    void Update()
    {
        //if state of current color changes, that means move has been made, so we would like to recalc the tree
        if (currentColorCache == CurrentColor.getCurrentColor())
        {
            return;
        }
        else
        {
            currentColorCache = CurrentColor.getCurrentColor();
            //move has been made
            if (true)//CurrentColor.getCurrentColor() == oppositionPlayerColor)
            {
                /*if (run < runOnlyOnce)
                { run++; }
                else
                    return;
                //temp above
                */


                ChessBoardConfig startingConfig = board.getChessConfig();
                List<List<GameObject>> piecesGO = board.getPiecesGO(); //1st list white, 2nd black

                Queue<TreeNode> bfsQueue = new Queue<TreeNode>();


                //lets try making a move. //then calc move of other side // then our side again


                //we also want to maintain the tree to traverse later so that we can find the Best move
                //the tree will have a structure called treenode
                //we will only save root, others will be obtained from inside it.
                int counter = 0;
                float repsTS = Time.realtimeSinceStartup;

                TreeNode root = null;//root will have a empty(null) parent
                if (mainRoot == null) //starting pt
                {
                    mainRoot = new TreeNode();
                    root = mainRoot;
                    root.move = new Move() { configBeforeMove = startingConfig, moveCord = null, pc = null, configAfterMove = null };
                    root.parentNode = null;
                    root.move.configBeforeMove.calculateHeuristic(root.move.configBeforeMove.getCurrentConfiguration());
                    bfsQueue.Enqueue(root);
                }
                else
                {
                    //search for node in cache, if present use it directly, else make new
                    ChessBoardConfig config = board.getChessConfig();
                    if (TreeNodeCache.ContainsKey(config.getCurrentConfiguration()) == true)
                    {
                        root = TreeNodeCache[config.getCurrentConfiguration()];
                        //now we need to make the bfsQueue correctly, parse the tree from root for all nodes until we get nodes with no children, such nodes will go into bfsQ

                        //we need to perform bfs here as well to get such nodes
                        Queue<TreeNode> q = new Queue<TreeNode>();

                        q.Enqueue(root);

                        while (q.Count > 0)
                        {
                            TreeNode n = q.Dequeue();
                            List<TreeNode> children = n.childrenNodes;
                            if (children == null || children.Count == 0)
                            {
                                bfsQueue.Enqueue(n);   //add it to the main q as its children need to be explored
                                continue;
                            }



                            for (int i = 0; i < children.Count; i++)
                            {
                                q.Enqueue(children[i]);
                            }
                            counter++;  //as this also counts as a rep
                        }

                    }
                    else//hard to believe this will happen as we except atleast 1 branch to be created for all moves
                    {
                        root = new TreeNode();
                        helper.DebugLogWithTS("Root selected in wierd way");

                        root.move = new Move() { configBeforeMove = config, moveCord = null, pc = null, configAfterMove = null };
                        root.move.configBeforeMove.getHeuristic();
                        root.parentNode = null;
                        bfsQueue.Enqueue(root);
                    }
                }


                helper.DebugLogWithTS("Root is " + root.move.ToString());




                while (bfsQueue.Count > 0)
                {
                    counter++;

                    TreeNode node = bfsQueue.Dequeue();
                    Color prevMoveColor = helper.not(CurrentColor.getCurrentColor());//helper.not(oppositionPlayerColor);//default
                    if (node.move.pc != null)
                        prevMoveColor = node.move.pc.getColor();

                    //apply move so that config in the tree gets updated
                    float timeDeepcopyTS = Time.realtimeSinceStartup;
                    //helper.DebugLogWithTS("Before DeepcopyTS");



                    float timeFindAllMovesTS = Time.realtimeSinceStartup;
                    ChessBoardConfig config = node.move.configAfterMove;
                    if (config == null)
                        config = node.move.configBeforeMove;
                    List<KeyValuePair<ChessPiece, Coordinates2D>> moves = FindAllMoves(helper.not(prevMoveColor), ref config); //find moves for opp of parent
                                                                                                                       //helper.DebugLogWithTS("After FindAllMoves" + (Time.realtimeSinceStartup - timeFindAllMovesTS));



                    List<TreeNode> childrenNodes = new List<TreeNode>();  //to store childeren of node to use later



                    for (int i = 0; i < moves.Count; i++)
                    {
                        ChessBoardConfig newConfig = node.move.configAfterMove;
                        if (newConfig == null)
                            newConfig = node.move.configBeforeMove;
                        newConfig = newConfig.DeepCopy();

                        //helper.DebugLogWithTS("After DeepcopyTS" + (Time.realtimeSinceStartup - timeDeepcopyTS));
                        if (moves[i].Value != null)
                        {
                            //checking if we are going to capture king bu the current move.
                            ChessPiece temp = newConfig.getPieceAtCoordinates2D(moves[i].Value);
                            if (temp != null && temp.isPieceKing())
                            {
                                //there is king here, and this move means king will be captured, we dont want to build tree after this case
                                continue;
                            }


                            float timesetPieceLocationTS = Time.realtimeSinceStartup;
                            //helper.DebugLogWithTS("Before setPieceLocationTS");
                            ChessPiece pcToMove = newConfig.getPieceAtCoordinates2D(moves[i].Key.getCoord());
                            newConfig.setPieceLocation(pcToMove, moves[i].Value, true);
                            //helper.DebugLogWithTS("After setPieceLocationTS" + (Time.realtimeSinceStartup - timesetPieceLocationTS));
                        }
                        newConfig.getHeuristic();//saves the heuristic in newConfig var, bcs allMoves have been gotten, it will be faster as it was saved in the cache
                        var configTemp = node.move.configAfterMove;
                        if (configTemp == null)
                            configTemp = node.move.configBeforeMove;

                        configTemp = configTemp.DeepCopy();
                        Move move = new Move() { configBeforeMove = configTemp,  pc = configTemp.getPieceAtCoordinates2D(moves[i].Key.getCoord())// moves[i].Key
                            ,moveCord = moves[i].Value, configAfterMove = newConfig };

                        TreeNode nodeChild = new TreeNode() { move = move, childrenNodes = null, parentNode = node };
                        TreeNodeCache[newConfig.getCurrentConfiguration()] = nodeChild;

                        childrenNodes.Add(nodeChild);
                        bfsQueue.Enqueue(nodeChild);

                    }
                    node.childrenNodes = childrenNodes;  //this takes care of building the tree


                    if (counter > reps)
                        break;
                }
                helper.DebugLogWithTS(reps + " reps " + (Time.realtimeSinceStartup - repsTS), 1);

                //find max heuristic config from tree, so that we can recommend best move to user
                //take root, go to children, if same color as root, then maximize heuristic otherwise min.

                (int max_H, TreeNode nodeC) = dfsToFindMaxHeuristic(root, root.move.pc != null ? root.move.pc.getColor() : Color.White, -32000);
                TreeNode current = nodeC;
                while (current != null && current.parentNode != null)
                {
                    Debug.Log(current.move.configBeforeMove.getCurrentConfiguration() + " " + current.move.pc.getConfigString() + " " + helper.convertCoordinates2DToChessCoordinates(current.move.moveCord));
                    if (current.parentNode == root)
                        break;
                    current = current.parentNode;
                }

                //now the current should be the best move
                helper.DebugLogWithTS(current.move.pc.getConfigString() + " " + helper.convertCoordinates2DToChessCoordinates(current.move.moveCord));


            }






            //write code here to go to 2nd level from top and pick the best child so that the bottomost/anything>2nd level is the best
            /*GameObject pieceGO = board.getGOFromChessPiece(move.pc.getCoord());

            PieceGOImpl piece = pieceGO.GetComponent<PieceGOImpl>();

            piece.moveToLocation(helper.convertCoordinates2DToChessCoordinates(move.move), pieceGO.transform.position);//this sets config*/


        }
    }


        

    private (int, TreeNode) dfsToFindMaxHeuristic(TreeNode root, Color c, int maxH)
    { 
        TreeNode maxNode = null;
        if (root.childrenNodes == null)
            return (maxH, root);
        foreach (var childNode in root.childrenNodes) 
        {
            Heuristic h = childNode.move.configAfterMove.getHeuristic() ;
            if ( h== null)
                continue;
            

            (int maxHret, TreeNode maxNodeRet) = dfsToFindMaxHeuristic(childNode, c, maxH);

            int heuristic = h.getValue();
            if (childNode.move.pc.getColor() != c)
            {
                heuristic = -h.getValue();
            }

            try
            {
                //helper.DebugLogWithTS("heuristic is  " + heuristic.ToString() + " " + childNode.move.configBeforeMove.getCurrentConfiguration() + "\n"
                //   + childNode.move.pc.getConfigString() + " " + helper.convertCoordinates2DToChessCoordinates(childNode.move.moveCord));
            }
            catch (Exception ex) 
            {
                helper.DebugLogWithTS("caught");
            }

            if (heuristic > maxH)
            {
                maxH = heuristic;
                maxNode = childNode;
            }
            if (maxHret > maxH)
            {
                maxH = maxHret;
                maxNode = maxNodeRet;
            }
        }

        return (maxH, maxNode);
    }


    /*
    ChessBoardConfig newConfig = startingConfig.DeepCopy();
    newConfig.setPieceLocation(newConfig.getPieceAtCoordinates2D(move.pc.getCoord()), move.move, true);

    float unitRand = Random.value;
    int randNum = (int)((float)(allMoves.Count) * unitRand);
    randNum = Mathf.Abs(randNum);

    ChessPiece pc = allMoves[randNum].Key;
    Coordinates2D coordNewLocation = allMoves[randNum].Value;


    Move move = new Move()
    {
        config = config,
        pc = pc,
        move = coordNewLocation

    };


    //lets try making a move. //then calc move of other side // then our side again





    Move move2 = FindNextMove(helper.not(oppositionPlayerColor), ref newConfig);
    ChessBoardConfig newConfig2 = newConfig.DeepCopy();
    newConfig2.setPieceLocation(newConfig.getPieceAtCoordinates2D(move2.pc.getCoord()), move2.move, true);
    */
    List<KeyValuePair<ChessPiece, Coordinates2D>> FindAllMoves(Color color, ref ChessBoardConfig config)
    {



        List<ChessPiece> oppPieces = config.getMyPieces(color);

        List<KeyValuePair<ChessPiece, Coordinates2D>> allMoves = new List<KeyValuePair<ChessPiece, Coordinates2D>>();

        for (int i = 0; i < oppPieces.Count; i++)
        {
            ChessPiece pcTemp = oppPieces[i];

            if (pcTemp == null)
                continue;

            List<Coordinates2D> moves = config.getPossibleMoves(pcTemp, true);

            for (int j = 0; j < moves.Count; j++)
            {
                allMoves.Add(new KeyValuePair<ChessPiece, Coordinates2D>(pcTemp, moves[j]));
            }

        }


        return allMoves;





    }
}



public static class CurrentColor 
{
    static Color color = Color.White;


    public static Color getCurrentColor() 
    {
        return color;
    }

    public static void ChangeCurrentColor() 
    {
        if (color == Color.Black) 
        {
            color = Color.White;
        }
        else if (color == Color.White)
        {
            color = Color.Black;
        }
    }

}

public class Move 
{
    public ChessPiece pc;                       //pc that will move
    public ChessBoardConfig configBeforeMove;             //config before move
    public Coordinates2D moveCord;              //pc will move to this location
    public ChessBoardConfig configAfterMove;


    public override String ToString()
    {
        string pcStr = pc?.getConfigString() ?? "NoPiece";
        string coordStr = pc?.getCoord()?.ToString() ?? "NoCoord";
        string moveStr = (moveCord != null) ? helper.convertCoordinates2DToChessCoordinates(moveCord) : "NoMove";
        string configStr = configBeforeMove?.getCurrentConfiguration() ?? "NoConfig";

        return $"{pcStr} {coordStr} {moveStr} {configStr}";
    }
}


public class TreeNode
{
    public Move move;

    public List<TreeNode> childrenNodes;

    public TreeNode parentNode; 
}