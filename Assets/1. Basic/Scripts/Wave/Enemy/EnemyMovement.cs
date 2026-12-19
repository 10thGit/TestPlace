using UnityEngine;


public class EnemyMovement : MonoBehaviour
{
    private Enemy m_enemy;
    private Rigidbody2D m_rb;

    private Transform m_playerTransform;


    private void Awake()
    {
        m_enemy = GetComponent<Enemy>();
        m_rb = GetComponent<Rigidbody2D>();
        m_playerTransform = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        if (!m_enemy.State.CanMove || m_enemy.State.IsStunned)
            return;

        m_enemy.State.SetDirection(new Vector2(m_playerTransform.position.x - m_rb.position.x, 0).normalized);
        m_rb.linearVelocity = new Vector2(m_enemy.State.Direction.x * m_enemy.Data.MoveSpeed, m_rb.linearVelocity.y);

        float rotate = m_enemy.State.Direction == Vector3.right ? 0 : 180;
        transform.rotation = Quaternion.Euler(0, rotate, 0);
    }
}
