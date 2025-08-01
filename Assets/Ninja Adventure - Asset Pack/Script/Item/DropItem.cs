using UnityEngine;

public abstract class DropItem : MonoBehaviour
{
    public abstract void Coletar();
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            Coletar();
    }
}