using System;

public class CubeMoveApplier
{
    public static void Apply(CubeState state, FaceMove move)
    {
        switch (move)
        {
            case FaceMove.U:
                ApplyQuarterTurn(state, uCornerPermutation, uCornerOrientationDelta, uEdgePermutation, uEdgeOrientationDelta);
                break;
            case FaceMove.Ui:
                ApplyMoveTimes(state, FaceMove.U, 3);
                break;
            case FaceMove.U2:
                ApplyMoveTimes(state, FaceMove.U, 2);
                break;

            case FaceMove.D:
                ApplyQuarterTurn(state, dCornerPermutation, dCornerOrientationDelta, dEdgePermutation, dEdgeOrientationDelta);
                break;
            case FaceMove.Di:
                ApplyMoveTimes(state, FaceMove.D, 3);
                break;
            case FaceMove.D2:
                ApplyMoveTimes(state, FaceMove.D, 2);
                break;

            case FaceMove.L:
                ApplyQuarterTurn(state, lCornerPermutation, lCornerOrientationDelta, lEdgePermutation, lEdgeOrientationDelta);
                break;
            case FaceMove.Li:
                ApplyMoveTimes(state, FaceMove.L, 3);
                break;
            case FaceMove.L2:
                ApplyMoveTimes(state, FaceMove.L, 2);
                break;

            case FaceMove.R:
                ApplyQuarterTurn(state, rCornerPermutation, rCornerOrientationDelta, rEdgePermutation, rEdgeOrientationDelta);
                break;
            case FaceMove.Ri:
                ApplyMoveTimes(state, FaceMove.R, 3);
                break;
            case FaceMove.R2:
                ApplyMoveTimes(state, FaceMove.R, 2);
                break;

            case FaceMove.F:
                ApplyQuarterTurn(state, fCornerPermutation, fCornerOrientationDelta, fEdgePermutation, fEdgeOrientationDelta);
                break;
            case FaceMove.Fi:
                ApplyMoveTimes(state, FaceMove.F, 3);
                break;
            case FaceMove.F2:
                ApplyMoveTimes(state, FaceMove.F, 2);
                break;

            case FaceMove.B:
                ApplyQuarterTurn(state, bCornerPermutation, bCornerOrientationDelta, bEdgePermutation, bEdgeOrientationDelta);
                break;
            case FaceMove.Bi:
                ApplyMoveTimes(state, FaceMove.B, 3);
                break;
            case FaceMove.B2:
                ApplyMoveTimes(state, FaceMove.B, 2);
                break;
            
        }
    }

    private static void ApplyMoveTimes(CubeState state, FaceMove baseMove, int times)
    {
        for (int i = 0; i < times; i++)
        {
            Apply(state, baseMove);
        }
    }

    private static void ApplyQuarterTurn(
    CubeState state,
    int[] cornerPermutation,
    int[] cornerOrientationDelta,
    int[] edgePermutation,
    int[] edgeOrientationDelta)
    {
        CornerPiece[] oldCorners = new CornerPiece[8];
        EdgePiece[] oldEdges = new EdgePiece[12];

        Array.Copy(state.corners, oldCorners, 8);
        Array.Copy(state.edges, oldEdges, 12);

        for (int i = 0; i < 8; i++)
        {
            CornerPiece sourceCorner = oldCorners[cornerPermutation[i]];

            state.corners[i] = new CornerPiece
            {
                pieceId = sourceCorner.pieceId,
                orientation = (sourceCorner.orientation + cornerOrientationDelta[i]) % 3
            };
        }

        for (int i = 0; i < 12; i++)
        {
            EdgePiece sourceEdge = oldEdges[edgePermutation[i]];

            state.edges[i] = new EdgePiece
            {
                pieceId = sourceEdge.pieceId,
                orientation = (sourceEdge.orientation + edgeOrientationDelta[i]) % 2
            };
        }
    }


    //U
    private static readonly int[] uCornerPermutation = { 3, 0, 1, 2, 4, 5, 6, 7 };
    private static readonly int[] uCornerOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] uEdgePermutation = { 3, 0, 1, 2, 4, 5, 6, 7, 8, 9, 10, 11 };
    private static readonly int[] uEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    //D
    private static readonly int[] dCornerPermutation = { 0, 1, 2, 3, 5, 6, 7, 4 };
    private static readonly int[] dCornerOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] dEdgePermutation = { 0, 1, 2, 3, 5, 6, 7, 4, 8, 9, 10, 11 };
    private static readonly int[] dEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    //R
    private static readonly int[] rCornerPermutation = { 4, 1, 2, 0, 7, 5, 6, 3 };
    private static readonly int[] rCornerOrientationDelta = { 2, 0, 0, 1, 1, 0, 0, 2 };
    private static readonly int[] rEdgePermutation = { 8, 1, 2, 3, 11, 5, 6, 7, 4, 9, 10, 0 };
    private static readonly int[] rEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    //L
    private static readonly int[] lCornerPermutation = { 0, 2, 6, 3, 4, 1, 5, 7 };
    private static readonly int[] lCornerOrientationDelta = { 0, 1, 2, 0, 0, 2, 1, 0 };
    private static readonly int[] lEdgePermutation = { 0, 1, 10, 3, 4, 5, 9, 7, 8, 2, 6, 11 };
    private static readonly int[] lEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    //F
    private static readonly int[] fCornerPermutation = { 1, 5, 2, 3, 0, 4, 6, 7 };
    private static readonly int[] fCornerOrientationDelta = { 1, 2, 0, 0, 2, 1, 0, 0 };
    private static readonly int[] fEdgePermutation = { 0, 9, 2, 3, 4, 8, 6, 7, 1, 5, 10, 11 };
    private static readonly int[] fEdgeOrientationDelta = { 0, 1, 0, 0, 0, 1, 0, 0, 1, 1, 0, 0 };

    //B
    private static readonly int[] bCornerPermutation = { 0, 1, 3, 7, 4, 5, 2, 6 };
    private static readonly int[] bCornerOrientationDelta = { 0, 0, 1, 2, 0, 0, 2, 1 };
    private static readonly int[] bEdgePermutation = { 0, 1, 2, 11, 4, 5, 6, 10, 8, 9, 3, 7 };
    private static readonly int[] bEdgeOrientationDelta = { 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 1, 1 };

}
