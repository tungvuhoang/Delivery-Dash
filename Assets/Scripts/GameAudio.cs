using UnityEngine;

public class GameAudio : MonoBehaviour
{
    [SerializeField] AudioSource effects;
    [SerializeField] AudioSource engine;
    [SerializeField] AudioClip menu;
    [SerializeField] AudioClip pickup;
    [SerializeField] AudioClip delivery;
    [SerializeField] AudioClip boost;
    [SerializeField] AudioClip collision;
    [SerializeField] AudioClip countdown;
    [SerializeField] AudioClip timeUp;

    float engineVolume;
    float nextCollisionTime;

    void Awake()
    {
        engineVolume = engine.volume;
        engine.volume = 0f;
    }

    public void Menu() => effects.PlayOneShot(menu);
    public void Pickup() => effects.PlayOneShot(pickup);
    public void Delivery() => effects.PlayOneShot(delivery, 0.8f);
    public void Boost() => effects.PlayOneShot(boost, 0.85f);
    public void Countdown() => effects.PlayOneShot(countdown, 0.55f);
    public void TimeUp() => effects.PlayOneShot(timeUp);

    public void Collision(float speed)
    {
        if (speed < 0.5f || Time.time < nextCollisionTime) return;
        nextCollisionTime = Time.time + 0.25f;
        effects.PlayOneShot(collision, Mathf.Clamp01(speed / 5f));
    }

    public void UpdateEngine(float speed)
    {
        float throttle = Mathf.Clamp01(speed / 10f);
        float volume = speed > 0.1f ? engineVolume * (0.5f + 0.5f * throttle) : 0f;
        engine.volume = Mathf.MoveTowards(engine.volume, volume, Time.deltaTime * engineVolume * 6f);
        engine.pitch = Mathf.MoveTowards(engine.pitch, 0.8f + 0.65f * throttle, Time.deltaTime * 3f);
        if (engine.volume > 0f && !engine.isPlaying) engine.Play();
        if (engine.volume == 0f && engine.isPlaying) engine.Stop();
    }

    public void StopEngine()
    {
        engine.Stop();
        engine.volume = 0f;
    }
}
