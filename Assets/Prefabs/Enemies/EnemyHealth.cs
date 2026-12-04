using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public AudioClip hurtClip;
    public AudioClip deathClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private int currentHealth;
    private SpriteRenderer sr;
    private Color originalColor;

    void Awake()
    {
        currentHealth = maxHealth;
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log(name + " took " + amount + " damage, health now " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            PlaySound(hurtClip);
            if (sr != null) StartCoroutine(Flash());
        }
    }

    IEnumerator Flash()
    {
        sr.color = Color.white;
        yield return new WaitForSeconds(0.08f);
        sr.color = originalColor;
    }

    void Die()
    {
        QuestEvents.RaiseEnemyKilled();
        PlaySound(deathClip);
        Destroy(gameObject);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null || Camera.main == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }
}