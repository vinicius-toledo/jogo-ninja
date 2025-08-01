using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private EnemySpawner enemySpawner;

    public static GameTimer instance;

    private float tempoParaNovoRound = 5f; // tempo entre os rounds
    private float tempoAtual = 0f;
    private int roundAtual = 1;

    private void Start()
    {
        AtualizarTextoRound();
    }

    private void Update()
    {
        tempoAtual += Time.deltaTime;

        if (tempoAtual >= tempoParaNovoRound)
        {
            tempoAtual = 0f;
            roundAtual++;

            // Chama o spawner para aumentar os inimigos
            enemySpawner.AumentarQuantidadeDeInimigos();

            // Atualiza o texto de round na tela
            AtualizarTextoRound();
        }
    }

    private void AtualizarTextoRound()
    {
        roundText.text = $"Round: {roundAtual}";
    }
}