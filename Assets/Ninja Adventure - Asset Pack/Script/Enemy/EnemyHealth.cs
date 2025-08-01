using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 4;
    public int currentHealth;

    [SerializeField] private Image healthBarImage;
    private Animator animator;
    private bool isDying = false;

    // Itens para drop
    [Header("Itens para Drop")]
    [SerializeField] private GameObject[] itensDropaveis; 
    [SerializeField] private float chanceDeDrop = 1f; 

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBarImage != null)
            healthBarImage.fillAmount = (float)currentHealth / maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDying) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            isDying = true;

            GameManager.OnEnemyKilled?.Invoke();

            if (animator != null)
            {
                animator.SetTrigger("Die");
                gameObject.GetComponent<EnemyMovement>().speed = 0f;
                DropItem();
                Destroy(gameObject, 1.5f);
            }
            else
            {
                DropItem();
                Destroy(gameObject);
            }
        }
    }

    void DropItem()
    {
        if (itensDropaveis.Length == 0) return;

        float rand = Random.value; // Entre 0.0 e 1.0

        if (rand <= 0.5f) // 50% de chance
        {
            int index = Random.Range(0, itensDropaveis.Length);
            GameObject itemPrefab = itensDropaveis[index];
            Vector3 dropPosition = transform.position + Vector3.up * 1f;

            GameObject item = Instantiate(itemPrefab, dropPosition, Quaternion.identity);
            Destroy(item, 3f);
        }
    }


}
