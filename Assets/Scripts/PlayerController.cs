using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float maxSpeed = 8f;
    public float acceleration = 60f;
    public float jumpForce = 3.5f;
    public float fallGravityMultiplier = 2f;
    public float groundCheckDistance = 0.6f;

    public GameObject pickUpEffectPrefab;
    public GameManager gameManager;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private Vector2 moveInput;
    private int count;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.maxAngularVelocity = 50f;
        winTextObject.SetActive(false);
        SetCountText();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            gameManager.PlayJumpSfx();
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, ~0, QueryTriggerInteraction.Ignore);
    }

    void FixedUpdate()
    {
        Vector3 target = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0f, moveInput.y), 1f) * maxSpeed;
        Vector3 current = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 next = Vector3.MoveTowards(current, target, acceleration * Time.fixedDeltaTime);
        rb.AddForce(next - current, ForceMode.VelocityChange);

        if (rb.linearVelocity.y < 0f)
        {
            rb.AddForce(Physics.gravity * (fallGravityMultiplier - 1f), ForceMode.Acceleration);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PickUp")) return;

        Instantiate(pickUpEffectPrefab, other.transform.position, Quaternion.identity);
        gameManager.PlayPickupSfx();
        other.gameObject.SetActive(false);
        count++;
        SetCountText();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Enemy")) return;

        gameManager.OnPlayerLose();
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        Destroy(gameObject);
    }

    void SetCountText()
    {
        countText.text = "Count: " + count;

        if (count >= 12)
        {
            winTextObject.SetActive(true);
            gameManager.OnPlayerWin();
            GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null) Destroy(enemy);
        }
    }
}