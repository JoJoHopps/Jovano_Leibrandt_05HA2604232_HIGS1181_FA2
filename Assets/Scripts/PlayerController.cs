using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 10f;

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public float shootCooldown = 0.3f;

    private Animator animator;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float lastShootTime;
    private Vector3 startPosition;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        //stop all player actions if dead or game is paused
        if (isDead) return;
        if (Time.timeScale == 0f) return;

        Movement();
        RotateToMouse();
        IsShooting();
        UpdateAnimation();
    }

    void Movement()
    {
        float x = 0f;
        float y = 0f;

        if (Input.GetKey(KeyCode.A)) x = -1f;
        if (Input.GetKey(KeyCode.D)) x = 1f;
        if (Input.GetKey(KeyCode.W)) y = 1f;
        if (Input.GetKey(KeyCode.S)) y = -1f;

        moveInput = new Vector2(x, y).normalized;
        float currentSpeed = Sprint();
        rb.linearVelocity = moveInput * currentSpeed;
    }

    float Sprint()
    {
        if (Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift))
        {
            return sprintSpeed;
        }
        return moveSpeed;
    }

    void RotateToMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Vector2 direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle );
    }

    void IsShooting()
    {
        if (Input.GetMouseButtonDown(0) &&
            Time.time > lastShootTime + shootCooldown)
        {
            Shoot();
            lastShootTime = Time.time;
        }
    }

    void Shoot()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Vector2 direction = (mousePos - transform.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.linearVelocity = direction * bulletSpeed;

        Destroy(bullet, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("💀 Player died!");
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        GetComponent<SpriteRenderer>().color = Color.red;
        StartCoroutine(RestartAfterDelay());
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ResetPlayer()
    {
        isDead = false;
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
        GetComponent<SpriteRenderer>().color = Color.cyan;
    }

    void UpdateAnimation()
    {
        // Check if player is actually moving
        bool isMoving = moveInput.magnitude > 0;

        // Tell animator whether to play walk or idle
        if (animator != null)
        {
            animator.SetBool("isWalking", isMoving);
        }
    }
}