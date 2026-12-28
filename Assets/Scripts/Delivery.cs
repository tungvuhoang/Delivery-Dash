using UnityEngine;

public class Delivery : MonoBehaviour
{
    [SerializeField] float pickupDestroyDelay = 0.3f;
    [SerializeField] Spawner spawner;

    ParticleSystem packageEffect;
    bool hasPackage;

    void Awake()
    {
        packageEffect = GetComponent<ParticleSystem>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Package") && !hasPackage)
        {
            hasPackage = true;
            packageEffect.Play();
            other.enabled = false;
            Destroy(other.gameObject, pickupDestroyDelay);
            spawner.SpawnCustomer();
        }
        else if (other.CompareTag("Customer") && hasPackage)
        {
            hasPackage = false;
            packageEffect.Stop();
            other.enabled = false;
            Destroy(other.gameObject);
            spawner.SpawnPackage();
        }
    }
}