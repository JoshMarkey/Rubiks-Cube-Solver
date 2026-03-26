using System;

public class CubeMoveApplier
{
    public static void Apply(CubeState state, FaceMove move)
    {
        switch (move)
        {
            case FaceMove.U:
                ApplyQuarterTurn(state, uCornerPermutation, uCornerOrientationDelta, uEdgePermutation, uEdgeOrientationDelta, uCenterPermutation);
                break;
            case FaceMove.Ui:
                ApplyMoveTimes(state, FaceMove.U, 3);
                break;
            case FaceMove.U2:
                ApplyMoveTimes(state, FaceMove.U, 2);
                break;

            case FaceMove.D:
                ApplyQuarterTurn(state, dCornerPermutation, dCornerOrientationDelta, dEdgePermutation, dEdgeOrientationDelta, dCenterPermutation);
                break;
            case FaceMove.Di:
                ApplyMoveTimes(state, FaceMove.D, 3);
                break;
            case FaceMove.D2:
                ApplyMoveTimes(state, FaceMove.D, 2);
                break;

            case FaceMove.L:
                ApplyQuarterTurn(state, lCornerPermutation, lCornerOrientationDelta, lEdgePermutation, lEdgeOrientationDelta, lCenterPermutation);
                break;
            case FaceMove.Li:
                ApplyMoveTimes(state, FaceMove.L, 3);
                break;
            case FaceMove.L2:
                ApplyMoveTimes(state, FaceMove.L, 2);
                break;

            case FaceMove.R:
                ApplyQuarterTurn(state, rCornerPermutation, rCornerOrientationDelta, rEdgePermutation, rEdgeOrientationDelta, rCenterPermutation);
                break;
            case FaceMove.Ri:
                ApplyMoveTimes(state, FaceMove.R, 3);
                break;
            case FaceMove.R2:
                ApplyMoveTimes(state, FaceMove.R, 2);
                break;

            case FaceMove.F:
                ApplyQuarterTurn(state, fCornerPermutation, fCornerOrientationDelta, fEdgePermutation, fEdgeOrientationDelta, fCenterPermutation);
                break;
            case FaceMove.Fi:
                ApplyMoveTimes(state, FaceMove.F, 3);
                break;
            case FaceMove.F2:
                ApplyMoveTimes(state, FaceMove.F, 2);
                break;

            case FaceMove.B:
                ApplyQuarterTurn(state, bCornerPermutation, bCornerOrientationDelta, bEdgePermutation, bEdgeOrientationDelta, bCenterPermutation);
                break;
            case FaceMove.Bi:
                ApplyMoveTimes(state, FaceMove.B, 3);
                break;
            case FaceMove.B2:
                ApplyMoveTimes(state, FaceMove.B, 2);
                break;
            case FaceMove.Uw:
                ApplyQuarterTurn(state, uwCornerPermutation, uwCornerOrientationDelta, uwEdgePermutation, uwEdgeOrientationDelta, uwCenterPermutation);
                break;
            case FaceMove.Uwi:
                ApplyMoveTimes(state, FaceMove.Uw, 3);
                break;
            case FaceMove.Uw2:
                ApplyMoveTimes(state, FaceMove.Uw, 2);
                break;

            case FaceMove.Dw:
                ApplyQuarterTurn(state, dwCornerPermutation, dwCornerOrientationDelta, dwEdgePermutation, dwEdgeOrientationDelta, dwCenterPermutation);
                break;
            case FaceMove.Dwi:
                ApplyMoveTimes(state, FaceMove.Dw, 3);
                break;
            case FaceMove.Dw2:
                ApplyMoveTimes(state, FaceMove.Dw, 2);
                break;

            case FaceMove.Lw:
                ApplyQuarterTurn(state, lwCornerPermutation, lwCornerOrientationDelta, lwEdgePermutation, lwEdgeOrientationDelta, lwCenterPermutation);
                break;
            case FaceMove.Lwi:
                ApplyMoveTimes(state, FaceMove.Lw, 3);
                break;
            case FaceMove.Lw2:
                ApplyMoveTimes(state, FaceMove.Lw, 2);
                break;

            case FaceMove.Rw:
                ApplyQuarterTurn(state, rwCornerPermutation, rwCornerOrientationDelta, rwEdgePermutation, rwEdgeOrientationDelta, rwCenterPermutation);
                break;
            case FaceMove.Rwi:
                ApplyMoveTimes(state, FaceMove.Rw, 3);
                break;
            case FaceMove.Rw2:
                ApplyMoveTimes(state, FaceMove.Rw, 2);
                break;

            case FaceMove.Fw:
                ApplyQuarterTurn(state, fwCornerPermutation, fwCornerOrientationDelta, fwEdgePermutation, fwEdgeOrientationDelta, fwCenterPermutation);
                break;
            case FaceMove.Fwi:
                ApplyMoveTimes(state, FaceMove.Fw, 3);
                break;
            case FaceMove.Fw2:
                ApplyMoveTimes(state, FaceMove.Fw, 2);
                break;

            case FaceMove.Bw:
                ApplyQuarterTurn(state, bwCornerPermutation, bwCornerOrientationDelta, bwEdgePermutation, bwEdgeOrientationDelta, bwCenterPermutation);
                break;
            case FaceMove.Bwi:
                ApplyMoveTimes(state, FaceMove.Bw, 3);
                break;
            case FaceMove.Bw2:
                ApplyMoveTimes(state, FaceMove.Bw, 2);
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
        int[] edgeOrientationDelta,
        int[] centerPermutation)
    {
        CornerPiece[] oldCorners = new CornerPiece[8];
        EdgePiece[] oldEdges = new EdgePiece[12];
        CenterPiece[] oldCenters = new CenterPiece[6];

        Array.Copy(state.corners, oldCorners, 8);
        Array.Copy(state.edges, oldEdges, 12);
        Array.Copy(state.centers, oldCenters, 6);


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

        for (int i = 0; i < 6; i++)
        {
            CenterPiece sourceCenter = oldCenters[centerPermutation[i]];

            state.centers[i] = new CenterPiece
            {
                pieceId = sourceCenter.pieceId
            };
        }
    }


    //U
    private static readonly int[] uCornerPermutation = { 3, 0, 1, 2, 4, 5, 6, 7 };
    private static readonly int[] uCornerOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] uEdgePermutation = { 3, 0, 1, 2, 4, 5, 6, 7, 8, 9, 10, 11 };
    private static readonly int[] uEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] uCenterPermutation = { 0, 1, 2, 3, 4, 5 };

    //D
    private static readonly int[] dCornerPermutation = { 0, 1, 2, 3, 5, 6, 7, 4 };
    private static readonly int[] dCornerOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] dEdgePermutation = { 0, 1, 2, 3, 5, 6, 7, 4, 8, 9, 10, 11 };
    private static readonly int[] dEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] dCenterPermutation = { 0, 1, 2, 3, 4, 5 };

    //R
    private static readonly int[] rCornerPermutation = { 4, 1, 2, 0, 7, 5, 6, 3 };
    private static readonly int[] rCornerOrientationDelta = { 2, 0, 0, 1, 1, 0, 0, 2 };
    private static readonly int[] rEdgePermutation = { 8, 1, 2, 3, 11, 5, 6, 7, 4, 9, 10, 0 };
    private static readonly int[] rEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] rCenterPermutation = { 0, 1, 2, 3, 4, 5 };

    //L
    private static readonly int[] lCornerPermutation = { 0, 2, 6, 3, 4, 1, 5, 7 };
    private static readonly int[] lCornerOrientationDelta = { 0, 1, 2, 0, 0, 2, 1, 0 };
    private static readonly int[] lEdgePermutation = { 0, 1, 10, 3, 4, 5, 9, 7, 8, 2, 6, 11 };
    private static readonly int[] lEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] lCenterPermutation = { 0, 1, 2, 3, 4, 5 };

    //F
    private static readonly int[] fCornerPermutation = { 1, 5, 2, 3, 0, 4, 6, 7 };
    private static readonly int[] fCornerOrientationDelta = { 1, 2, 0, 0, 2, 1, 0, 0 };
    private static readonly int[] fEdgePermutation = { 0, 9, 2, 3, 4, 8, 6, 7, 1, 5, 10, 11 };
    private static readonly int[] fEdgeOrientationDelta = { 0, 1, 0, 0, 0, 1, 0, 0, 1, 1, 0, 0 };
    private static readonly int[] fCenterPermutation = { 0, 1, 2, 3, 4, 5 };

    //B
    private static readonly int[] bCornerPermutation = { 0, 1, 3, 7, 4, 5, 2, 6 };
    private static readonly int[] bCornerOrientationDelta = { 0, 0, 1, 2, 0, 0, 2, 1 };
    private static readonly int[] bEdgePermutation = { 0, 1, 2, 11, 4, 5, 6, 10, 8, 9, 3, 7 };
    private static readonly int[] bEdgeOrientationDelta = { 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 1, 1 };
    private static readonly int[] bCenterPermutation = { 0, 1, 2, 3, 4, 5 };

    //Uw
    private static readonly int[] uwCornerPermutation = { 3, 0, 1, 2, 4, 5, 6, 7 };
    private static readonly int[] uwCornerOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] uwEdgePermutation = { 3, 0, 1, 2, 4, 5, 6, 7, 11, 8, 9, 10 };
    private static readonly int[] uwEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
    private static readonly int[] uwCenterPermutation = { 0, 1, 4, 5, 3, 2 };

    //Dw
    private static readonly int[] dwCornerPermutation = { 0, 1, 2, 3, 5, 6, 7, 4 };
    private static readonly int[] dwCornerOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly int[] dwEdgePermutation = { 0, 1, 2, 3, 5, 6, 7, 4, 9, 10, 11, 8 };
    private static readonly int[] dwEdgeOrientationDelta = { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 };
    private static readonly int[] dwCenterPermutation = { 0, 1, 5, 4, 2, 3 };

    //Rw
    private static readonly int[] rwCornerPermutation = { 4, 1, 2, 0, 7, 5, 6, 3 };
    private static readonly int[] rwCornerOrientationDelta = { 2, 0, 0, 1, 1, 0, 0, 2 };
    private static readonly int[] rwEdgePermutation = { 8, 5, 2, 1, 11, 7, 6, 3, 4, 9, 10, 0 };
    private static readonly int[] rwEdgeOrientationDelta = { 0, 1, 0, 1, 0, 1, 0, 1, 0, 0, 0, 0 };
    private static readonly int[] rwCenterPermutation = { 4, 5, 2, 3, 1, 0 };

    //Lw
    private static readonly int[] lwCornerPermutation = { 0, 2, 6, 3, 4, 1, 5, 7 };
    private static readonly int[] lwCornerOrientationDelta = { 0, 1, 2, 0, 0, 2, 1, 0 };
    private static readonly int[] lwEdgePermutation = { 0, 3, 10, 7, 4, 1, 9, 5, 8, 6, 2, 11 };
    private static readonly int[] lwEdgeOrientationDelta = { 0, 1, 0, 1, 0, 1, 0, 1, 0, 0, 0, 0 };
    private static readonly int[] lwCenterPermutation = { 4, 5, 2, 3, 1, 0 };

    //Fw
    private static readonly int[] fwCornerPermutation = { 1, 5, 2, 3, 0, 4, 6, 7 };
    private static readonly int[] fwCornerOrientationDelta = { 1, 2, 0, 0, 2, 1, 0, 0 };
    private static readonly int[] fwEdgePermutation = { 2, 9, 6, 3, 0, 8, 4, 7, 1, 5, 10, 11 };
    private static readonly int[] fwEdgeOrientationDelta = { 1, 1, 1, 0, 1, 1, 1, 0, 1, 1, 0, 0 };
    private static readonly int[] fwCenterPermutation = { 2, 3, 1, 0, 4, 5 };

    //Bw
    private static readonly int[] bwCornerPermutation = { 0, 1, 3, 7, 4, 5, 2, 6 };
    private static readonly int[] bwCornerOrientationDelta = { 0, 0, 1, 2, 0, 0, 2, 1 };
    private static readonly int[] bwEdgePermutation = { 4, 1, 0, 11, 6, 5, 2, 10, 8, 9, 3, 7 };
    private static readonly int[] bwEdgeOrientationDelta = { 1, 0, 1, 1, 1, 0, 1, 1, 0, 0, 1, 1 };
    private static readonly int[] bwCenterPermutation = { 3, 2, 0, 1, 4, 5 };
}
