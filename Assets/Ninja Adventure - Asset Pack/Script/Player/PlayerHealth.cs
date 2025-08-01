using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 4;
    private int currentHealth;

    public float invincibilityDuration = 1f;
    private bool isInvincible = false;

    [SerializeField] private Image healthBarImage;

    private List<SpriteRenderer> spriteRenderers;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true).ToList();
    }

    public void TakeDamage(int amount)
    {
        if (isInvincible) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Time.timeScale = 0;
            FindObjectOfType<DeathUI>().Show(GameManager.instance.score);
        }

        StartCoroutine(Invincibility());
    }


    private void UpdateHealthBar()
    {
        if (healthBarImage != null)
            healthBarImage.fillAmount = (float)currentHealth / maxHealth;
    }

    public void AdicionarVida(int quantidade)
    {
        currentHealth += quantidade;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }


    private System.Collections.IEnumerator Invincibility()
    {
        isInvincible = true;


        foreach (var sr in spriteRenderers)
        {
            sr.color = new Color(1f, 1f, 1f, 0.5f);
        }

        yield return new WaitForSeconds(invincibilityDuration);

        foreach (var sr in spriteRenderers)
        {
            sr.color = Color.white;
        }

        isInvincible = false;
    }
}