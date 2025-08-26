using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public GameObject tilePrefab;

    public Tile[,] tiles;

    void Start()
    {
        tiles = new Tile[width, height];
        GenerateBoard();
    }

    void GenerateBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 pos = new Vector2(x, y);
                GameObject tileObj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                tiles[x, y] = tileObj.GetComponent<Tile>();
            }
        }
    }

    public bool IsPlaceable(Vector2Int[] shape, Vector2Int position)
    {
        foreach (Vector2Int offset in shape)
        {
            int x = position.x + offset.x;
            int y = position.y + offset.y;

            if (x < 0 || x >= width || y < 0 || y >= height) return false;
            if (tiles[x, y].isFilled) return false;
        }
        return true;
    }

    public void PlaceBlock(Vector2Int[] shape, Vector2Int position)
    {
        foreach (Vector2Int offset in shape)
        {
            int x = position.x + offset.x;
            int y = position.y + offset.y;

            tiles[x, y].Fill();
        }
        CheckForLines();
    }

    void CheckForLines()
    {
        for (int y = 0; y < height; y++)
        {
            bool fullRow = true;
            for (int x = 0; x < width; x++)
            {
                if (!tiles[x, y].isFilled)
                {
                    fullRow = false; break;
                }
            }
            if (fullRow) ClearRow(y);
        }

        for (int x = 0; x < width; x++)
        {
            bool fullCol = true;
            for (int y = 0; y < height; y++)
            {
                if (!tiles[x, y].isFilled)
                {
                    fullCol = false; break;
                }
            }
            if (fullCol) ClearColumn(x);
        }
    }

    void ClearRow(int y)
    {
        for (int x = 0; x < width; x++)
            tiles[x, y].Clear();
    }

    void ClearColumn(int x)
    {
        for (int y = 0; y < height; y++)
            tiles[x, y].Clear();
    }
}
