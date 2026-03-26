using System;
using System.Collections.Generic;
using UnityEngine;

public class Solver
{
    public List<FaceMove> SolveCube(CubeState startState)
    {
        CubeState working = CloneState(startState);
        List<FaceMove> result = new List<FaceMove>();

        while (!AreAllEdgesSolved(working))
        {

            (int edgeTarget, bool flipped, bool isCycleBreak) = GetNextEdgeTarget(working);

            if (edgeTarget == -1)
                break;

            List<FaceMove> moves = SolveSingleEdge(edgeTarget, flipped);

            if (moves.Count == 0)
            {
                break;
            }

            ApplyMoves(working, moves);
            result.AddRange(moves);
        }

        if (NeedsParityAfterEdges(working))
        {
            List<FaceMove> parity = GetParityAlgorithm();
            ApplyMoves(working, parity);
            result.AddRange(parity);
        }


        while (!AreAllCornersSolved(working))
        {

            (int cornerTarget, int orientation, bool isCycleBreak) = GetNextCornerTarget(working);

            if (cornerTarget == -1)
                break;

            List<FaceMove> moves = SolveSingleCorner(cornerTarget, orientation);

            if (moves.Count == 0)
            {
                break;
            }

            ApplyMoves(working, moves);
            result.AddRange(moves);
        }

        return SimplifyMoves(result);
    }

    private (int cornerTarget, int orientation, bool isCycleBreak) GetNextCornerTarget(CubeState state)
    {
        CornerPiece bufferPiece = state.corners[2];

        if (bufferPiece.pieceId != 2)
        {
            int cornerTarget = bufferPiece.pieceId;
            int orientation = GetCornerTargetOrientationFromBuffer(bufferPiece.orientation);
            return (cornerTarget, orientation, false);
        }

        for (int pieceId = 0; pieceId < 8; pieceId++)
        {
            if (pieceId == 2)
                continue;

            int slot = state.FindCornerPosition(pieceId);

            if (slot == -1)
                continue;

            if (state.IsCornerSolved(slot))
                continue;

            CornerPiece piece = state.corners[slot];
            int orientation = GetCornerCycleBreakOrientation(piece.orientation);

            return (pieceId, orientation, true);
        }

        return (-1, 0, false);
    }

    private bool NeedsParityAfterEdges(CubeState state)
    {
        int inversionCount = 0;

        for (int i = 0; i < 8; i++)
        {
            for (int j = i + 1; j < 8; j++)
            {
                if (state.corners[i].pieceId > state.corners[j].pieceId)
                    inversionCount++;
            }
        }

        return (inversionCount % 2) == 1;
    }

    private List<FaceMove> GetParityAlgorithm()
    {
        return new List<FaceMove>
    {
        FaceMove.R, FaceMove.Ui, FaceMove.Ri, FaceMove.Ui,
        FaceMove.R, FaceMove.U, FaceMove.R, FaceMove.D,
        FaceMove.Ri, FaceMove.Ui, FaceMove.R, FaceMove.Di,
        FaceMove.Ri, FaceMove.U2, FaceMove.Ri, FaceMove.Ui
    };
    }

    List<FaceMove> SimplifyMoves(List<FaceMove> moves)
    {
        List<FaceMove> simplified = new List<FaceMove>();

        foreach (FaceMove move in moves)
        {
            if (simplified.Count == 0)
            {
                simplified.Add(move);
                continue;
            }

            FaceMove lastMove = simplified[simplified.Count - 1];

            if (GetMoveFace(lastMove) != GetMoveFace(move))
            {
                simplified.Add(move);
                continue;
            }

            int combinedTurns = (GetMoveTurns(lastMove) + GetMoveTurns(move)) % 4;

            simplified.RemoveAt(simplified.Count - 1);

            if (combinedTurns != 0)
                simplified.Add(CreateMove(GetMoveFace(move), combinedTurns));
        }

        return simplified;
    }

    char GetMoveFace(FaceMove move)
    {
        char[] table = new char[12]
        {
        'U','D','L','R','F','B',
        'u','d','l','r','f','b'
        };

        return table[(int)move / 3];
    }

