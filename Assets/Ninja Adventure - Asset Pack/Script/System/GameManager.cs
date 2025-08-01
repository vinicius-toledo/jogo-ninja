using UnityEngine;
using System;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;

    public static Action OnEnemyKilled;

    private void Awake()
    {
        if (instance == null)
            {
            instance = this;
            }
        else{
            Destroy(gameObject);
        }
      
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        OnEnemyKilled += AddScore;
    }

    private void OnDisable()
    {
        OnEnemyKilled -= AddScore;
    }

    void AddScore()
    {
        score += 1;
        AtualizarPontuacaoUI();
    }
    
    // Método que permite adicionar pontos extras (como no caso do DropPontoExtra)
    public void AdicionarPontos(int pontosExtras)
    {
        score += pontosExtras;
        AtualizarPontuacaoUI();
    }
    
    

    // Atualiza a UI com a pontuação atual
    void AtualizarPontuacaoUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // Salvar a pontuação mais alta usando PlayerPrefs
    public void SaveHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }
    }

   
    public int LoadHighScore()
    {
        return PlayerPrefs.GetInt("HighScore", 0);
    }
}
