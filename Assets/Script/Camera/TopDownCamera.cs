using UnityEngine;

public class TopDownCamera : MonoBehaviour
{
    public Transform target;        // 따라갈 대상 (플레이어)
    public Vector3 offset;          // 카메라 위치 오프셋
    public float smoothSpeed = 5f;  // 부드러움 정도

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
