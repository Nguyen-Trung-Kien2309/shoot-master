using UnityEngine;

public class BlockPieceSpawner : MonoBehaviour
{
    public GameObject blockPrefab;

    public Vector2Int[][] shapes = new Vector2Int[][]
    {
        new Vector2Int[] { new Vector2Int(0,0) }, // 1 ô
        new Vector2Int[] { new Vector2Int(0,0), new Vector2Int(1,0) }, // 2 ngang
        new Vector2Int[] { new Vector2Int(0,0), new Vector2Int(0,1) }, // 2 dọc
        new Vector2Int[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1) }, // L
        new Vector2Int[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) } // Square
    };
    void Start()
    {
        SpawnNewPiece(new Vector3(-6, -6, 0));
        SpawnNewPiece(new Vector3(0, -6, 0));
        SpawnNewPiece(new Vector3(6, -6, 0));
    }

    public void SpawnNewPiece(Vector3 position)
    {
        GameObject pieceObj = Instantiate(blockPrefab, position, Quaternion.identity, transform);
        BlockPiece piece = pieceObj.GetComponent<BlockPiece>();
        int rand = Random.Range(0, shapes.Length);
        piece.Init(shapes[rand]);
    }
}
