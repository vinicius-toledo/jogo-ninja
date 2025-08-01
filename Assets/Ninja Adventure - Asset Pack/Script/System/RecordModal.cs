using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class RecordModal : MonoBehaviour
{
    [SerializeField] private GameObject panelRecord;
    [SerializeField] private TextMeshProUGUI scoreListText; 
    [SerializeField] private Button abrirRecordButton;
    [SerializeField] private Button fecharButton;

    private void Start()
    {
        panelRecord.SetActive(false);

        abrirRecordButton.onClick.AddListener(ShowModal);
        fecharButton.onClick.AddListener(() => panelRecord.SetActive(false));
    }

    void ShowModal()
    {
        panelRecord.SetActive(true);

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 5; i++)
        {
            int score = PlayerPrefs.GetInt("HighScore" + i, -1);
            string name = PlayerPrefs.GetString("HighScoreName" + i, "---");

            if (score != -1 && score > 0)
                sb.AppendLine($"{i + 1}º lugar: {name} - {score} pontos");
        }

        scoreListText.text = sb.ToString();
    }

}