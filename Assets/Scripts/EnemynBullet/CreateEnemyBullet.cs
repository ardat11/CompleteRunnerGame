using Runner;
using UnityEngine;

public class CreateEnemyBullet : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform Player;
    [SerializeField] private float limit = 40;
    private readonly ShotClock clock = new ShotClock();
    private PlayerMovement target;

    private void Awake()
    {
        if (Player != null) target = Player.GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (target == null || target.Session == null || !target.Session.Running) return;
        if (!RunnerRules.InRange(transform.position.z - Player.position.z, limit)) return;
        if (clock.Tick(Time.deltaTime, 1f))
            Bullet.Fire(bullet, transform.position, -90f, target.Session);
    }
}
