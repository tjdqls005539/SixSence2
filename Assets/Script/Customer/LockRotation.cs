using UnityEngine;

public class LockRotation : MonoBehaviour
{
    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.rotation; // 초기 회전 저장
    }

    void LateUpdate()
    {
        transform.rotation = initialRotation; // 매 프레임 회전 고정
    }
}

