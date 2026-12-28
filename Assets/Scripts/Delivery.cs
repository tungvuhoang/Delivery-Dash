using UnityEngine;

public class Delivery : MonoBehaviour
{
    [SerializeField] float pickupDestroyDelay = 0.3f;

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
            Destroy(other.gameObject, pickupDestroyDelay);
        }
        else if (other.CompareTag("Customer") && hasPackage)
        {
            hasPackage = false;
            packageEffect.Stop();
            Destroy(other.gameObject);
        }
    }
}