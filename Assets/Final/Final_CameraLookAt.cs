
using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineAnimate))]
public class Final_CameraLookAt : MonoBehaviour
{
    [System.Serializable]
    public class LookPoint
    {
        [Range(0f, 1f)]
        public float progress;
        public Transform target;
    }

    [SerializeField] private LookPoint[] lookPoints;

    private SplineAnimate splineAnimate;

    void Awake()
    {
        splineAnimate = GetComponent<SplineAnimate>();
    }

    void LateUpdate()
    {
        if (lookPoints == null || lookPoints.Length == 0)
            return;

        // 전체 이동 시간에 대한 현재 진행 비율
        float t = Mathf.Clamp01(
            splineAnimate.ElapsedTime /
            Mathf.Max(splineAnimate.Duration, 0.001f)
        );

        // 첫 번째 시선 지점
        if (t <= lookPoints[0].progress)
        {
            LookAtTarget(lookPoints[0].target);
            return;
        }

        // 현재 진행도에 해당하는 시선 구간 찾기
        for (int i = 0; i < lookPoints.Length - 1; i++)
        {
            LookPoint a = lookPoints[i];
            LookPoint b = lookPoints[i + 1];

            if (t <= b.progress)
            {
                if (a.target == null || b.target == null)
                    return;

                float u = Mathf.InverseLerp(
                    a.progress, b.progress, t);

                // 시선이 부드럽게 전환되도록 보간
                u = Mathf.SmoothStep(0f, 1f, u);

                Vector3 dirA =
                    a.target.position - transform.position;

                Vector3 dirB =
                    b.target.position - transform.position;

                if (dirA.sqrMagnitude < 0.0001f ||
                    dirB.sqrMagnitude < 0.0001f)
                    return;

                Quaternion rotA =
                    Quaternion.LookRotation(dirA, Vector3.up);

                Quaternion rotB =
                    Quaternion.LookRotation(dirB, Vector3.up);

                transform.rotation =
                    Quaternion.Slerp(rotA, rotB, u);

                // 카메라의 좌우 기울어짐 방지
                Vector3 angles = transform.eulerAngles;
                transform.rotation =
                    Quaternion.Euler(angles.x, angles.y, 0f);

                return;
            }
        }

        // 마지막 시선 지점
        LookAtTarget(
            lookPoints[lookPoints.Length - 1].target);
    }

    void LookAtTarget(Transform target)
    {
        if (target != null)
        {
            transform.LookAt(target, Vector3.up);
        }
    }
}
