using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 0.2f;

    [Header("Fire Settings")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] fireballs;

    private Animator animator;
    private PlayerMovement playerMovement;
    private float cooldownTimer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        // Mouse HOLD = continuous fire
        if (Input.GetMouseButton(0) && cooldownTimer >= attackCooldown && playerMovement.canAttack())
        {
            Fire();
            cooldownTimer = 0f;
        }
    }

    private void Fire()
    {
        animator.SetTrigger("Attack");

        int index = FindFireball();
        if (index == -1) return; // agar koi free fireball hi nahi hai

        GameObject fireball = fireballs[index];

        fireball.transform.position = firePoint.position;
        fireball.SetActive(true);

        fireball
            .GetComponent<ProjectTile>()
            .SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private int FindFireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return -1; // IMPORTANT
    }
}
