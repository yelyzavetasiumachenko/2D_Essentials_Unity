using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("How many real-world seconds it takes for a full 24-hour cycle.")]
    public float secondsPerDay = 120f;

    [Header("Initial State")]
    [Range(0, 1)]
    public float timeOfDay = 0.25f; // 0.25 is roughly morning/sunrise

    void Update()
    {
        // Calculate how much to rotate this frame based on time
        // 360 degrees divided by the total seconds in a day
        float rotationAngle = (360f / secondsPerDay) * Time.deltaTime;

        // Rotate around the X-axis (Sun rise/set movement)
        transform.Rotate(Vector3.right, rotationAngle);

        // Optional: Keep track of the 0.0 to 1.0 time value
        timeOfDay += Time.deltaTime / secondsPerDay;
        if (timeOfDay >= 1) timeOfDay = 0;
    }
}
