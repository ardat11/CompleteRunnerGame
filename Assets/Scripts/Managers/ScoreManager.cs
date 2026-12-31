using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int score;
    [SerializeField] private TMP_Text scoretext;
    [SerializeField] private GameObject loweranim;
    [SerializeField] private GameObject scorePanel;

    public void Show(int value)
    {
        if (value < score) loweranim.SetActive(true);
        score = value;
        scoretext.text = value.ToString();
    }

    public void Hide() => scorePanel.SetActive(false);
}
