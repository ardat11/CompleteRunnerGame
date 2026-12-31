using Runner;
using TMPro;
using UnityEngine;

public class StartDelay : MonoBehaviour
{
    [SerializeField] private float startcounter;
    [SerializeField] private TMP_Text startcounterText;
    [SerializeField] private Transform player;
    [SerializeField] private DynamicJoystick joystick;
    private RunSession session;
    private HealthManager health;
    private int lastNumber = -1;

    private void Awake()
    {
        health = player.GetComponent<HealthManager>();
        var score = GetComponent<ScoreManager>();
        var weapon = player.GetComponent<CreateBullet>();
        session = new RunSession(health.health, score.score, weapon.firerate);
        player.GetComponent<PlayerMovement>().Bind(session, joystick);
        player.GetComponentInChildren<CollissionManager>().Bind(session, score, health, joystick);
        score.Show(session.Score);
    }

    public void Begin() => session.Begin(startcounter);

    private void Update()
    {
        if (session.Phase != RunPhase.Countdown) return;
        session.Advance(Time.deltaTime);
        if (session.Running)
        {
            startcounterText.text = "";
            health.SetRunning(true);
            return;
        }

        int number = Mathf.Max(0, Mathf.CeilToInt(session.SecondsLeft));
        if (number == lastNumber) return;
        lastNumber = number;
        startcounterText.text = number == 0 ? "Start!" : number.ToString();
    }
}
