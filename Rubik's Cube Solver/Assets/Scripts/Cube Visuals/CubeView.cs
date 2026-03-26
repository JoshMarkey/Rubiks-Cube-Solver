using UnityEngine;

public class CubeView : MonoBehaviour
{

    [SerializeField] private MiniCubeView[] cornerViews;
    [SerializeField] private MiniCubeView[] edgeViews;
    [SerializeField] private MiniCubeView[] centerViews;
    [SerializeField] private Material Red;
    [SerializeField] private Material Blue;
    [SerializeField] private Material Green;
    [SerializeField] private Material Yellow;
    [SerializeField] private Material Orange;
    [SerializeField] private Material White;


    public void SyncFromState(CubeState cubeState)
    {
        for (int i = 0; i < 8; i++)
        {
            MiniCubeView corner = cornerViews[i];
            CornerPiece piece = cubeState.corners[i];

            Material[] orientedColours = GetOrientedCornerColours(piece.pieceId, piece.orientation);

            corner.SetSticker1(orientedColours[0]);
            corner.SetSticker2(orientedColours[1]);
            corner.SetSticker3(orientedColours[2]);
        }

        for (int i = 0; i < 12; i++)
        {
            MiniCubeView edge = edgeViews[i];
            EdgePiece piece = cubeState.edges[i];

            Material[] Colours = GetEdgeColours(piece.pieceId);

            if (piece.orientation == 0)
            {
                edge.SetSticker1(Colours[0]);
                edge.SetSticker2(Colours[1]);
            }
            else
            {
                edge.SetSticker1(Colours[1]);
                edge.SetSticker2(Colours[0]);
            }
        }

        for (int i = 0; i < 6; i++)
        {
            MiniCubeView center = centerViews[i];
            center.SetSticker1(GetCenterColour(cubeState.centers[i].pieceId));
        }
    }

    private Material[] GetOrientedCornerColours(int pieceId, int orientation)
    {
        Material[] c = GetCornerColours(pieceId);

        switch (orientation)
        {
            case 0:
                return new Material[] { c[0], c[1], c[2] };
            case 1:
                return new Material[] { c[2], c[0], c[1] };
            case 2:
                return new Material[] { c[1], c[2], c[0] };
            default:
                break;
        }
        return c;
    }

    private Material[] GetCornerColours(int id)
    {
        switch (id)
        {
            case 0:
                return new Material[3] { Yellow, Green, Red };
            case 1:
                return new Material[3] { Yellow, Red, Blue };
            case 2:
                return new Material[3] { Yellow, Blue, Orange };
            case 3:
                return new Material[3] { Yellow, Orange, Green };
            case 4:
                return new Material[3] { White, Red, Green };
            case 5:
                return new Material[3] { White, Blue, Red };
            case 6:
                return new Material[3] { White, Orange, Blue };
            case 7:
                return new Material[3] { White, Green, Orange };
            default:
                break;
        }
        return null;
    }

    private Material[] GetEdgeColours(int id)
    {
        switch (id)
        {
            case 0:
                return new Material[2] { Yellow, Green };
            case 1:
                return new Material[2] { Yellow, Red };
            case 2:
                return new Material[2] { Yellow, Blue };
            case 3:
                return new Material[2] { Yellow, Orange };
            case 4:
                return new Material[2] { White, Green };
            case 5:
                return new Material[2] { White, Red };
            case 6:
                return new Material[2] { White, Blue };
            case 7:
                return new Material[2] { White, Orange };
            case 8:
                return new Material[2] { Red, Green };
            case 9:
                return new Material[2] { Red, Blue };
            case 10:
                return new Material[2] { Orange, Blue };
            case 11:
                return new Material[2] { Orange, Green };
            default:
                break;
        }
        return null;
    }

    private Material GetCenterColour(int id)
    {
        switch (id)
        {
            case 0:
                return Yellow;
            case 1:
                return White;
            case 2:
                return Blue;
            case 3:
                return Green;
            case 4:
                return Red;
            case 5:
                return Orange;
            default:
                break;
        }
        return null;
    }
}
