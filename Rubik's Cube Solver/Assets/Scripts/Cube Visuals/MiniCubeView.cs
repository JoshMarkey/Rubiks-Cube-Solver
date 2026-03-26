using UnityEngine;

public class MiniCubeView : MonoBehaviour
{

    [SerializeField] private int pieceId; //Although not used, it is useful when in the editor
    [SerializeField] private PieceType pieceType;
    [SerializeField] private MeshRenderer sticker1;
    [SerializeField] private MeshRenderer sticker2;
    [SerializeField] private MeshRenderer sticker3;


    public void SetSticker1(Material material)
    {
        sticker1.material = material;
    }

    public void SetSticker2(Material material)
    {
        sticker2.material = material;
    }

    public void SetSticker3(Material material)
    {
        sticker3.material = material;
    }
}

public enum PieceType
{
    Corner, Edge, Center
}
