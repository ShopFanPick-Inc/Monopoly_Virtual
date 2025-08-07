using UnityEngine;

public class MissionPanelController : MonoBehaviour
{
    [Header("UI 오브젝트 설정")]
    [Tooltip("전체 패널 그룹 오브젝트 (보이기/숨기기 제어)")]
    public GameObject panelObject;

    [Tooltip("미션 이미지를 표시할 Plane 오브젝트의 Mesh Renderer")]
    public MeshRenderer missionImageRenderer;

    // 원본 머티리얼의 수정을 방지하기 위한 머티리얼 인스턴스
    private Material missionMaterialInstance;

    void Awake()
    {
        // 시작할 때 머티리얼의 복사본(인스턴스)을 만들어 둡니다.
        if (missionImageRenderer != null)
        {
            missionMaterialInstance = missionImageRenderer.material;
        }
    }

    void OnEnable()
    {
        // 말이 타일에 도착했을 때 UpdateMissionImage 함수를 실행하도록 구독
        PlayerPawnController.OnPawnArrivedAtTile += UpdateMissionImage;
    }

    void OnDisable()
    {
        // 구독 해제
        PlayerPawnController.OnPawnArrivedAtTile -= UpdateMissionImage;
    }

    void Start()
    {
        // 게임 시작 시 패널을 숨깁니다.
        if (panelObject != null)
        {
            panelObject.SetActive(false);
        }
    }

    void Update()
    {
        // 'Q' 키를 누르면 패널을 켜고 끕니다.
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (panelObject != null)
            {
                panelObject.SetActive(!panelObject.activeSelf);
            }
        }
    }

    /// <summary>
    /// 플레이어가 도착한 타일 인덱스에 맞춰 미션 이미지를 업데이트하는 함수
    /// </summary>
    private void UpdateMissionImage(int tileIndex)
    {
        // 보드 정보나 텍스쳐 정보가 없으면 실행하지 않음
        if (BoardGenerator.Instance == null || BoardGenerator.Instance.missionTextures == null || BoardGenerator.Instance.missionTextures.Count == 0)
        {
            return;
        }

        // 텍스쳐 리스트 개수 내에서 순환하도록 인덱스 계산
        int textureIndex = tileIndex % BoardGenerator.Instance.missionTextures.Count;
        Texture2D missionTexture = BoardGenerator.Instance.missionTextures[textureIndex];

        // 플레인 머티리얼의 메인 텍스쳐를 변경
        if (missionMaterialInstance != null && missionTexture != null)
        {
            missionMaterialInstance.mainTexture = missionTexture;
        }
    }
}