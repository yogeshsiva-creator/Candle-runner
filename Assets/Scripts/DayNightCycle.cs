using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float rotationSpeed = 10f;

    public float dayIntensity = 1.2f;
    public float nightIntensity = 0.05f;

    void Update()
    {
        // Rotate sun
        sun.transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);

        // Check sun height
        if (sun.transform.eulerAngles.x > 180)
        {
            // Night
            sun.intensity = nightIntensity;
            RenderSettings.ambientLight = Color.black;
        }
        else
        {
            // Day
            sun.intensity = dayIntensity;
            RenderSettings.ambientLight = Color.gray;
        }
    }

    // ✅ ADD THIS FUNCTION ONLY
    public void ForceToggle()
    {
        Vector3 angles = sun.transform.eulerAngles;

        if (angles.x > 180)
        {
            // Currently night → switch to day
            sun.transform.eulerAngles = new Vector3(50f, angles.y, angles.z);
        }
        else
        {
            // Currently day → switch to night
            sun.transform.eulerAngles = new Vector3(200f, angles.y, angles.z);
        }
    }
}