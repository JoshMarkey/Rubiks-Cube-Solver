using System;
using System.Collections.Generic;

public class CubePruningTables
{
    private int[,] cornerSlicePruning =
        new int[CubeCoordinates.cornerOrientationCount,
                CubeCoordinates.slicePositionCount];

    private int[,] edgeSlicePruning =
        new int[CubeCoordinates.edgeOrientationCount,
                CubeCoordinates.slicePositionCount];

    private int[,] cornerPermutationPruning =
    new int[CubeCoordinates.cornerPermutationCount,
            CubeCoordinates.slicePermutationCount];

    private int[,] edgePermutationPruning =
        new int[CubeCoordinates.edgePermutationCount,
                CubeCoordinates.slicePermutationCount];

    public CubePruningTables(CubeMoveTables moveTables)
    {
        //Phase one
        GeneratePruningTable(
            cornerSlicePruning,
            moveTables.cornerOrientationMoves,
            moveTables.slicePositionMoves
        );

        GeneratePruningTable(
            edgeSlicePruning,
            moveTables.edgeOrientationMoves,
            moveTables.slicePositionMoves
        );

        //Phase two
        GeneratePruningTable(
            cornerPermutationPruning,
            moveTables.cornerPermutationMoves,
            moveTables.slicePermutationMoves
        );

        GeneratePruningTable(
            edgePermutationPruning,
            moveTables.edgePermutationMoves,
            moveTables.slicePermutationMoves
        );
    }

    public int GetPhaseTwoHeuristic(int corner, int edge, int slice)
    {
        int cornerDistance = cornerPermutationPruning[corner, slice];
        int edgeDistance = edgePermutationPruning[edge, slice];

        return Math.Max(cornerDistance, edgeDistance);
    }

    private void GeneratePruningTable(
    int[,] pruningTable,
    int[,] coordinateMoves,
    int[,] sliceMoves)
    {
        //Mark all coordinates as unvisited
        for (int i = 0; i < pruningTable.GetLength(0); i++)
        {
            for (int j = 0; j < pruningTable.GetLength(1); j++)
            {
                pruningTable[i, j] = -1;
            }
        }

        Queue<(int coordinate, int slice)> queue =
            new Queue<(int coordinate, int slice)>();

        //Start from the goal
        pruningTable[0, 0] = 0;
        queue.Enqueue((0, 0));

        int moveCount = coordinateMoves.GetLength(1);

        //Breadth-first search
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            int depth = pruningTable[current.coordinate, current.slice];

            for (int move = 0; move < moveCount; move++)
            {
                int nextCoordinate = coordinateMoves[current.coordinate, move];
                int nextSlice = sliceMoves[current.slice, move];

                if (pruningTable[nextCoordinate, nextSlice] != -1)
                    continue;

                pruningTable[nextCoordinate, nextSlice] = depth + 1;

                queue.Enqueue((nextCoordinate, nextSlice));
            }
        }
    }

    public int GetPhaseOneHeuristic(int corner, int edge, int slice)
    {
        int cornerDistance = cornerSlicePruning[corner, slice];
        int edgeDistance = edgeSlicePruning[edge, slice];

        return Math.Max(cornerDistance, edgeDistance);
    }
}