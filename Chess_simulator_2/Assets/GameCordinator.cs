using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCordinator : MonoBehaviour
{
    GameObject cameraGO;
    spawnBoard board;

    Color aiColor = Color.Black;        // AI plays Black; human plays White
    Color currentColorCache = Color.White;
    private const int SearchDepth = 3;  // depth-3 minimax with alpha-beta

    void Start()
    {
        cameraGO = GameObject.Find("Main Camera");
        board = cameraGO.AddComponent<spawnBoard>();
        board.spawn();
        currentColorCache = Color.White;
    }

    void Update()
    {
        Color current = CurrentColor.getCurrentColor();
        if (current == currentColorCache)
            return;

        currentColorCache = current;

        if (current != aiColor)
            return;  // not the AI's turn

        ChessBoardConfig config = board.getChessConfig();
        float startTime = Time.realtimeSinceStartup;

        (int score, ChessPiece bestPiece, Coordinates2D bestMoveCord) =
            Minimax(config, SearchDepth, aiColor, int.MinValue, int.MaxValue);

        helper.DebugLogWithTS("AI search took " + (Time.realtimeSinceStartup - startTime).ToString("F3")
            + "s  score: " + score, 1);

        if (bestPiece != null && bestMoveCord != null)
        {
            string targetCoord = helper.convertCoordinates2DToChessCoordinates(bestMoveCord);
            helper.DebugLogWithTS("AI plays: " + bestPiece.getConfigString() + " -> " + targetCoord);

            GameObject pieceGO = board.getGOFromChessPiece(bestPiece.getCoord());
            if (pieceGO != null)
            {
                PieceGOImpl pieceImpl = pieceGO.GetComponent<PieceGOImpl>();
                pieceImpl.moveToLocation(targetCoord, pieceGO.transform.position);
            }
            else
            {
                helper.DebugLogWithTS("AI: could not find GO for piece at " + bestPiece.getCoord());
            }
        }
        else
        {
            helper.DebugLogWithTS("AI has no valid moves.");
        }
    }

    // Minimax with alpha-beta pruning.
    // Heuristic is always from White's perspective (positive = White winning).
    // White maximises, Black minimises.
    private (int, ChessPiece, Coordinates2D) Minimax(
        ChessBoardConfig config, int depth, Color colorToMove, int alpha, int beta)
    {
        if (depth == 0)
            return (config.getHeuristic(colorToMove).getValue(), null, null);

        List<KeyValuePair<ChessPiece, Coordinates2D>> moves = FindAllMoves(colorToMove, ref config);

        if (moves.Count == 0)
            return (config.getHeuristic(colorToMove).getValue(), null, null);

        // Captures first — better alpha-beta cutoffs
        moves.Sort((a, b) => {
            bool aC = config.getPieceAtCoordinates2D(a.Value) != null;
            bool bC = config.getPieceAtCoordinates2D(b.Value) != null;
            return bC.CompareTo(aC);
        });

        bool isMaximizing = (colorToMove == Color.White);
        int bestScore     = isMaximizing ? int.MinValue : int.MaxValue;
        ChessPiece      bestPiece    = null;
        Coordinates2D   bestMoveCord = null;

        foreach (var move in moves)
        {
            ChessBoardConfig newConfig = config.DeepCopy();
            ChessPiece pcToMove = newConfig.getPieceAtCoordinates2D(move.Key.getCoord());

            // guard: skip if target is a king (shouldn't happen with correct move gen)
            ChessPiece target = newConfig.getPieceAtCoordinates2D(move.Value);
            if (target != null && target.isPieceKing())
                continue;

            // skipWinCheck=true: update config string for DeepCopy but skip expensive
            // checkForWin() spam during search
            newConfig.setPieceLocation(pcToMove, move.Value, true, true);

            (int childScore, _, _) = Minimax(newConfig, depth - 1, helper.not(colorToMove), alpha, beta);

            if (isMaximizing)
            {
                if (childScore > bestScore)
                {
                    bestScore    = childScore;
                    bestPiece    = move.Key;
                    bestMoveCord = move.Value;
                }
                alpha = Math.Max(alpha, childScore);
            }
            else
            {
                if (childScore < bestScore)
                {
                    bestScore    = childScore;
                    bestPiece    = move.Key;
                    bestMoveCord = move.Value;
                }
                beta = Math.Min(beta, childScore);
            }

            if (beta <= alpha)
                break;  // alpha-beta cutoff
        }

        return (bestScore, bestPiece, bestMoveCord);
    }

    private List<KeyValuePair<ChessPiece, Coordinates2D>> FindAllMoves(Color color, ref ChessBoardConfig config)
    {
        List<ChessPiece> pcs = config.getMyPieces(color);
        List<KeyValuePair<ChessPiece, Coordinates2D>> allMoves =
            new List<KeyValuePair<ChessPiece, Coordinates2D>>();

        for (int i = 0; i < pcs.Count; i++)
        {
            ChessPiece pc = pcs[i];
            if (pc == null) continue;

            List<Coordinates2D> movesForPc = config.getPossibleMoves(pc, true);
            for (int j = 0; j < movesForPc.Count; j++)
                allMoves.Add(new KeyValuePair<ChessPiece, Coordinates2D>(pc, movesForPc[j]));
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
            color = Color.White;
        else if (color == Color.White)
            color = Color.Black;
    }
}
