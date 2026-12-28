using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class Delivery : MonoBehaviour
{
    [SerializeField] float pickupDestroyDelay = 0.3f;
    [SerializeField] Spawner spawner;
    [SerializeField] GameAudio gameAudio;

    ParticleSystem packageEffect;
    public bool HasPackage { get; private set; }
    public int DeliveredCount { get; private set; }
    public GameObject Target => spawner.Target;

    void Awake()
    {
        packageEffect = GetComponent<ParticleSystem>();
    }

    public string ConfigurationError()
    {
        if (!spawner) return "Delivery.spawner";
        if (!packageEffect) return "Delivery.ParticleSystem";
        return spawner.ConfigurationError();
    }

    public void BeginRound()
    {
        DeliveredCount = 0;
        HasPackage = false;
        enabled = true;
        spawner.SpawnPackage();
    }

    public void EndRound()
    {
        enabled = false;
        spawner.Clear();
        packageEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || other.gameObject != Target) return;

        if (other.CompareTag("Package") && !HasPackage)
        {
            HasPackage = true;
            if (gameAudio) gameAudio.Pickup();
            packageEffect.Play();
            other.enabled = false;
            Destroy(other.gameObject, pickupDestroyDelay);
            spawner.SpawnCustomer();
        }
        else if (other.CompareTag("Customer") && HasPackage)
        {
            HasPackage = false;
            DeliveredCount++;
            if (gameAudio) gameAudio.Delivery();
            packageEffect.Stop();
            other.enabled = false;
            Destroy(other.gameObject);
            spawner.SpawnPackage();
        }
    }
}
