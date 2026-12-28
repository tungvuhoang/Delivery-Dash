using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] TMP_Text boostText;

    float currentSpeed;

    void Start()
    {
        SetBoost(false);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        float move = 0f;
        float steer = 0f;

        if (keyboard.wKey.isPressed) move = 1f;
        else if (keyboard.sKey.isPressed) move = -1f;

        if (keyboard.aKey.isPressed) steer = 1f;
        else if (keyboard.dKey.isPressed) steer = -1f;

        transform.Rotate(0f, 0f, steer * steerSpeed * Time.deltaTime);
        transform.Translate(0f, move * currentSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Boost")) return;

        SetBoost(true);
        Destroy(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("WorldCollision"))
        {
            SetBoost(false);
        }
    }

    void SetBoost(bool isBoosting)
    {
        currentSpeed = isBoosting ? boostSpeed : regularSpeed;

        if (boostText != null)
        {
            boostText.gameObject.SetActive(isBoosting);
        }
    }
}