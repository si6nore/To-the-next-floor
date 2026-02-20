using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    [Header("HP UI")]
    public Image hpFill;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHP();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1f; // 혹시 멈춰있을까봐 초기화
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log("현재 체력: " + currentHealth);

        UpdateHP();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHP()
    {
        if (hpFill != null)
        {
            float ratio = (float)currentHealth / maxHealth;
            hpFill.fillAmount = ratio;
        }
    }

    void Die()
    {
        Debug.Log("플레이어 사망 → GAME OVER");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f; // 🔥 게임 멈춤
    }

    // 테스트용
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            TakeDamage(20);
        }
    }
}
