using UnityEngine;
using UnityEngine.InputSystem;

public class PowerUp : MonoBehaviour
{
    public GameObject projectilePrefab; // prefab da bomba
    public int numberOfProjectiles = 8; // quantidade de bombas (linhas)
    public float projectileForce = 5f;
    public float cooldownTime = 5f;

    private float currentCooldownTime = 0f;
    private bool canUsePower = true;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && canUsePower)
        {
            ActivatePower();
            StartCooldown();
        }

        if (!canUsePower)
        {
            
            currentCooldownTime -= Time.deltaTime;
            if (currentCooldownTime <= 0f)
            {
                canUsePower = true;
            }
        }
    }

    void ActivatePower()
    {
        Debug.Log("Poder Ativado!");

        float angleStep = 360f / numberOfProjectiles;
        float angle = 0f;

        for (int i = 0; i < numberOfProjectiles; i++)
        {
            // Direção com base no ângulo atual
            float projectileDirX = Mathf.Cos(angle * Mathf.Deg2Rad);
            float projectileDirY = Mathf.Sin(angle * Mathf.Deg2Rad);
            Vector2 dir = new Vector2(projectileDirX, projectileDirY).normalized;

            // Instancia a bomba
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.tag = "PowerProjectile"; 

            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = dir * projectileForce;
            }


            angle += angleStep;
        }
    }

    void StartCooldown()
    {
        canUsePower = false;
        currentCooldownTime = cooldownTime;
    }
}