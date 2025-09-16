using UnityEngine;
using System.Collections;


public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public float jumpingPower = 16f;

    public float inertiaDuration = 0.5f;

    private bool isFacingRight = true;

    public float horizontal;
    private float inertiaDirection = 0f;
    private float inertiaAmount = 0f; // 1 → полная инерция, 0 → никакой


    private bool wasTimeStopped = false;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private PlayerCopyPastAbility playerAbilities;

    void Update()
    {
        // Проверяем, изменилась ли пауза времени
        if (wasTimeStopped && !playerAbilities.isTimeStopped())
        {
            // Время только что разморозилось — запускаем инерцию
            StartCoroutine(ApplyInertiaAfterTimeStop());
        }
        wasTimeStopped = playerAbilities.isTimeStopped();

        // Только если не применяем инерцию — берём input
        if (!playerAbilities.isTimeStopped() && inertiaAmount <= 0f)
        {
            horizontal = Input.GetAxisRaw("Horizontal");
        }


        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpingPower);
        }

        if (Input.GetButtonDown("Jump") && rb.linearVelocityY > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.75f);
        }

        Flip();
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void FixedUpdate()
    {
        if (!playerAbilities.isTimeStopped())
        {
             float moveX;

            if (inertiaAmount > 0f)
            {
                moveX = Mathf.Lerp(0f, inertiaDirection, inertiaAmount);
            }
            else
            {
                moveX = horizontal;
            }

            rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocityY);
        }
    }

    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x = -1 * localScale.x;
            transform.localScale = localScale;
        }
    }
    
    private IEnumerator ApplyInertiaAfterTimeStop()
    {
        // Сохраняем направление и начинаем инерцию
        inertiaDirection = horizontal;
        inertiaAmount = 1f;

        float elapsed = 0f;

        while (elapsed < inertiaDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            inertiaAmount = Mathf.Clamp01(1f - (elapsed / inertiaDuration));
            yield return null;
        }

        inertiaAmount = 0f;
    }
}
