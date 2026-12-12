using UnityEngine;

public class Mid_FloatingLight : MonoBehaviour
{
    [SerializeField] private Vector3 moveAmount = new Vector3(0.15f, 0.2f, 0.15f);
    [SerializeField] private float verticalSpeed = 1.5f;
    [SerializeField] private float horizontalSpeed = 1.0f;
    [SerializeField] private float phaseOffset = 0f;

    private Vector3 startLocalPosition;

    void OnEnable()
    {
        startLocalPosition = transform.localPosition;
    }

    void Update()
    {
        float t = Time.time + phaseOffset;

        float x = Mathf.Cos(t * horizontalSpeed) * moveAmount.x;
        float y = Mathf.Sin(t * verticalSpeed) * moveAmount.y;
        float z = Mathf.Sin(t * horizontalSpeed) * moveAmount.z;

        transform.localPosition = startLocalPosition + new Vector3(x, y, z);
    }
}