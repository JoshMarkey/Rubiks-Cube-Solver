
using System.Collections.Generic;
/*
 * Each corner can have 3 possible orientations
 * The last corner is determined by the other 7
 * 
 * 3^7 (2187) total combinations encoded
 * 
 * This idea can be translated to edges, then permutations
 */


public static class CubeCoordinates
{
    //Phase one coordinate counts
    public const int cornerOrientationCount = 2187;
    public const int edgeOrientationCount = 2048;
    public const int slicePositionCount = 495;

    //Phase two coordinate counts
    public const int cornerPermutationCount = 40320;
    public const int edgePermutationCount = 40320;
    public const int slicePermutationCount = 24;

    //Slice position lookup tables
    private static readonly int[] sliceMasks = new int[slicePositionCount];
    private static readonly int[] sliceCoordinates = new int[4096];

    private static readonly int[] factorials =
    {
    1, 1, 2, 6, 24, 120, 720, 5040, 40320
};

    static CubeCoordinates()
    {
        GenerateSliceCoordinates();
    }

    private static void GenerateSliceCoordinates()
    {
        int coordinate = 0;

        //Iterate backwards so the solved configuration has coordinate 0
        for (int mask = sliceCoordinates.Length - 1; mask >= 0; mask--)
        {
            int bitCount = 0;

            for (int i = 0; i < 12; i++)
            {
                if ((mask & (1 << i)) != 0)
                    bitCount++;
            }

            //Only four edges belong to the middle layer
            if (bitCount != 4)
                continue;

            sliceMasks[coordinate] = mask;
            sliceCoordinates[mask] = coordinate;

            coordinate++;
        }
    }


    private static int EncodePermutation(int[] permutation)
    {
        int coordinate = 0;

        for (int i = 0; i < permutation.Length; i++)
        {
            int smallerCount = 0;

            for (int j = i + 1; j < permutation.Length; j++)
            {
                if (permutation[j] < permutation[i])
                    smallerCount++;
            }

            coordinate += smallerCount * factorials[permutation.Length - 1 - i];
        }

        return coordinate;
    }

    private static int[] DecodePermutation(int coordinate, int pieceCount)
    {
        int[] permutation = new int[pieceCount];
        List<int> availablePieces = new List<int>();

        for (int i = 0; i < pieceCount; i++)
        {
            availablePieces.Add(i);
        }

        for (int i = 0; i < pieceCount; i++)
        {
            int factorial = factorials[pieceCount - 1 - i];

            int index = coordinate / factorial;
            coordinate %= factorial;

            permutation[i] = availablePieces[index];
            availablePieces.RemoveAt(index);
        }

        return permutation;
    }

    public static int EncodeCornerPermutation(CubeState state)
    {
        int[] permutation = new int[8];

        for (int i = 0; i < 8; i++)
        {
            permutation[i] = state.corners[i].pieceId;
        }

        return EncodePermutation(permutation);
    }

    public static CubeState DecodeCornerPermutation(int coordinate)
    {
        CubeState state = CubeState.CreateSolved();
        int[] permutation = DecodePermutation(coordinate, 8);

        for (int i = 0; i < 8; i++)
        {
            state.corners[i].pieceId = permutation[i];
        }

        return state;
    }

    public static int EncodeEdgePermutation(CubeState state)
    {
        int[] permutation = new int[8];

        for (int i = 0; i < 8; i++)
        {
            permutation[i] = state.edges[i].pieceId;
        }

        return EncodePermutation(permutation);
    }

    public static CubeState DecodeEdgePermutation(int coordinate)
    {
        CubeState state = CubeState.CreateSolved();
        int[] permutation = DecodePermutation(coordinate, 8);

        for (int i = 0; i < 8; i++)
        {
            state.edges[i].pieceId = permutation[i];
        }

        return state;
    }

    public static int EncodeSlicePermutation(CubeState state)
    {
        int[] permutation = new int[4];

        for (int i = 0; i < 4; i++)
        {
            permutation[i] = state.edges[i + 8].pieceId - 8;
        }

        return EncodePermutation(permutation);
    }

    public static CubeState DecodeSlicePermutation(int coordinate)
    {
        CubeState state = CubeState.CreateSolved();
        int[] permutation = DecodePermutation(coordinate, 4);

        for (int i = 0; i < 4; i++)
        {
            state.edges[i + 8].pieceId = permutation[i] + 8;
        }

        return state;
    }

    public static int EncodeSlicePosition(CubeState state)
    {
        int mask = 0;

        for (int i = 0; i < 12; i++)
        {
            if (state.edges[i].pieceId >= 8)
                mask |= 1 << i;
        }

        return sliceCoordinates[mask];
    }

    public static CubeState DecodeSlicePosition(int coordinate)
    {
        CubeState state = CubeState.CreateSolved();

        int mask = sliceMasks[coordinate];

        int regularEdgeId = 0;
        int sliceEdgeId = 8;

        for (int i = 0; i < 12; i++)
        {
            if ((mask & (1 << i)) != 0)
                state.edges[i].pieceId = sliceEdgeId++;
            else
                state.edges[i].pieceId = regularEdgeId++;
        }

        return state;
    }

    public static int EncodeCornerOrientation(CubeState state)
    {
        int coordinate = 0;

        for (int i = 0; i < 7; i++)
        {
            coordinate *= 3;
            coordinate += state.corners[i].orientation;
        }

        return coordinate;
    }

    public static CubeState DecodeCornerOrientation(int coordinate)
    {
        CubeState state = CubeState.CreateSolved();
        int orientationSum = 0;

        for (int i = 6; i >= 0; i--)
        {
            state.corners[i].orientation = coordinate % 3;
            orientationSum += state.corners[i].orientation;

            coordinate /= 3;
        }

        //Calculate the final corner orientation
        state.corners[7].orientation = (3 - orientationSum % 3) % 3;

        return state;
    }


    public static int EncodeEdgeOrientation(CubeState state)
    {
        int coordinate = 0;

        for (int i = 0; i < 11; i++)
        {
            coordinate *= 2;
            coordinate += state.edges[i].orientation;
        }

        return coordinate;
    }

    public static CubeState DecodeEdgeOrientation(int coordinate)
    {
        CubeState state = CubeState.CreateSolved();
        int orientationSum = 0;

        for (int i = 10; i >= 0; i--)
        {
            state.edges[i].orientation = coordinate % 2;
            orientationSum += state.edges[i].orientation;

            coordinate /= 2;
        }

        //Calculate the final edge orientation
        state.edges[11].orientation = orientationSum % 2;

        return state;
    }
}
