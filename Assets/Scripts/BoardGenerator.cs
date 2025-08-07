using UnityEngine;
using System.Collections.Generic;

public class BoardGenerator : MonoBehaviour
{
    // 이제부터 BoardGenerator는 Instance라는 이름으로 씬에서 유일한 존재가 됩니다.
    public static BoardGenerator Instance { get; private set; }

    // 생성된 모든 타일의 Transform 정보를 순서대로 저장할 리스트
    public List<Transform> tileTransforms;

    [Header("미션 텍스쳐 설정")]
    [Tooltip("각 게임 칸에 순서대로 대응될 미션 텍스쳐 리스트")]
    public List<Texture2D> missionTextures;

    [Header("보드 설정")]
    public int spacesBetweenCorners = 5;
    public GameObject tilePrefab;

    [Header("타일 텍스쳐 설정")]
    [Tooltip("게임 칸에 순서대로 적용될 머티리얼 리스트")]
    public List<Material> tileMaterials;

    [Header("타일 크기 및 간격")]
    public Vector3 tileSize = new Vector3(1f, 1f, 1f);
    public float tileSpacing = 0.2f;

    [Header("주사위 공간 설정")]
    public float wallHeight = 5f;
    public float wallPadding = 0.5f;

    // ▼▼▼ Awake 함수가 추가되었습니다! ▼▼▼
    private void Awake()
    {
        // 씬에 Instance가 존재하지 않으면 자기 자신을 할당합니다.
        if (Instance == null)
        {
            Instance = this;
        }
        // 만약 이미 Instance가 존재한다면, 새로 생긴 자기 자신을 파괴하여 유일성을 보장합니다.
        else
        {
            Destroy(gameObject);
        }
    }
    // ▲▲▲ Awake 함수가 추가되었습니다! ▲▲▲

    [ContextMenu("Generate Board")]
    public void GenerateBoard()
    {
        if (tilePrefab == null) { Debug.LogError("Tile Prefab이 지정되지 않았습니다!"); return; }
        if (tileMaterials == null || tileMaterials.Count == 0) { Debug.LogError("적용할 머티리얼이 없습니다!"); return; }

        Transform existingBoard = transform.Find("GameBoard");
        if (existingBoard != null) { DestroyImmediate(existingBoard.gameObject); }

        GameObject boardParent = new GameObject("GameBoard");
        boardParent.transform.SetParent(this.transform);

        // ▼▼▼ 리스트 초기화 코드가 추가되었습니다! ▼▼▼
        tileTransforms = new List<Transform>();
        // ▲▲▲ 리스트 초기화 코드가 추가되었습니다! ▲▲▲

        float stepDistance = tileSize.x + tileSpacing;
        float sideLength = (spacesBetweenCorners + 1) * stepDistance;

        // ▼▼▼ 이 부분이 시계 방향으로 수정되었습니다! ▼▼▼
        int tileIndex = 0;

        // 1. 시작점 (Corner_0)
        PlaceTile(boardParent.transform, new Vector3(0, 0, 0), $"Tile_{tileIndex}", tileIndex++);

        // 2. 왼쪽 변 (Left Side)
        for (int i = 0; i < spacesBetweenCorners; i++)
        {
            PlaceTile(boardParent.transform, new Vector3(0, 0, (i + 1) * stepDistance), $"Tile_{tileIndex}", tileIndex++);
        }

        // 3. 좌측 상단 모서리 (Corner_1)
        PlaceTile(boardParent.transform, new Vector3(0, 0, sideLength), $"Tile_{tileIndex}", tileIndex++);

        // 4. 위쪽 변 (Top Side)
        for (int i = 0; i < spacesBetweenCorners; i++)
        {
            PlaceTile(boardParent.transform, new Vector3((i + 1) * stepDistance, 0, sideLength), $"Tile_{tileIndex}", tileIndex++);
        }

        // 5. 우측 상단 모서리 (Corner_2)
        PlaceTile(boardParent.transform, new Vector3(sideLength, 0, sideLength), $"Tile_{tileIndex}", tileIndex++);

        // 6. 오른쪽 변 (Right Side)
        for (int i = 0; i < spacesBetweenCorners; i++)
        {
            PlaceTile(boardParent.transform, new Vector3(sideLength, 0, sideLength - ((i + 1) * stepDistance)), $"Tile_{tileIndex}", tileIndex++);
        }

        // 7. 우측 하단 모서리 (Corner_3)
        PlaceTile(boardParent.transform, new Vector3(sideLength, 0, 0), $"Tile_{tileIndex}", tileIndex++);

        // 8. 아래쪽 변 (Bottom Side)
        for (int i = 0; i < spacesBetweenCorners; i++)
        {
            PlaceTile(boardParent.transform, new Vector3(sideLength - ((i + 1) * stepDistance), 0, 0), $"Tile_{tileIndex}", tileIndex++);
        }
        // ▲▲▲ 이 부분이 수정되었습니다! ▲▲▲

        CreateInvisibleWalls(boardParent.transform, sideLength);
        Vector3 boardCenterOffset = new Vector3(sideLength / 2, 0, sideLength / 2);
        boardParent.transform.position = -boardCenterOffset;
    }

