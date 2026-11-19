using UnityEngine;

public class BoundedCameraYaw : MonoBehaviour
{
    [Header("Angles bornés sur l'axe Y du Pivot (en degrés)")]
    [SerializeField] private float minAngle = -45f;
    [SerializeField] private float maxAngle = 45f;

    [Header("Vitesse du va-et-vient")]
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private float phaseOffset = 0f;
    [SerializeField] private bool smoothEnds = true;

    private float baseX;
    private float baseZ;

    private void Awake()
    {
        Vector3 euler = transform.localEulerAngles;
        baseX = euler.x;
        baseZ = euler.z;
    }

    private void Update()
    {
        float low = Mathf.Min(minAngle, maxAngle);
        float high = Mathf.Max(minAngle, maxAngle);

        float t = Mathf.PingPong(Time.time * speed + phaseOffset, 1f);
        if (smoothEnds)
        {
            t = Mathf.SmoothStep(0f, 1f, t);
        }

        float targetY = Mathf.Lerp(low, high, t);
        transform.localRotation = Quaternion.Euler(baseX, targetY, baseZ);
    }
}