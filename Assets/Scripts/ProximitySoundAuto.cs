using UnityEngine;

public class ProximitySoundAuto : MonoBehaviour
{
    public AudioClip sound;
    public float radius = 8f;

    private Transform player;
    private AudioSource audioSource;

    void Start()
    {
        // Find player
        player = GameObject.FindGameObjectWithTag("Candle").transform;

        // Add AudioSource automatically
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = sound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // 3D sound
    }

    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= radius)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}