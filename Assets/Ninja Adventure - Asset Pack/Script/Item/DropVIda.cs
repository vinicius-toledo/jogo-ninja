using UnityEngine;

public class DropVida : DropItem
{
    public int vida = 1; 

    public override void Coletar()
    {
        PlayerHealth player = FindObjectOfType<PlayerHealth>();
        if (player != null)
        {
            player.AdicionarVida(vida);
        }

        Destroy(gameObject);
    }
}