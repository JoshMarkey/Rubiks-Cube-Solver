using System.Collections.Generic;

public class CubeState
{
    public CornerPiece[] corners = new CornerPiece[8];
    public EdgePiece[] edges = new EdgePiece[12];
    public CenterPiece[] centers = new CenterPiece[6];

    public static readonly string[] cornerNames = { "URF", "UFL", "ULB", "UBR", "DFR", "DLF", "DBL", "DRB"};
    public static readonly string[] edgeNames = { "UR", "UF", "UL", "UB", "DR", "DF", "DL", "DB", "FR", "FL", "BL", "BR" };
    public static readonly string[] centerNames = { "U", "D", "L", "R", "F", "B" };

    public void ApplyMove(FaceMove move)
    {
        CubeMoveApplier.Apply(this, move);
    }

    public string ToDebugString()
    {
        string outputString = "==== CUBE ==== \nCorners:\n";
        for (int i = 0; i < 8; i++)
        {
            var piece = corners[i];

            outputString += cornerNames[i] + ": " + cornerNames[piece.pieceId] + " (twist=" + piece.orientation + ")\n";
        }

        outputString += "Edges:\n";

        for (int i = 0; i < 12; i++)
        {
            var piece = edges[i];

            outputString += edgeNames[i] + ": " + edgeNames[piece.pieceId] + " (flip=" + piece.orientation + ")\n";
        }


        return outputString;
    }

    public bool IsSolved()
    {
        for (int i = 0; i < 8; i++)
        {
            if (!IsCornerSolved(i))
                return false;
        }

        for (int i = 0; i < 12; i++)
        {
            if (!IsEdgeSolved(i))
                return false;
        }

        return true;
    }

    public bool IsCornerSolved(int index)
    {
        if (corners[index].orientation != 0)
            return false;
        if (corners[index].pieceId != index)
            return false;
        return true;
    }

    public bool IsEdgeSolved(int index)
    {
        if (edges[index].orientation != 0)
            return false;
        if (edges[index].pieceId != index)
            return false;
        return true;
    }

    public int FindCornerPosition(int pieceId)
    {
        for (int i = 0; i < 8; i++)
        {
            if (corners[i].pieceId == pieceId)
                return i;
        }

        return -1;
    }

    public int FindEdgePosition(int pieceId)
    {
        for (int i = 0; i < 12; i++)
        {
            if (edges[i].pieceId == pieceId)
                return i;
        }

        return -1;
    }


    public int GetCornerBufferTarget(int bufferIndex = 2)
    {
        if (IsCornerSolved(bufferIndex))
            return -1;

        return corners[bufferIndex].pieceId;
    }

    public int GetEdgeBufferTarget(int bufferIndex = 0)
    {
        if (IsEdgeSolved(bufferIndex))
            return -1;

        return edges[bufferIndex].pieceId;
    }

    public List<int> TraceCornerCycle(int buffer = 2)
    {
        List<int> cycle = new List<int>();

        int target = GetCornerBufferTarget(buffer);

        if (target == -1)
            return cycle;

        while (target != buffer)
        {
            cycle.Add(target);
            target = corners[target].pieceId;            
        }

        return cycle;
    }

    public List<int> TraceEdgeCycle(int buffer = 0)
    {
        List<int> cycle = new List<int>();

        int target = GetEdgeBufferTarget(buffer);

        if (target == -1)
            return cycle;

        while (target != buffer)
        {
            cycle.Add(target);
            target = edges[target].pieceId;
        }

        return cycle;
    }

    int FindNextUnvisitedUnsolvedCorner(HashSet<int> visited, int buffer = 2)
    {
        for (int i  = 0; i < 8; i++)
        {
            if (i == buffer)
                continue;
            if (visited.Contains(corners[i].pieceId))
                continue;
            if (IsCornerSolved(i))
                continue;
            return corners[i].pieceId;
        }

        return -1;
    }

    int FindNextUnvisitedUnsolvedEdge(HashSet<int> visited, int buffer = 0)
    {
        for (int i = 0; i < 12; i++)
        {
            if (i == buffer)
                continue;
            if (visited.Contains(edges[i].pieceId))
                continue;
            if (IsEdgeSolved(i))
                continue;
            return edges[i].pieceId;
        }

        return -1;
    }

