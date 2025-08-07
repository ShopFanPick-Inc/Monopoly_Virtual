using UnityEngine;

public class PlayerCameraFollow : MonoBehaviour
{
    [Header("카메라 추적 설정")]
    [Tooltip("추적할 대상 (플레이어 말)")]
    public Transform target;

    [Tooltip("대상으로부터 떨어질 거리")]
    public Vector3 offset = new Vector3(0, 5f, -7f);

    [Tooltip("카메라의 부드러운 이동 속도")]
    [Range(0.01f, 1.0f)]
    public float smoothSpeed = 0.125f;

    // LateUpdate는 모든 Update 함수가 실행된 후 마지막에 호출됩니다.
    // 캐릭터의 움직임이 모두 끝난 후 카메라가 따라가게 하므로, 떨림 현상이 없습니다.
    void LateUpdate()
    {
        // 추적 대상이 없으면 아무것도 하지 않습니다.
        if (target == null) return;

        // 1. 카메라가 있어야 할 목표 위치를 계산합니다. (대상의 위치 + 설정된 거리)
        Vector3 desiredPosition = target.position + offset;

        // 2. 현재 카메라 위치에서 목표 위치까지 부드럽게 이동시킵니다. (Lerp 사용)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // 3. 항상 대상을 바라보도록 카메라를 회전시킵니다.
        transform.LookAt(target);
    }
}