    int GetMoveTurns(FaceMove move)
    {
        switch ((int)move % 3)
        {
            case 0: return 1;
            case 1: return 3;
            case 2: return 2;
        }

        throw new Exception("Invalid move");
    }

    FaceMove CreateMove(char face, int turns)
    {
        char[] table = new char[12]
        {
        'U','D','L','R','F','B',
        'u','d','l','r','f','b'
        };

        int faceIndex = -1;

        for (int i = 0; i < table.Length; i++)
        {
            if (table[i] == face)
            {
                faceIndex = i;
                break;
            }
        }

        if (faceIndex == -1)
            throw new Exception("Invalid face: " + face);

        int offset;

        switch (turns)
        {
            case 1: offset = 0; break;
            case 2: offset = 2; break;
            case 3: offset = 1; break;
            default: throw new Exception("Invalid turns: " + turns);
        }

        return (FaceMove)(faceIndex * 3 + offset);
    }

    private CubeState CloneState(CubeState source)
    {
        CubeState clone = new CubeState();

        for (int i = 0; i < 8; i++)
        {
            clone.corners[i] = new CornerPiece
            {
                pieceId = source.corners[i].pieceId,
                orientation = source.corners[i].orientation
            };
        }

        for (int i = 0; i < 12; i++)
        {
            clone.edges[i] = new EdgePiece
            {
                pieceId = source.edges[i].pieceId,
                orientation = source.edges[i].orientation
            };
        }

        for (int i = 0; i < 6; i++)
        {
            clone.centers[i] = new CenterPiece
            {
                pieceId = source.centers[i].pieceId
            };
        }

        return clone;
    }

    private void ApplyMoves(CubeState state, List<FaceMove> moves)
    {
        foreach (FaceMove move in moves)
        {
            state.ApplyMove(move);
        }
    }

    private bool AreAllEdgesSolved(CubeState state)
    {
        for (int i = 0; i < 12; i++)
        {
            if (!state.IsEdgeSolved(i))
                return false;
        }

        return true;
    }

    private bool AreAllCornersSolved(CubeState state)
    {
        for (int i = 0; i < 8; i++)
        {
            if (!state.IsCornerSolved(i))
                return false;
        }

        return true;
    }


    private int GetCornerCycleBreakOrientation(int pieceOrientation)
    {
        switch (pieceOrientation)
        {
            case 0:
                return 0;
            case 1:
                return 2;
            case 2:
                return 1;
            default:
                return 0;
        }
    }


    private int GetCornerTargetOrientationFromBuffer(int bufferOrientation)
    {
        switch (bufferOrientation)
        {
            case 0:
                return 0;
            case 1:
                return 2;
            case 2:
                return 1;
            default:
                return 1;
        }
    }

    private (int edgeTarget, bool flipped, bool isCycleBreak) GetNextEdgeTarget(CubeState state)
    {
        EdgePiece bufferPiece = state.edges[0];

        if (!(bufferPiece.pieceId == 0 && bufferPiece.orientation == 0))
        {
            int edgeTarget = bufferPiece.pieceId;
            bool flipped = bufferPiece.orientation == 1;

            if (edgeTarget != 0)
                return (edgeTarget, flipped, false);
        }

        for (int pieceId = 1; pieceId < 12; pieceId++)
        {
            int slot = state.FindEdgePosition(pieceId);

            if (slot == -1)
                continue;

            if (state.IsEdgeSolved(slot))
                continue;

            EdgePiece piece = state.edges[slot];
            bool flipped = piece.orientation == 1;

            return (pieceId, flipped, true);
        }

        return (-1, false, false);
    }

    public enum EdgeSwapAlgorithm
    {
        None,
        TPerm,
        JPerm
    }

