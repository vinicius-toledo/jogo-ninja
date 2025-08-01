using UnityEngine;

public class DropPontoExtra : DropItem
{
    public int pontosExtras = 5;

    public override void Coletar()
    {
        GameManager.instance.AdicionarPontos(pontosExtras);
        Destroy(gameObject);
    }
}