using UnityEngine;


public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float m_moveSpeed;

    private EnemyState m_state;
    private Rigidbody2D m_rb;

    private Transform m_playerTransform;


    private void Awake()
    {
        m_state = GetComponent<EnemyState>();
        m_rb = GetComponent<Rigidbody2D>();
        m_playerTransform = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        if (!m_state.CanMove || m_state.IsStunned)
            return;

        m_state.SetDirection(new Vector2(m_playerTransform.position.x - m_rb.position.x, 0).normalized);
        m_rb.linearVelocity = new Vector2(m_state.Direction.x * m_moveSpeed, m_rb.linearVelocity.y);

        float rotate = m_state.Direction == Vector3.right ? 0 : 180;
        transform.rotation = Quaternion.Euler(0, rotate, 0);
    }
}