    public List<FaceMove> SolveSingleEdge(int edgeTarget, bool flipped)
    {
        List<FaceMove> result = new List<FaceMove>();

        (List<FaceMove> setupMoves, EdgeSwapAlgorithm algorithm) = GetEdgeSetupData(edgeTarget, flipped);

        if (algorithm == EdgeSwapAlgorithm.None)
            return result;

        foreach (FaceMove move in setupMoves)
        {
            result.Add(move);
        }

        if (algorithm == EdgeSwapAlgorithm.TPerm)
        {
            foreach (FaceMove move in GetEdgeTPermAlgorithm())
            {
                result.Add(move);
            }
        }
        else if (algorithm == EdgeSwapAlgorithm.JPerm)
        {
            foreach (FaceMove move in GetEdgeJPermAlgorithm())
            {
                result.Add(move);
            }
        }

        setupMoves.Reverse();

        foreach (FaceMove move in setupMoves)
        {
            result.Add(ReverseMove(move));
        }

        return result;
    }

    public List<FaceMove> SolveSingleCorner(int cornerTarget, int orientation)
    {
        List<FaceMove> result = new List<FaceMove>();

        List<FaceMove> setupMoves = GetCornerSetupMoves(cornerTarget, orientation);

        if (setupMoves == null)
            return result;

        foreach (FaceMove move in setupMoves)
        {
            result.Add(move);
        }

        foreach (FaceMove move in GetCornerSwapAlgorithm())
        {
            result.Add(move);
        }

        setupMoves.Reverse();

        foreach (FaceMove move in setupMoves)
        {
            result.Add(ReverseMove(move));
        }

        return result;
    }

    char[][] cornerLetters = new char[][]
    {
    new char[] { 'C', 'I', 'F' }, //0 URF  (U, R, F)
    new char[] { 'D', 'E', 'R' }, //1 UFL  (U, F, L)
    new char[] { 'A', 'Q', 'N' }, //2 ULB  (U, L, B)
    new char[] { 'B', 'M', 'J' }, //3 UBR  (U, B, R)
    new char[] { 'V', 'G', 'L' }, //4 DFR  (D, F, R)
    new char[] { 'U', 'S', 'H' }, //5 DLF  (D, L, F)
    new char[] { 'X', 'O', 'T' }, //6 DBL  (D, B, L)
    new char[] { 'W', 'K', 'P' }  //7 DRB  (D, R, B)
    };

    char GetCornerLetter(int cornerIndex, int orientation)
    {
        return cornerLetters[cornerIndex][orientation];
    }

    List<FaceMove> GetCornerSetupMoves(int corner, int orientation)
    {
        char target = GetCornerLetter(corner, orientation);

        switch (target)
        {
            case 'A':
            case 'N':
            case 'Q':
                return null; //Bank place, not a valid target

            case 'B':
                return new List<FaceMove> { FaceMove.R, FaceMove.Di };

            case 'C':
                return new List<FaceMove> { FaceMove.F };

            case 'D':
                return new List<FaceMove> { FaceMove.F, FaceMove.Ri };

            case 'E':
                return new List<FaceMove> { FaceMove.Fi, FaceMove.D };

            case 'F':
                return new List<FaceMove> { FaceMove.F2, FaceMove.D };

            case 'G':
                return new List<FaceMove> { FaceMove.D, FaceMove.R };

            case 'H':
                return new List<FaceMove> { FaceMove.D };

            case 'I':
                return new List<FaceMove> { FaceMove.Ri };

            case 'J':
                return new List<FaceMove> { FaceMove.R2 };

            case 'K':
                return new List<FaceMove> { FaceMove.R };

            case 'L':
                return new List<FaceMove>();

            case 'M':
                return new List<FaceMove> { FaceMove.Ri, FaceMove.F };

            case 'O':
                return new List<FaceMove> { FaceMove.Di, FaceMove.R };

            case 'P':
                return new List<FaceMove> { FaceMove.Di };

            case 'R':
                return new List<FaceMove> { FaceMove.F2 };

            case 'S':
                return new List<FaceMove> { FaceMove.D2, FaceMove.R };

            case 'T':
                return new List<FaceMove> { FaceMove.D2 };

            case 'U':
                return new List<FaceMove> { FaceMove.Fi };

            case 'V':
                return new List<FaceMove> { FaceMove.Di, FaceMove.Fi };

            case 'W':
                return new List<FaceMove> { FaceMove.D2, FaceMove.Fi };

            case 'X':
                return new List<FaceMove> { FaceMove.D, FaceMove.Fi };

            default:
                return null;
        }
    }

