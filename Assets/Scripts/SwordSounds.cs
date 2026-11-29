using UnityEngine;

public class SwordSounds : MonoBehaviour
{
    public AudioClip[] swingClips;
    [Range(0f, 1f)] public float volume = 0.6f;
    public float minPitch = 0.9f;
    public float maxPitch = 1.15f;

    private AudioSource source;

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void PlaySwing()
    {
        if (swingClips == null || swingClips.Length == 0) return;

        AudioClip clip = swingClips[Random.Range(0, swingClips.Length)];
        if (clip == null) return;

        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clip, volume);
    }
}