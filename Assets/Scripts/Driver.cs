using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] InputActionAsset actions;
    [SerializeField] GameObject boostPickup;
    [SerializeField] GameAudio gameAudio;
    [SerializeField, Min(0.1f)] float boostRespawnSeconds = 6f;

    Rigidbody2D body;
    InputAction moveAction;
    Vector3 startPosition;
    Quaternion startRotation;
    Vector2 input;
    float respawnAt;

    public bool IsBoosting { get; private set; }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        startRotation = transform.rotation;
        body.simulated = false;
        if (actions) moveAction = actions.FindAction("Player/Move");
    }

    public string ConfigurationError()
    {
        if (!body) return "Driver.Rigidbody2D";
        if (!actions) return "Driver.actions";
        if (moveAction == null) return "Player/Move";
        if (!boostPickup) return "Driver.boostPickup";
        return null;
    }

    public void ResetCar()
    {
        // The body is out of simulation on both the menu and the results screen.
        transform.SetPositionAndRotation(startPosition, startRotation);
        boostPickup.SetActive(true);
    }

    public void BeginRound()
    {
        ResetCar();
        body.simulated = true;
        body.position = startPosition;
        body.rotation = startRotation.eulerAngles.z;
        enabled = true;
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction?.Disable();
        input = Vector2.zero;
        IsBoosting = false;
        if (gameAudio) gameAudio.StopEngine();
        if (!body) return;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.simulated = false;
    }

    void Update()
    {
        input = moveAction.ReadValue<Vector2>();
        if (gameAudio) gameAudio.UpdateEngine(body.linearVelocity.magnitude);
        if (!boostPickup.activeSelf && Time.time >= respawnAt)
        {
            boostPickup.SetActive(true);
        }
    }

    void FixedUpdate()
    {
        float angle = body.rotation - input.x * steerSpeed * Time.fixedDeltaTime;
        body.MoveRotation(angle);
        float speed = IsBoosting ? boostSpeed : regularSpeed;
        Vector2 forward = Quaternion.Euler(0f, 0f, angle) * Vector2.up;
        body.linearVelocity = forward * (input.y * speed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || other.gameObject != boostPickup) return;
        IsBoosting = true;
        if (gameAudio) gameAudio.Boost();
        boostPickup.SetActive(false);
        respawnAt = Time.time + boostRespawnSeconds;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("WorldCollision")) return;
        IsBoosting = false;
        if (gameAudio) gameAudio.Collision(collision.relativeVelocity.magnitude);
    }
}
