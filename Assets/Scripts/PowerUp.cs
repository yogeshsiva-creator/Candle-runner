using UnityEngine;

public class PowerUp : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Only allow Player to collect
        if (!other.CompareTag("Player"))
            return;

        // ✅ Play power up sound safely
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayPowerUp();
        }
        else
        {
            Debug.LogWarning("SoundManager instance is NULL!");
        }

        // ✅ Call player power up function
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.CollectPowerUp();
        }

        // Destroy after small delay (ensures sound triggers properly)
        Destroy(gameObject, 0.05f);
    }
}