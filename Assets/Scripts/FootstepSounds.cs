using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepSounds : MonoBehaviour
{
    public AudioClip[] footstepClips;
    public float stepInterval = 0.4f;
    [Range(0f, 1f)] public float volume = 0.5f;
    public float minPitch = 0.9f;
    public float maxPitch = 1.1f;

    private AudioSource audioSource;
    private Vector3 lastPosition;
    private float stepTimer;
    private float lastMoveTime = -10f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        if ((transform.position - lastPosition).sqrMagnitude > 0.000001f)
            lastMoveTime = Time.time;

        lastPosition = transform.position;
    }

    void Update()
    {
        bool moving = Time.time - lastMoveTime < 0.1f;

        if (moving)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                PlayStep();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayStep()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;

        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        if (clip == null) return;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip, volume);
    }
}