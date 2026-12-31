using Runner;
using TMPro;
using UnityEngine;

public class CollissionManager : MonoBehaviour
{
    [SerializeField] private GameObject WinPanel;
    [SerializeField] private TMP_Text winscoretext;
    private RunSession session;
    private ScoreManager score;
    private HealthManager health;
    private DynamicJoystick joystick;

    public void Bind(RunSession run, ScoreManager scoreView, HealthManager healthView, DynamicJoystick controls)
    {
        session = run;
        score = scoreView;
        health = healthView;
        joystick = controls;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (session == null || !other.gameObject.activeInHierarchy || !session.TryApply(other.tag)) return;

        if (session.Phase != RunPhase.Won)
        {
            other.gameObject.SetActive(false);
            Destroy(other.gameObject);
        }

        if (score.score != session.Score) score.Show(session.Score);
        health.health = session.Health;
        if (session.Running) return;

        health.SetRunning(false);
        joystick.ResetInput();
        score.Hide();
        if (session.Phase == RunPhase.Won)
        {
            winscoretext.text = session.Score.ToString();
            WinPanel.SetActive(true);
        }
        else health.ShowLoss(session.Score);
    }
}
