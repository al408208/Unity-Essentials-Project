using UnityEngine;

//[ExecuteAlways] // Allows it to update in editor mode too
public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Number of real-time seconds for a full 360° day cycle.")]
    [SerializeField]
    private float dayLengthInSeconds = 120f;

    [Tooltip("Axis of rotation (default is Vector3.right for X-axis).")]
    public Vector3 rotationAxis = Vector3.right;

    private void Update()
    {
        if (dayLengthInSeconds <= 0f) return;

        float degreesPerSecond = 360f / dayLengthInSeconds;
        transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.World);
    }
}
