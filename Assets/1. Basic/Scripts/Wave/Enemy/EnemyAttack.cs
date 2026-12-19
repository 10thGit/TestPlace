using System.Collections;
using UnityEngine;


public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject m_weapon;
    [SerializeField] private Vector2 targetPosition;

    [SerializeField] private float m_lungeSpeed;

    private Enemy m_enemy;
    private SpriteRenderer m_sprite;
    private Vector3 m_origianlPos;


    private void Awake()
    {
        m_enemy = GetComponent<Enemy>();
        m_sprite = m_weapon.GetComponent<SpriteRenderer>();
        m_origianlPos = m_weapon.transform.localPosition;
    }

    private void Update()
    {
        if (!m_enemy.State.CanAttack || m_enemy.State.IsStunned)
            return;

        m_enemy.State.SetCanMove(false);
        m_enemy.State.SetCanAttack(false);
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        transform.position += m_enemy.State.Direction * 0.5f;

        var hits = Physics2D.OverlapBoxAll(
            new Vector3(
                transform.position.x + 3 * m_enemy.State.Direction.x,
                transform.position.y - 0.25f,
                transform.position.z
            ),
            new Vector2(4, 1),
            0
        );

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                hit.GetComponent<Player>().Health.TakeDamage(m_enemy.Data.AttackDamage);
            }
        }

        while (Vector2.Distance(m_weapon.transform.localPosition, targetPosition) > 0.01f)
        {
            m_weapon.transform.localPosition = Vector2.MoveTowards(
                m_weapon.transform.localPosition,
                targetPosition,
                m_lungeSpeed * Time.deltaTime
            );

            yield return null;
        }

        while (Vector2.Distance(m_weapon.transform.localPosition, m_origianlPos) > 0.01f)
        {
            m_weapon.transform.localPosition = Vector2.MoveTowards(
                m_weapon.transform.localPosition,
                m_origianlPos,
                m_lungeSpeed * Time.deltaTime
            );

            yield return null;
        }

        m_weapon.transform.localPosition = m_origianlPos;
        m_enemy.State.SetCanMove(true);

        yield return new WaitForSeconds(m_enemy.Data.AttackCoolTime);

        m_enemy.State.SetCanAttack(true);
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.green;

    //    Vector3 boxPosition = new Vector3(
    //        transform.position.x + 3 * m_enemy.State.Direction.x,
    //        transform.position.y - 0.25f,
    //        transform.position.z
    //    );

    //    Vector2 boxSize = new Vector2(4, 1);

    //    Gizmos.DrawWireCube(boxPosition, boxSize);
    //}
}
