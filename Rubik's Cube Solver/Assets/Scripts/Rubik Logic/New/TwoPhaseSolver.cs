using System;
using System.Collections.Generic;

public class TwoPhaseSolver
{
    private const int phaseOneMaxDepth = 12;
    private const int phaseTwoMaxDepth = 18;

    private readonly CubeMoveTables moveTables;
    private readonly CubePruningTables pruningTables;

    public TwoPhaseSolver(CubeMoveTables moveTables, CubePruningTables pruningTables)
    {
        this.moveTables = moveTables;
        this.pruningTables = pruningTables;
    }

    private List<FaceMove> SolvePhaseOne(CubeState state)
    {
        int corner = CubeCoordinates.EncodeCornerOrientation(state);
        int edge = CubeCoordinates.EncodeEdgeOrientation(state);
        int slice = CubeCoordinates.EncodeSlicePosition(state);

        List<FaceMove> solution = new List<FaceMove>();

        int minimumDepth = pruningTables.GetPhaseOneHeuristic(corner, edge, slice);

        for (int depth = minimumDepth; depth <= phaseOneMaxDepth; depth++)
        {
            if (SearchPhaseOne(corner, edge, slice, depth, -1, solution))
                return solution;
        }

        throw new Exception("Phase 1 solution not found");
    }

    private bool SearchPhaseOne(
    int corner,
    int edge,
    int slice,
    int remainingDepth,
    int previousFace,
    List<FaceMove> solution)
    {
        //Check if the phase one goal has been reached
        if (corner == 0 && edge == 0 && slice == 0)
            return true;

        //Check whether this branch can be completed
        int heuristic = pruningTables.GetPhaseOneHeuristic(corner, edge, slice);

        if (heuristic > remainingDepth)
            return false;

        if (remainingDepth == 0)
            return false;

        for (int move = 0; move < CubeMoveTables.phaseOneMoveCount; move++)
        {
            int face = move / 3;

            //Avoid consecutive moves on the same face
            if (face == previousFace)
                continue;

            //Get the resulting coordinates
            int nextCorner = moveTables.cornerOrientationMoves[corner, move];
            int nextEdge = moveTables.edgeOrientationMoves[edge, move];
            int nextSlice = moveTables.slicePositionMoves[slice, move];

            solution.Add((FaceMove)move);

            if (SearchPhaseOne(nextCorner, nextEdge, nextSlice,
                               remainingDepth - 1, face, solution))
            {
                return true;
            }

            //Backtrack
            solution.RemoveAt(solution.Count - 1);
        }

        return false;
    }

    private List<FaceMove> SolvePhaseTwo(CubeState state)
    {
        int corner = CubeCoordinates.EncodeCornerPermutation(state);
        int edge = CubeCoordinates.EncodeEdgePermutation(state);
        int slice = CubeCoordinates.EncodeSlicePermutation(state);

        List<FaceMove> solution = new List<FaceMove>();

        int minimumDepth = pruningTables.GetPhaseTwoHeuristic(corner, edge, slice);

        for (int depth = minimumDepth; depth <= phaseTwoMaxDepth; depth++)
        {
            if (SearchPhaseTwo(corner, edge, slice, depth, -1, solution))
                return solution;
        }

        throw new Exception("Phase 2 solution not found");
    }

    private bool SearchPhaseTwo(
    int corner,
    int edge,
    int slice,
    int remainingDepth,
    int previousFace,
    List<FaceMove> solution)
    {
        //Check if the cube has been solved
        if (corner == 0 && edge == 0 && slice == 0)
            return true;

        int heuristic = pruningTables.GetPhaseTwoHeuristic(corner, edge, slice);

        if (heuristic > remainingDepth)
            return false;

        if (remainingDepth == 0)
            return false;

        for (int move = 0; move < CubeMoveTables.phaseTwoMoveCount; move++)
        {
            FaceMove faceMove = CubeMoveTables.phaseTwoMoves[move];
            int face = (int)faceMove / 3;

            //Avoid consecutive moves on the same face
            if (face == previousFace)
                continue;

            int nextCorner = moveTables.cornerPermutationMoves[corner, move];
            int nextEdge = moveTables.edgePermutationMoves[edge, move];
            int nextSlice = moveTables.slicePermutationMoves[slice, move];

            solution.Add(faceMove);

            if (SearchPhaseTwo(nextCorner, nextEdge, nextSlice,
                               remainingDepth - 1, face, solution))
            {
                return true;
            }

            //Backtrack
            solution.RemoveAt(solution.Count - 1);
        }

        return false;
    }

    public List<FaceMove> SolveCube(CubeState state)
    {
        CubeState working = state.Clone();

        //Phase one
        List<FaceMove> solution = SolvePhaseOne(working);

        foreach (FaceMove move in solution)
        {
            working.ApplyMove(move);
        }

        //Phase two
        List<FaceMove> phaseTwoSolution = SolvePhaseTwo(working);

        foreach (FaceMove move in phaseTwoSolution)
        {
            working.ApplyMove(move);
        }

        if (!working.IsSolved())
            throw new Exception("Cube was not solved");

        solution.AddRange(phaseTwoSolution);

        return solution;
    }


}