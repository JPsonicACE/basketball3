using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody))]
public class BounceSound : MonoBehaviour
{
    public AudioClip hitSound;

    [Header("Sound Settings")]
    public float minImpactSpeed = 1.5f;
    public float maxImpactSpeed = 12f;
    public float minVolume = 0.15f;
    public float maxVolume = 1f;

    [Header("Pitch Randomness")]
    public float minPitch = 0.9f;
    public float maxPitch = 1.1f;

    [Header("Spam Protection")]
    public float soundCooldown = 0.08f;

    private AudioSource audioSource;
    private float lastSoundTime;

    private Rigidbody RigidBody;

    public float thickness = 0.3f;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // 3D sound
        RigidBody = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        PlayBounceSound(collision);
    

    }



    void OnCollisionStay(Collision collision)
    {
        PlayBounceSound(collision);
    }

    void PlayBounceSound(Collision collision)
    {
        if (hitSound == null)
            return;

        if (Time.time < lastSoundTime + soundCooldown)
            return;

        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed < minImpactSpeed)
            return;

        float volumePercent = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, impactSpeed);
        float volume = Mathf.Lerp(minVolume, maxVolume, volumePercent);

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(hitSound, volume);

        lastSoundTime = Time.time;
    }
}