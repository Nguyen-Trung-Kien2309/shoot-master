using UnityEngine;

public class DragDropHandler : MonoBehaviour
{
    private Vector3 offset;
    private bool dragging;

    public BoardManager board;
    public BlockPiece piece;

    void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPos();
        dragging = true;
    }

    void OnMouseDrag()
    {
        if (dragging)
            transform.position = GetMouseWorldPos() + offset;
    }

    void OnMouseUp()
    {
        dragging = false;

        Vector2Int dropPos = SnapToGrid(transform.position);
        if (board.IsPlaceable(piece.shapeOffsets, dropPos))
        {
            board.PlaceBlock(piece.shapeOffsets, dropPos);
        }
        else
        {


        }
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }

    Vector2Int SnapToGrid(Vector3 pos)
    {
        return new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
    }
}
