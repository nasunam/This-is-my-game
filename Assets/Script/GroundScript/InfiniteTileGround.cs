using UnityEngine;

public class InfiniteTileGround : MonoBehaviour
{
    [Header("参数")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private int extraTiles = 2;
    [SerializeField] private Camera targetCamera;

    private Transform cameraTransform;
    private Vector2Int gridSize;
    private Vector3 lastCameraPos;
    private SpriteRenderer[,] tileGrid;
    private Transform tileParent;

    private float spriteWidth;
    private float spriteHeight;
    private Vector3 tileScale;

    void Start()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        cameraTransform = targetCamera.transform;

        // 1. 自动缩放瓦片，使实际尺寸 = tileSize
        SpriteRenderer prefabSr = tilePrefab.GetComponent<SpriteRenderer>();
        if (prefabSr != null && prefabSr.sprite != null)
        {
            spriteWidth = prefabSr.sprite.bounds.size.x;
            spriteHeight = prefabSr.sprite.bounds.size.y;
            // 加入微小的重叠（0.001f）以确保边缘覆盖
            float scaleX = (tileSize + 0.001f) / spriteWidth;
            float scaleY = (tileSize + 0.001f) / spriteHeight;
            tileScale = new Vector3(scaleX, scaleY, 1f);
        }

        float vertExtent = targetCamera.orthographicSize;
        float horzExtent = vertExtent * targetCamera.aspect;

        int tilesNeededX = Mathf.CeilToInt(horzExtent * 2f / tileSize) + extraTiles;
        int tilesNeededY = Mathf.CeilToInt(vertExtent * 2f / tileSize) + extraTiles;
        gridSize = new Vector2Int(tilesNeededX, tilesNeededY);

        tileParent = new GameObject("TileParent").transform;
        tileParent.SetParent(transform);

        tileGrid = new SpriteRenderer[gridSize.x, gridSize.y];
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                GameObject tile = Instantiate(tilePrefab, tileParent);
                tile.transform.localScale = tileScale;
                tileGrid[x, y] = tile.GetComponent<SpriteRenderer>();
            }
        }

        // 2. 相机像素对齐
        AlignCameraToPixels();

        UpdateTiles(cameraTransform.position);
        lastCameraPos = cameraTransform.position;
    }

    void LateUpdate()
    {
        // 先让Cinemachine更新相机位置（默认在LateUpdate），然后我们强制对齐像素
        AlignCameraToPixels(); // 这里会将相机位置取整

        if (Vector3.Distance(cameraTransform.position, lastCameraPos) > 0.001f)
        {
            UpdateTiles(cameraTransform.position);
            lastCameraPos = cameraTransform.position;
        }
    }

    void AlignCameraToPixels()
    {
        // 假设 PPU = 100（你Texture里的 Pixels Per Unit值）
        float ppu = 100f;
        Vector3 pos = cameraTransform.position;
        pos.x = Mathf.Round(pos.x * ppu) / ppu;
        pos.y = Mathf.Round(pos.y * ppu) / ppu;
        cameraTransform.position = pos;
    }

    void UpdateTiles(Vector3 cameraPos)
    {
        float startX = Mathf.Floor((cameraPos.x - (gridSize.x * tileSize * 0.5f)) / tileSize) * tileSize;
        float startY = Mathf.Floor((cameraPos.y - (gridSize.y * tileSize * 0.5f)) / tileSize) * tileSize;

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                // 仍然以中心为中心，但位置需要微调，让相邻瓦片无缝
                Vector3 tilePos = new Vector3(
                    startX + x * tileSize + tileSize * 0.5f,
                    startY + y * tileSize + tileSize * 0.5f,
                    0f
                );
                tileGrid[x, y].transform.position = tilePos;
            }
        }
    }
}