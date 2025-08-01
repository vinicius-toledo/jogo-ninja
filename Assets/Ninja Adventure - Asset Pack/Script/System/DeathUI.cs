using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeathUI : MonoBehaviour
{
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private TMP_InputField inputName;
    [SerializeField] private Button saveButton;

    private int finalScore;

    private void Start()
    {
        deathPanel.SetActive(false);
        saveButton.onClick.AddListener(SaveScore);
    }

    public void Show(int score)
    {
        finalScore = score;
        deathPanel.SetActive(true);
    }

    public void SaveScore()
    {
        string name = string.IsNullOrWhiteSpace(inputName.text) ? "Jogador" : inputName.text;
        ScoreManager.SaveScore(finalScore, name);

        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}