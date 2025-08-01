using UnityEngine;

public class TenguVisual : MonoBehaviour
{
    public GameObject BodyFront;
    public GameObject BodyBack;
    public GameObject BodyLeft;
    public GameObject BodyRight;
    
    public void AtualizarVisual(Vector2 direcao)
    {
        BodyFront.SetActive(false);
        BodyBack.SetActive(false);
        BodyLeft.SetActive(false);
        BodyRight.SetActive(false);

        if (direcao == Vector2.zero)
        {
            BodyFront.SetActive(true); // parado = olhando para baixo
        }
        else if (Mathf.Abs(direcao.x) > Mathf.Abs(direcao.y))
        {
            if (direcao.x > 0)
                BodyRight.SetActive(true);
            else
                BodyLeft.SetActive(true);
        }
        else
        {
            if (direcao.y > 0)
                BodyBack.SetActive(true);
            else
                BodyFront.SetActive(true);
        }
    }

}