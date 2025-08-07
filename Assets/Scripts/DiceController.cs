using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DiceController : MonoBehaviour
{
    public static event Action<int> OnDiceRolled;

    [Header("주사위 설정")]
    [Tooltip("주사위를 떨어트릴 위치")]
    public Vector3 dropPosition = new Vector3(0, 5f, 0); // 주사위 낙하 시작 위치
    public float torqueForce = 30f;
    // ▼▼▼ 이 부분이 추가되었습니다! ▼▼▼
    [Tooltip("회전력을 몇 번에 걸쳐 가할지")]
    public int torqueImpulseCount = 3;
    [Tooltip("각 회전력 사이의 시간 간격")]
    public float torqueInterval = 0.05f;
    // ▲▲▲ 이 부분이 추가되었습니다! ▲▲▲

    public float extraGravityForce = 20f;
    public float groundCheckDistance = 1.1f;

    // jumpForce 변수는 더 이상 사용하지 않으므로 삭제했습니다.
    // public float jumpForce = 10f; 

    private Rigidbody rb;
    private bool isRolling = false;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // ▼▼▼ 이 줄을 추가하여 회전 속도 제한을 풀어줍니다! ▼▼▼
        // 기본값은 7이며, 더 높은 값으로 설정할수록 빠르게 회전할 수 있습니다.
        rb.maxAngularVelocity = 25;
        // ▲▲▲ 이 줄을 추가해주세요! ▲▲▲

        // 시작할 때의 위치를 저장해 둡니다.
        transform.position = new Vector3(0, 2f, 0);
        startPosition = transform.position;

    }

    void FixedUpdate()
    {
        if (!IsGrounded())
        {
            rb.AddForce(Vector3.down * extraGravityForce, ForceMode.Acceleration);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isRolling)
        {
            // 이제 코루틴을 시작합니다.
            StartCoroutine(RollDiceCoroutine());
        }

        // ▼▼▼ 이 부분이 추가되었습니다! ▼▼▼
        // 'R' 키를 누르면 주사위를 리셋합니다.
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetDice();
        }
        // ▲▲▲ 이 부분이 추가되었습니다! ▲▲▲
    }

    // ▼▼▼ 이 함수가 코루틴으로 수정되었습니다! ▼▼▼
    /// 주사위를 지정된 위치에서 떨어뜨리고, 여러 번 회전력을 가합니다.
    private IEnumerator RollDiceCoroutine()
    {
        isRolling = true;

        // 1. 물리 상태 초기화 및 낙하 위치로 이동
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = dropPosition;
        // 주사위의 초기 각도를 완전히 무작위로 설정합니다.
        transform.rotation = UnityEngine.Random.rotation;

        // 2. 지정된 횟수만큼 짧은 간격으로 회전력을 여러 번 가합니다.
        for (int i = 0; i < torqueImpulseCount; i++)
        {
            float randomX = UnityEngine.Random.Range(-1f, 1f);
            float randomY = UnityEngine.Random.Range(-1f, 1f);
            float randomZ = UnityEngine.Random.Range(-1f, 1f);
            rb.AddTorque(new Vector3(randomX, randomY, randomZ).normalized * torqueForce, ForceMode.Impulse);

            // 다음 회전력을 가하기 전 잠시 대기
            yield return new WaitForSeconds(torqueInterval);
        }

        // 3. 결과 확인 코루틴을 시작합니다.
        StartCoroutine(CheckResult());
    }
    // ▲▲▲ 이 함수가 코루틴으로 수정되었습니다! ▲▲▲

    private IEnumerator CheckResult()
    {
        yield return new WaitUntil(() => rb.IsSleeping());

        int result = GetDiceNumber();
        Debug.Log($"주사위 결과: {result}");

        // 이벤트를 구독(listen)하는 모든 스크립트에 결과값을 전달합니다.
        OnDiceRolled?.Invoke(result);

        isRolling = false;
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    private int GetDiceNumber()
    {
        Vector3[] faceDirections = {
            transform.up, transform.forward, transform.right,
            -transform.right, -transform.forward, -transform.up
        };
        int[] faceNumbers = { 1, 2, 3, 4, 5, 6 };

        float maxDot = -1f;
        int result = 0;

        for (int i = 0; i < faceDirections.Length; i++)
        {
            float dot = Vector3.Dot(faceDirections[i], Vector3.up);
            if (dot > maxDot)
            {
                maxDot = dot;
                result = faceNumbers[i];
            }
        }
        return result;
    }

    private void ResetDice()
    {
        // 리셋 시 진행중인 코루틴을 모두 멈춥니다.
        StopAllCoroutines();
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        isRolling = false;
        Debug.Log("주사위 위치가 초기화되었습니다.");
    }
}