using UnityEngine;

public class BlockPiece : MonoBehaviour
{
    public Vector2Int[] shapeOffsets; // Ví dụ: {(0,0), (1,0), (0,1)}

    public void Init(Vector2Int[] shape)
    {
        shapeOffsets = shape;
        // Tạo sprite con cho mỗi offset.
    }
}
