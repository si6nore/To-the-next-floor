using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float rotationSpeed = 10f;

    private Rigidbody rb;
    private Animator animator;

    private Vector3 moveInput;
    private float currentSpeed;

    [Header("Combat")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int attackDamage = 20;
    [SerializeField] private float attackCooldown = 1f;

    private float attackTimer;


 


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        HandleInput();
        UpdateAnimator();

        attackTimer += Time.deltaTime;

        if (Input.GetMouseButtonDown(0) && attackTimer >= attackCooldown)
        {
            Attack();
            attackTimer = 0f;
        }


    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleInput()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        moveInput = new Vector3(x, 0f, z).normalized;
        currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (moveInput.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput);
            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            rb.MoveRotation(newRotation);
        }
    }

    private void Attack()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                MonsterHealth monster = hit.GetComponent<MonsterHealth>();
                if (monster != null)
                {
                    monster.TakeDamage(attackDamage);
                }
            }
        }
    }



    private void HandleMovement()
    {
        Vector3 velocity = moveInput * currentSpeed;
        velocity.y = rb.linearVelocity.y;   // 중력 유지

        rb.linearVelocity = velocity;
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", moveInput.magnitude);
    }
}