    private List<FaceMove> GetCornerSwapAlgorithm()
    {
        return new List<FaceMove>
    {
        FaceMove.R, FaceMove.Ui, FaceMove.Ri, FaceMove.Ui,
        FaceMove.R, FaceMove.U, FaceMove.Ri, FaceMove.Fi,
        FaceMove.R, FaceMove.U, FaceMove.Ri, FaceMove.Ui,
        FaceMove.Ri, FaceMove.F, FaceMove.R
    };
    }

    private (List<FaceMove>, EdgeSwapAlgorithm) GetEdgeSetupData(int edge, bool flipped)
    {
        switch (edge)
        {
            case 0: //UR = buffer (B / I)
                return (new List<FaceMove>(), EdgeSwapAlgorithm.None);

            case 1: //UF = C / E
                if (!flipped) //C
                    return (new List<FaceMove>(), EdgeSwapAlgorithm.JPerm);
                else //E
                    return (new List<FaceMove> { FaceMove.Lw, FaceMove.Di, FaceMove.L2 }, EdgeSwapAlgorithm.TPerm);

            case 2: //UL = D / Q
                if (!flipped) //D
                    return (new List<FaceMove>(), EdgeSwapAlgorithm.TPerm);
                else //Q
                    return (new List<FaceMove> { FaceMove.L2, FaceMove.Dw, FaceMove.Lwi }, EdgeSwapAlgorithm.JPerm);

            case 3: //UB = A / M
                if (!flipped) //A
                    return (new List<FaceMove> { FaceMove.Lw2, FaceMove.Di, FaceMove.L2 }, EdgeSwapAlgorithm.TPerm);
                else //M
                    return (new List<FaceMove> { FaceMove.Lw }, EdgeSwapAlgorithm.JPerm);

            case 4: //DR = V / K
                if (!flipped) //V
                    return (new List<FaceMove> { FaceMove.D2, FaceMove.L2 }, EdgeSwapAlgorithm.TPerm);
                else //K
                    return (new List<FaceMove> { FaceMove.Di, FaceMove.Lwi }, EdgeSwapAlgorithm.JPerm);

            case 5: //DF = U / G
                if (!flipped) //U
                    return (new List<FaceMove> { FaceMove.Di, FaceMove.L2 }, EdgeSwapAlgorithm.TPerm);
                else //G
                    return (new List<FaceMove> { FaceMove.Lwi }, EdgeSwapAlgorithm.JPerm);

            case 6: //DL = X / S
                if (!flipped) //X
                    return (new List<FaceMove> { FaceMove.L2 }, EdgeSwapAlgorithm.TPerm);
                else //S
                    return (new List<FaceMove> { FaceMove.D, FaceMove.Lwi }, EdgeSwapAlgorithm.JPerm);

            case 7: //DB = W / O
                if (!flipped) //W
                    return (new List<FaceMove> { FaceMove.D, FaceMove.L2 }, EdgeSwapAlgorithm.TPerm);
                else //O
                    return (new List<FaceMove> { FaceMove.D2, FaceMove.Lwi }, EdgeSwapAlgorithm.JPerm);

            case 8: //FR = F / L
                if (!flipped) //F
                    return (new List<FaceMove> { FaceMove.Dw2, FaceMove.L }, EdgeSwapAlgorithm.TPerm);
                else //L
                    return (new List<FaceMove> { FaceMove.Dwi, FaceMove.Li }, EdgeSwapAlgorithm.TPerm);

            case 9: //FL = H / R
                if (!flipped) //H
                    return (new List<FaceMove> { FaceMove.Li }, EdgeSwapAlgorithm.TPerm);
                else //R
                    return (new List<FaceMove> { FaceMove.Dwi, FaceMove.L }, EdgeSwapAlgorithm.TPerm);

            case 10: //BL = N / T
                if (!flipped) //N
                    return (new List<FaceMove> { FaceMove.L }, EdgeSwapAlgorithm.TPerm);
                else //T
                    return (new List<FaceMove> { FaceMove.Dw, FaceMove.Li }, EdgeSwapAlgorithm.TPerm);

            case 11: //BR = P / J
                if (!flipped) //P
                    return (new List<FaceMove> { FaceMove.Dw2, FaceMove.Li }, EdgeSwapAlgorithm.TPerm);
                else //J
                    return (new List<FaceMove> { FaceMove.Dw, FaceMove.L }, EdgeSwapAlgorithm.TPerm);

            default:
                return (new List<FaceMove>(), EdgeSwapAlgorithm.None);
        }
    }

