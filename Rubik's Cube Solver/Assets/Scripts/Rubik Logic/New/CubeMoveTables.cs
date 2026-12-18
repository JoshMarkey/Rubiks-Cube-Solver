public class CubeMoveTables
{
    public const int phaseOneMoveCount = 18;
    public const int phaseTwoMoveCount = 10;

    public static readonly FaceMove[] phaseTwoMoves =
    {
    FaceMove.U, FaceMove.Ui, FaceMove.U2,
    FaceMove.D, FaceMove.Di, FaceMove.D2,
    FaceMove.L2, FaceMove.R2,
    FaceMove.F2, FaceMove.B2
};

    //Phase one move tables
    public readonly int[,] cornerOrientationMoves =
        new int[CubeCoordinates.cornerOrientationCount, phaseOneMoveCount];

    public readonly int[,] edgeOrientationMoves =
        new int[CubeCoordinates.edgeOrientationCount, phaseOneMoveCount];

    public readonly int[,] slicePositionMoves =
        new int[CubeCoordinates.slicePositionCount, phaseOneMoveCount];

    //Phase two move tables
    public readonly int[,] cornerPermutationMoves =
        new int[CubeCoordinates.cornerPermutationCount, phaseTwoMoveCount];

    public readonly int[,] edgePermutationMoves =
        new int[CubeCoordinates.edgePermutationCount, phaseTwoMoveCount];

    public readonly int[,] slicePermutationMoves =
        new int[CubeCoordinates.slicePermutationCount, phaseTwoMoveCount];

    public CubeMoveTables()
    {
        //Phase one
        GenerateCornerOrientationMoves();
        GenerateEdgeOrientationMoves();
        GenerateSlicePositionMoves();

        //Phase two
        GenerateCornerPermutationMoves();
        GenerateEdgePermutationMoves();
        GenerateSlicePermutationMoves();

    }

    private void GenerateCornerOrientationMoves()
    {
        for (int coordinate = 0; coordinate < CubeCoordinates.cornerOrientationCount; coordinate++)
        {
            for (int move = 0; move < phaseOneMoveCount; move++)
            {
                CubeState state = CubeCoordinates.DecodeCornerOrientation(coordinate);

                state.ApplyMove((FaceMove)move);

                cornerOrientationMoves[coordinate, move] =
                    CubeCoordinates.EncodeCornerOrientation(state);
            }
        }
    }

    private void GenerateEdgeOrientationMoves()
    {
        for (int coordinate = 0; coordinate < CubeCoordinates.edgeOrientationCount; coordinate++)
        {
            for (int move = 0; move < phaseOneMoveCount; move++)
            {
                CubeState state = CubeCoordinates.DecodeEdgeOrientation(coordinate);

                state.ApplyMove((FaceMove)move);

                edgeOrientationMoves[coordinate, move] =
                    CubeCoordinates.EncodeEdgeOrientation(state);
            }
        }
    }



    private void GenerateSlicePositionMoves()
    {
        for (int coordinate = 0; coordinate < CubeCoordinates.slicePositionCount; coordinate++)
        {
            for (int move = 0; move < phaseOneMoveCount; move++)
            {
                CubeState state = CubeCoordinates.DecodeSlicePosition(coordinate);

                state.ApplyMove((FaceMove)move);

                slicePositionMoves[coordinate, move] =
                    CubeCoordinates.EncodeSlicePosition(state);
            }
        }
    }

    private void GenerateCornerPermutationMoves()
    {
        for (int coordinate = 0; coordinate < CubeCoordinates.cornerPermutationCount; coordinate++)
        {
            for (int move = 0; move < phaseTwoMoveCount; move++)
            {
                CubeState state = CubeCoordinates.DecodeCornerPermutation(coordinate);

                state.ApplyMove(phaseTwoMoves[move]);

                cornerPermutationMoves[coordinate, move] =
                    CubeCoordinates.EncodeCornerPermutation(state);
            }
        }
    }

    private void GenerateEdgePermutationMoves()
    {
        for (int coordinate = 0; coordinate < CubeCoordinates.edgePermutationCount; coordinate++)
        {
            for (int move = 0; move < phaseTwoMoveCount; move++)
            {
                CubeState state = CubeCoordinates.DecodeEdgePermutation(coordinate);

                state.ApplyMove(phaseTwoMoves[move]);

                edgePermutationMoves[coordinate, move] =
                    CubeCoordinates.EncodeEdgePermutation(state);
            }
        }
    }

    private void GenerateSlicePermutationMoves()
    {
        for (int coordinate = 0; coordinate < CubeCoordinates.slicePermutationCount; coordinate++)
        {
            for (int move = 0; move < phaseTwoMoveCount; move++)
            {
                CubeState state = CubeCoordinates.DecodeSlicePermutation(coordinate);

                state.ApplyMove(phaseTwoMoves[move]);

                slicePermutationMoves[coordinate, move] =
                    CubeCoordinates.EncodeSlicePermutation(state);
            }
        }
    }
}