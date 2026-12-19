using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private TrailRenderer m_trail;
    [SerializeField] private GameObject m_weapon;
    [SerializeField] private Vector3 m_attackPos;

    [SerializeField] private float m_swingStartAngle;
    [SerializeField] private float m_swingEndAngle;
    [SerializeField] private float m_swingSpeed ;

    private Player m_player;
    private SpriteRenderer m_sprite;
    private Vector3 m_origianlPos;
    private Vector3 m_origianlAngle;


    private void Awake()
    {
        m_player = GetComponent<Player>();
        m_sprite = m_weapon.GetComponent<SpriteRenderer>();
        m_origianlPos = m_weapon.transform.localPosition;
        m_origianlAngle = m_weapon.transform.localEulerAngles;
        m_trail.emitting = false;
    }

    public void OnAttack(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_player.State.CanAttack || m_player.State.IsStunned)
            return;

        m_player.State.SetCanMove(false);
        m_player.State.SetCanAttack(false);
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        m_weapon.transform.localPosition = m_attackPos;
        m_sprite.sortingOrder = 2;

        yield return null;

        m_trail.emitting = true;
        float elapsed = 0f;

        transform.position += m_player.State.Direction * 0.5f;

        var hits = Physics2D.OverlapBoxAll(
            new Vector3(
                transform.position.x + 3 * m_player.State.Direction.x,
                transform.position.y,
                transform.position.z
            ),
            new Vector2(6, 6),
            0
        );

        foreach (var hit in hits)
        {
            Debug.Log("Hit: ", hit);
            if (hit.CompareTag("Enemy"))
            {
                Debug.Log("EnemyHit: ", hit);
                hit.GetComponent<Enemy>().Health.TakeDamage(m_player.Data.AttackDamage);
            }
        }

        while (elapsed < m_swingSpeed)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / m_swingSpeed;
            float angle = Mathf.LerpAngle(m_swingStartAngle, m_swingEndAngle, t);

            m_weapon.transform.localRotation = Quaternion.Euler(0, 0, angle);

            yield return null;
        }

        m_trail.emitting = false;
        m_weapon.transform.localRotation = Quaternion.Euler(0, 0, m_swingEndAngle);

        yield return new WaitForSeconds(0.1f);

        m_sprite.sortingOrder = 0;
        m_weapon.transform.localPosition = m_origianlPos;
        m_weapon.transform.localEulerAngles = m_origianlAngle;
        m_player.State.SetCanMove(true);

        yield return new WaitForSeconds(m_player.Data.AttackCoolTime - 0.1f);

        m_player.State.SetCanAttack(true);
    }
}
