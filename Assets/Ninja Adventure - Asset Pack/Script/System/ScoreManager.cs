using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static void SaveScore(int newScore, string playerName)
    {
        int[] scores = new int[6];
        string[] names = new string[6];

        for (int i = 0; i < 5; i++)
        {
            scores[i] = PlayerPrefs.GetInt("HighScore" + i, 0);
            names[i] = PlayerPrefs.GetString("HighScoreName" + i, "---");
        }

        scores[5] = newScore;
        names[5] = playerName;

       
        for (int i = 0; i < scores.Length - 1; i++)
        {
            for (int j = i + 1; j < scores.Length; j++)
            {
                if (scores[j] > scores[i])
                {
                    (scores[i], scores[j]) = (scores[j], scores[i]);
                    (names[i], names[j]) = (names[j], names[i]);
                }
            }
        }

        for (int i = 0; i < 5; i++)
        {
            PlayerPrefs.SetInt("HighScore" + i, scores[i]);
            PlayerPrefs.SetString("HighScoreName" + i, names[i]);
        }

        PlayerPrefs.Save();
    }
}