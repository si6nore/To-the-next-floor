using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class MonsterHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    private Vector3 spawnPosition;
    private Rigidbody rb;
    private NavMeshAgent agent;
    private Collider col;

    private void Start()
    {
        currentHealth = maxHealth;
        spawnPosition = transform.position;

        rb = GetComponent<Rigidbody>();
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        col = GetComponent<Collider>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        // NavMesh 비활성화
        if (agent != null) agent.enabled = false;

        // 충돌 끄기
        if (col != null) col.enabled = false;

        // 중력 켜기
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        // 10초 대기
        yield return new WaitForSeconds(10f);

        // 위치 복구
        transform.position = spawnPosition;

        // 상태 초기화
        currentHealth = maxHealth;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (col != null) col.enabled = true;
        if (agent != null) agent.enabled = true;
    }
}
