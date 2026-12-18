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

    public CubeState Clone()
    {
        CubeState clone = CreateSolved();

        for (int i = 0; i < 8; i++)
        {
            clone.corners[i].pieceId = corners[i].pieceId;
            clone.corners[i].orientation = corners[i].orientation;
        }

        for (int i = 0; i < 12; i++)
        {
            clone.edges[i].pieceId = edges[i].pieceId;
            clone.edges[i].orientation = edges[i].orientation;
        }

        for (int i = 0; i < 6; i++)
        {
            clone.centers[i].pieceId = centers[i].pieceId;
        }

        return clone;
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
    B, Bi, B2
}
