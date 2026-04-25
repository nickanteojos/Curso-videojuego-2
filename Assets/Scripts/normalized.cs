using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private Transform enemy;
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 1.5f;

    void Update()
    {
        if (enemy == null || player == null) return;

        Vector3 direction = (player.position - enemy.position).normalized;
        enemy.position += direction * speed * Time.deltaTime;
    }
}
