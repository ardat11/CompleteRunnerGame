using Runner;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float bulletspeed;
    [SerializeField, Min(0.1f)] private float lifetime = 6f;
    private RunSession session;

    public static void Fire(GameObject prefab, Vector3 origin, float angle, RunSession run)
    {
        var shot = Instantiate(prefab, origin + Vector3.up, Quaternion.Euler(angle, 0, 0));
        var projectile = shot.GetComponent<Bullet>();
        projectile.session = run;
        Destroy(shot, projectile.lifetime);
    }

    public bool TryConsume()
    {
        if (!gameObject.activeInHierarchy || session == null || !session.Running) return false;
        gameObject.SetActive(false);
        Destroy(gameObject);
        return true;
    }

    private void FixedUpdate()
    {
        if (session == null || !session.Running)
        {
            Destroy(gameObject);
            return;
        }
        transform.Translate(0, bulletspeed * Time.fixedDeltaTime, 0);
    }
}