    // (이하 다른 함수들은 변경 사항이 없습니다.)
    private void PlaceTile(Transform parent, Vector3 position, string name, int index)
    {
        GameObject newTile = Instantiate(tilePrefab, position, Quaternion.identity, parent);
        newTile.transform.localScale = tileSize;
        newTile.name = name;

        // ▼▼▼ 리스트에 타일 Transform을 추가하는 코드가 추가되었습니다! ▼▼▼
        tileTransforms.Add(newTile.transform);
        //Debug.Log(tileTransforms[index].transform.localPosition);
        // ▲▲▲ 리스트에 타일 Transform을 추가하는 코드가 추가되었습니다! ▲▲▲

        int materialIndex = index % tileMaterials.Count;
        newTile.GetComponent<MeshRenderer>().material = tileMaterials[materialIndex];
    }
    private void CreateInvisibleWalls(Transform parent, float boardSideLength)
    {
        GameObject wallsParent = new GameObject("InvisibleWalls"); wallsParent.transform.SetParent(parent); float finalWallHeight = wallHeight * 4; float wallThickness = 0.1f; float wallYPos = finalWallHeight / 2; float innerBoundMin = tileSize.x / 2 + wallPadding; float innerBoundMax = boardSideLength - (tileSize.x / 2) - wallPadding; float innerSideLength = innerBoundMax - innerBoundMin; Vector3[] wallPositions = { new Vector3(boardSideLength / 2, wallYPos, innerBoundMin - wallThickness / 2), new Vector3(boardSideLength / 2, wallYPos, innerBoundMax + wallThickness / 2), new Vector3(innerBoundMin - wallThickness / 2, wallYPos, boardSideLength / 2), new Vector3(innerBoundMax + wallThickness / 2, wallYPos, boardSideLength / 2) }; Vector3[] wallScales = { new Vector3(innerSideLength, finalWallHeight, wallThickness), new Vector3(innerSideLength, finalWallHeight, wallThickness), new Vector3(wallThickness, finalWallHeight, innerSideLength), new Vector3(wallThickness, finalWallHeight, innerSideLength) }; for (int i = 0; i < 4; i++) { GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.name = $"Wall_{i}"; wall.transform.SetParent(wallsParent.transform); wall.transform.position = wallPositions[i]; wall.transform.localScale = wallScales[i]; wall.GetComponent<MeshRenderer>().enabled = false; }
        GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube); ceiling.name = "Ceiling"; ceiling.transform.SetParent(wallsParent.transform); Vector3 ceilingPosition = new Vector3(boardSideLength / 2, finalWallHeight, boardSideLength / 2); Vector3 ceilingScale = new Vector3(innerSideLength, wallThickness, innerSideLength); ceiling.transform.position = ceilingPosition; ceiling.transform.localScale = ceilingScale; ceiling.GetComponent<MeshRenderer>().enabled = false;
    }
}