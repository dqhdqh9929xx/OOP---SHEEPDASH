using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Grid Settings")]
    public int width = 10;
    public int height = 10;
    public float cellSize = 1f;

    private float offsetX;
    private float offsetY;

    void Awake()
    {
        Instance = this;

        // ✅ offset chuẩn (fix lệch 0.5)
        offsetX = (width - 1) / 2f;
        offsetY = (height - 1) / 2f;

        Debug.Log("GridManager INIT");
        Debug.Log("Offset: " + offsetX + ", " + offsetY);
    }

    // ✅ Check trong map (centered grid)
    public bool IsValid(Vector2Int pos)
    {
        int minX = -width / 2;
        int maxX = width / 2;

        int minY = -height / 2;
        int maxY = height / 2;

        bool valid = pos.x >= minX && pos.x < maxX &&
                     pos.y >= minY && pos.y < maxY;

        Debug.Log("Check Valid " + pos + " = " + valid);
        return valid;
    }

    // (tạm chưa dùng)
    public bool IsBlocked(Vector2Int pos)
    {
        return false;
    }

    // ✅ Grid → World (centered + không lệch)
    public Vector2 GridToWorld(Vector2Int pos)
    {
        float worldX = (pos.x - offsetX) * cellSize;
        float worldY = (pos.y - offsetY) * cellSize;

        return new Vector2(worldX, worldY);
    }

    // ✅ World → Grid (rất quan trọng nếu click map)
    public Vector2Int WorldToGrid(Vector2 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize + offsetX);
        int y = Mathf.RoundToInt(worldPos.y / cellSize + offsetY);

        return new Vector2Int(x, y);
    }

    // ✅ Debug vẽ grid trong Scene
    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        float drawOffsetX = (width - 1) / 2f;
        float drawOffsetY = (height - 1) / 2f;

        for (int x = -width / 2; x < width / 2; x++)
        {
            for (int y = -height / 2; y < height / 2; y++)
            {
                Vector2 pos = new Vector2(
                    (x - drawOffsetX) * cellSize,
                    (y - drawOffsetY) * cellSize
                );

                Gizmos.DrawWireCube(pos, Vector3.one * cellSize);
            }
        }
    }
}