using UnityEngine;
using UnityEngine.UI;

public class Pontuacao : MonoBehaviour
{
    public Text pontuacao_, hiscoreTexto;
    public static Pontuacao instance;
    public int Score { get; private set; }
    public int Best { get; private set; }

    public void Initialize(int carriedScore)
    {
        instance = this;
        Score = carriedScore;
        Best = PlayerPrefs.GetInt("hiscore", 0);
        Refresh();
    }

    public void AddScore(int points)
    {
        Score += points;
        if (Score > Best)
        {
            Best = Score;
            PlayerPrefs.SetInt("hiscore", Best);
        }
        Refresh();
    }

    void Refresh()
    {
        pontuacao_.text = Score.ToString("D4");
        hiscoreTexto.text = Best.ToString("D4");
    }
}
