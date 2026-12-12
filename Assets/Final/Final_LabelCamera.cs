
using System.Collections;
using UnityEngine;

public class Final_LabelCamera : MonoBehaviour
{
    [SerializeField] private Transform[] cameraPoints;
    [SerializeField] private float shotDuration = 3.75f;
    [SerializeField] private UnityEngine.GameObject nextCamera;

    IEnumerator Start()
    {
        // 각 촬영 위치를 순서대로 보여 줌
        foreach (Transform point in cameraPoints)
        {
            if (point == null)
                continue;

            // 저장된 위치와 회전 각도로 이동
            transform.SetPositionAndRotation(
                point.position,
                point.rotation
            );

            // 지정된 시간 동안 구도 유지
            yield return new WaitForSeconds(shotDuration);
        }

        // 촬영이 끝나면 곡선 카메라 활성화
        if (nextCamera != null)
        {
            nextCamera.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