    private List<FaceMove> GetEdgeTPermAlgorithm()
    {
        return new List<FaceMove>
    {
        FaceMove.R, FaceMove.U, FaceMove.Ri, FaceMove.Ui,
        FaceMove.Ri, FaceMove.F, FaceMove.R2, FaceMove.Ui,
        FaceMove.Ri, FaceMove.Ui, FaceMove.R, FaceMove.U,
        FaceMove.Ri, FaceMove.Fi
    };
    }

    private List<FaceMove> GetEdgeJPermAlgorithm()
    {
        return new List<FaceMove>
    {
        FaceMove.R, FaceMove.U, FaceMove.Ri, FaceMove.Fi,
        FaceMove.R, FaceMove.U, FaceMove.Ri, FaceMove.Ui,
        FaceMove.Ri, FaceMove.F, FaceMove.R2, FaceMove.Ui,
        FaceMove.Ri, FaceMove.Ui
    };
    }

    private FaceMove ReverseMove(FaceMove move)
    {
        switch(move)
        {
            case FaceMove.R:
                return FaceMove.Ri;
            case FaceMove.Ri:
                return FaceMove.R;
            case FaceMove.R2:
                return FaceMove.R2;
            case FaceMove.L:
                return FaceMove.Li;
            case FaceMove.Li:
                return FaceMove.L;
            case FaceMove.L2:
                return FaceMove.L2;
            case FaceMove.U:
                return FaceMove.Ui;
            case FaceMove.Ui:
                return FaceMove.U;
            case FaceMove.U2:
                return FaceMove.U2;
            case FaceMove.D:
                return FaceMove.Di;
            case FaceMove.Di:
                return FaceMove.D;
            case FaceMove.D2:
                return FaceMove.D2;
            case FaceMove.F:
                return FaceMove.Fi;
            case FaceMove.Fi:
                return FaceMove.F;
            case FaceMove.F2:
                return FaceMove.F2;
            case FaceMove.B:
                return FaceMove.Bi;
            case FaceMove.Bi:
                return FaceMove.B;
            case FaceMove.B2:
                return FaceMove.B2;
            case FaceMove.Uw:
                return FaceMove.Uwi;
            case FaceMove.Uwi:
                return FaceMove.Uw;
            case FaceMove.Uw2:
                return FaceMove.Uw2;
            case FaceMove.Dw:
                return FaceMove.Dwi;
            case FaceMove.Dwi:
                return FaceMove.Dw;
            case FaceMove.Dw2:
                return FaceMove.Dw2;
            case FaceMove.Lw:
                return FaceMove.Lwi;
            case FaceMove.Lwi:
                return FaceMove.Lw;
            case FaceMove.Lw2:
                return FaceMove.Lw2;
            case FaceMove.Rw:
                return FaceMove.Rwi;
            case FaceMove.Rwi:
                return FaceMove.Rw;
            case FaceMove.Rw2:
                return FaceMove.Rw2;
            case FaceMove.Fw:
                return FaceMove.Fwi;
            case FaceMove.Fwi:
                return FaceMove.Fw;
            case FaceMove.Fw2:
                return FaceMove.Fw2;
            case FaceMove.Bw:
                return FaceMove.Bwi;
            case FaceMove.Bwi:
                return FaceMove.Bw;
            case FaceMove.Bw2:
                return FaceMove.Bw2;
            default:
                return FaceMove.Error;
        }

        
    }
}
