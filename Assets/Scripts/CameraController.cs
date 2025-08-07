using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("카메라 리스트")]
    [Tooltip("제어할 카메라들을 순서대로 등록합니다.")]
    public List<Camera> cameras;

    void Start()
    {
        // 게임 시작 시 첫 번째 카메라(Main Camera)만 활성화합니다.
        SwitchCamera(0);
    }

    void Update()
    {
        // 숫자패드 1, 2, 3 키 입력 감지
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            SwitchCamera(0); // 첫 번째 카메라 (Main)
        }
        else if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            SwitchCamera(1); // 두 번째 카메라 (Mission)
        }
        else if (Input.GetKeyDown(KeyCode.Keypad3))
        {
            SwitchCamera(2); // 세 번째 카메라 (Player)
        }
    }

    /// <summary>
    /// 지정된 인덱스의 카메라만 활성화하고 나머지는 비활성화하는 함수
    /// </summary>
    void SwitchCamera(int index)
    {
        // 카메라 리스트가 비어있거나 인덱스가 잘못되면 오류를 방지합니다.
        if (cameras == null || cameras.Count <= index)
        {
            Debug.LogError("카메라가 등록되지 않았거나, 인덱스가 잘못되었습니다.");
            return;
        }

        for (int i = 0; i < cameras.Count; i++)
        {
            // i와 index가 같으면 활성화, 다르면 비활성화합니다.
            bool isActivate = (i == index);
            cameras[i].gameObject.SetActive(isActivate);
        }
    }
}