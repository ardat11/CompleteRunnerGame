using Runner;
using UnityEngine;

public class CreateBullet : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private bool onsight;
    [Min(0.05f)] public float firerate = 1;

    private readonly ShotClock clock = new ShotClock();
    private PlayerMovement player;

    private void Awake() => player = GetComponent<PlayerMovement>();

    private void Update()
    {
        var session = player.Session;
        if (!onsight || session == null || !session.Running) return;
        if (clock.Tick(Time.deltaTime, session.ShotInterval))
            Bullet.Fire(bullet, transform.position, 90f, session);
    }
}
