using UnityEngine;

public class TitanController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float attackRange = 5f;
    public float attackDamage = 20f;
    public float health = 100f;
    public float detectionRange = 50f;
    
    private Rigidbody rb;
    private Transform player;
    private float currentHealth;
    private Animator animator;
    private float attackCooldown = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        currentHealth = health;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (attackCooldown > 0)
            attackCooldown -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (player == null) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer < detectionRange)
        {
            if (distanceToPlayer > attackRange)
            {
                ChasePlayer(player.position);
            }
            else if (attackCooldown <= 0)
            {
                Attack();
            }
        }
    }

    void ChasePlayer(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        rb.velocity = direction * moveSpeed;
        
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void Attack()
    {
        animator.SetTrigger("Attack");
        attackCooldown = 2f;
        
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange);
        foreach (var collider in hitColliders)
        {
            if (collider.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                    playerHealth.TakeDamage(attackDamage);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        animator.SetTrigger("Hit");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        animator.SetTrigger("Die");
        Destroy(gameObject, 3f);
    }
}