    public List<int> TraceCornerCycleFromTarget(int startTarget)
    {
        List<int> cycle = new List<int>();

        if (startTarget < 0 || startTarget >= 8)
            return cycle;

        int target = startTarget;

        do
        {
            cycle.Add(target);
            target = corners[target].pieceId;
        }
        while (target != startTarget);

        return cycle;
    }

    public List<List<int>> GetAllCornerCycles(int buffer = 2)
    {
        List<List<int>> allCycles = new List<List<int>>();
        HashSet<int> visited = new HashSet<int>();

        List<int> bufferCycle = TraceCornerCycle(buffer);

        if (bufferCycle.Count > 0)
        {
            allCycles.Add(bufferCycle);

            foreach (int pieceId in bufferCycle)
            {
                visited.Add(pieceId);
            }
        }

        while (true)
        {
            int nextStart = FindNextUnvisitedUnsolvedCorner(visited, buffer);

            if (nextStart == -1)
                break;

            List<int> cycle = TraceCornerCycleFromTarget(nextStart);

            if (cycle.Count == 0)
                break;

            allCycles.Add(cycle);

            foreach (int pieceId in cycle)
            {
                visited.Add(pieceId);
            }
        }

        return allCycles;
    }

    

    public List<List<int>> GetAllEdgeCycles(int buffer = 0)
    {
        List<List<int>> allCycles = new List<List<int>>();
        HashSet<int> visited = new HashSet<int>();

        List<int> bufferCycle = TraceEdgeCycle(buffer);

        if (bufferCycle.Count > 0)
        {
            allCycles.Add(bufferCycle);

            foreach (int pieceId in bufferCycle)
            {
                visited.Add(pieceId);
            }
        }

        while (true)
        {
            int nextStart = FindNextUnvisitedUnsolvedEdge(visited, buffer);

            if (nextStart == -1)
                break;

            List<int> cycle = TraceEdgeCycleFromTarget(nextStart);

            if (cycle.Count == 0)
                break;

            allCycles.Add(cycle);

            foreach (int pieceId in cycle)
            {
                visited.Add(pieceId);
            }
        }

        return allCycles;
    }

    public List<int> TraceEdgeCycleFromTarget(int startTarget)
    {
        List<int> cycle = new List<int>();

        if (startTarget < 0 || startTarget >= 12)
            return cycle;

        int target = startTarget;

        do
        {
            cycle.Add(target);
            target = edges[target].pieceId;
        }
        while (target != startTarget);

        return cycle;
    }

    public static CubeState CreateSolved()
    {

        CubeState state = new CubeState();

        for (int i = 0; i < 8; i++)
        {
            CornerPiece piece = new CornerPiece();
            piece.pieceId = i;
            state.corners[i] = piece;
        }

        for (int i = 0; i < 12; i++)
        {
            EdgePiece piece = new EdgePiece();
            piece.pieceId = i;
            state.edges[i] = piece;
        }

        for (int i = 0; i < 6; i++)
        {
            CenterPiece piece = new CenterPiece();
            piece.pieceId = i;
            state.centers[i] = piece;
        }

        return state;
    }
}

public class CornerPiece
{
    public int pieceId;
    public int orientation;
}

public class EdgePiece
{
    public int pieceId;
    public int orientation;
}

public class CenterPiece
{
    public int pieceId;
}


// Each move can be represented as a letter
/*First letter refers to the face
F -> front
B -> back
U -> up
D -> down
L -> left
R -> right

2 means turn twice, i means anti-clockwise
*/
public enum FaceMove
{
    U, Ui, U2,
    D, Di, D2,
    L, Li, L2,
    R, Ri, R2,
    F, Fi, F2,
    B, Bi, B2,

    Uw, Uwi, Uw2,
    Dw, Dwi, Dw2,
    Lw, Lwi, Lw2,
    Rw, Rwi, Rw2,
    Fw, Fwi, Fw2,
    Bw, Bwi, Bw2,
    Error
}

//This struct holds all the return data for the analysed cube to be solved
public struct AnalysedCube
{
    public List<int> cornerPermutations;
    public List<int> edgePermutations;
    public List<(int, int)> cornerTwists;
    public List<int> edgeFlips;
}