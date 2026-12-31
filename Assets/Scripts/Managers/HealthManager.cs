using TMPro;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [Min(1)] public int health;
    [SerializeField] private GameObject LosePanel;
    [SerializeField] private TMP_Text LoseScoreText;
    [SerializeField] private Animator Animator;

    public void SetRunning(bool running) => Animator.SetBool("Run", running);

    public void ShowLoss(int score)
    {
        LoseScoreText.text = "Skor: " + score;
        LosePanel.SetActive(true);
    }
}
