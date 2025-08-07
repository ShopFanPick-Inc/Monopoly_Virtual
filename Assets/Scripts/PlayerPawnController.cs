using System;
using System.Collections;
using UnityEngine;

public class PlayerPawnController : MonoBehaviour
{
    [Header("말 설정")]
    [Tooltip("한 칸 이동하는 데 걸리는 시간")]
    public float moveSpeed = 0.25f;

    // ▼▼▼ 이 부분이 추가되었습니다! ▼▼▼
    [Tooltip("한 칸씩 이동 후 멈추는 시간")]
    public float pauseBetweenSteps = 0.2f;
    // ▲▲▲ 이 부분이 추가되었습니다! ▲▲▲

    [Tooltip("타일 위로 얼마나 띄울지")]
    public float yOffset = 0.5f;

    // (이하 다른 변수들은 이전과 동일)
    private int currentTileIndex = 0;
    private int stepsToMove = 0;
    private bool canMove = false;

    // 말이 타일에 도착했음을 알리는 static 이벤트 (도착한 타일 인덱스를 전달)
    public static event Action<int> OnPawnArrivedAtTile;

    // (OnEnable, OnDisable, Start, Update, PrepareToMove 함수는 이전과 동일)
    void OnEnable() { DiceController.OnDiceRolled += PrepareToMove; }
    void OnDisable() { DiceController.OnDiceRolled -= PrepareToMove; }
    void Start()
    {
        if (BoardGenerator.Instance != null && BoardGenerator.Instance.tileTransforms != null && BoardGenerator.Instance.tileTransforms.Count > 0)
        {
            Vector3 startPos = BoardGenerator.Instance.tileTransforms[0].position;
            transform.position = new Vector3(startPos.x, yOffset, startPos.z);

            // ▼▼▼ 게임 시작 시, 첫 번째 칸(0번)에 대한 이벤트를 즉시 발생시킵니다.
            OnPawnArrivedAtTile?.Invoke(currentTileIndex);
        }
        else
        {
            Debug.LogWarning("보드 정보가 없습니다. 보드를 먼저 생성해주세요.");
        }
    }
    void Update() { if (canMove && Input.GetKeyDown(KeyCode.Return)) { canMove = false; StartCoroutine(MovePawn()); } }
    private void PrepareToMove(int diceResult) { stepsToMove = diceResult; canMove = true; Debug.Log($"{stepsToMove}칸 이동할 준비 완료! 엔터 키를 누르세요."); }

    // ▼▼▼ MovePawn 함수가 수정되었습니다! ▼▼▼
    private IEnumerator MovePawn()
    {
        for (int i = 0; i < stepsToMove; i++)
        {
            // 1. 다음 타일 인덱스 계산
            currentTileIndex = (currentTileIndex + 1) % BoardGenerator.Instance.tileTransforms.Count;

            // 2. 목표 위치 설정
            Vector3 targetPos = BoardGenerator.Instance.tileTransforms[currentTileIndex].position + new Vector3(0, yOffset, 0);

            // 3. 부드럽게 한 칸 이동
            Vector3 startPos = transform.position;
            float timeElapsed = 0;
            while (timeElapsed < moveSpeed)
            {
                transform.position = Vector3.Lerp(startPos, targetPos, timeElapsed / moveSpeed);
                timeElapsed += Time.deltaTime;
                yield return null; // 한 프레임 대기
            }
            transform.position = targetPos; // 정확한 위치로 보정

            // 4. 한 칸 이동 후 잠시 대기
            // 마지막 칸에 도착한 후에는 멈추지 않도록 조건을 추가합니다.
            if (i < stepsToMove - 1)
            {
                yield return new WaitForSeconds(pauseBetweenSteps);
            }
        }

        Debug.Log($"이동 완료! 현재 위치: {currentTileIndex}번 타일");

        // ▼▼▼ 이동 완료 후, 도착한 칸에 대한 이벤트를 발생시킵니다.
        OnPawnArrivedAtTile?.Invoke(currentTileIndex);
    }
    // ▲▲▲ MovePawn 함수가 수정되었습니다! ▲▲▲
}