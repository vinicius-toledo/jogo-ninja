using UnityEngine;
using UnityEngine.InputSystem;

public class TenguMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 moveInput;

    private Rigidbody2D rb;
    private PlayerControls controls;
    
    [Header("Tiro")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    
    private TenguShooter shooter;

    void Awake()
    {
        controls = new PlayerControls();
        
        controls.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;
        
        shooter = GetComponent<TenguShooter>();
        controls.Gameplay.Shoot.performed += ctx => shooter.Shoot();

    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
        
        GetComponent<TenguVisual>()?.AtualizarVisual(moveInput); //chamar uma vez só, tomar cuidado
    }
}