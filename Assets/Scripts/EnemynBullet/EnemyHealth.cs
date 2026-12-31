using TMPro;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int health;
    [SerializeField] private TMP_Text healthtext;

    private void Start() => healthtext.text = health.ToString();

    private void OnTriggerEnter(Collider other)
    {
        if (health <= 0 || !other.CompareTag("OurBullet")) return;
        if (!other.TryGetComponent<Bullet>(out var shot) || !shot.TryConsume()) return;

        health--;
        healthtext.text = health.ToString();
        if (health == 0)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
