using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneStart : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text recordText; 

    public void Start()
    {
        startButton.onClick.AddListener(StartGame);
        
        int recorde = PlayerPrefs.GetInt("HighScore0", 0);
        recordText.text = "Recorde: " + recorde;

    }

    public void StartGame()
    {
        SceneManager.LoadScene("MainGame");
    }
}

// usar playerPref para salvar os pontos no ranks