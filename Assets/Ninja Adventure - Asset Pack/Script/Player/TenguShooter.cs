using UnityEngine;
using UnityEngine.InputSystem;

public class TenguShooter : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootForce = 10f;
    
    public void Shoot()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 mousePos = Mouse.current.position.ReadValue();
                mousePos = Camera.main.ScreenToWorldPoint(mousePos);
                Vector2 direction = (mousePos - (Vector2)firePoint.position).normalized;

                rb.linearVelocity = direction * shootForce;

                // ROTACIONA O PROJÉTIL PARA A DIREÇÃO
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                proj.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }

}