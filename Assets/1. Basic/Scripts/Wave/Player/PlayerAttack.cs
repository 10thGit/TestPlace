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

    private PlayerState m_state;
    private SpriteRenderer m_sprite;
    private Vector3 m_origianlPos;
    private Vector3 m_origianlAngle;


    private void Awake()
    {
        m_state = GetComponent<PlayerState>();
        m_sprite = m_weapon.GetComponent<SpriteRenderer>();
        m_origianlPos = m_weapon.transform.localPosition;
        m_origianlAngle = m_weapon.transform.localEulerAngles;
        m_trail.emitting = false;
    }

    public void OnAttack(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_state.CanAttack || m_state.IsStunned)
            return;

        m_state.SetCanMove(false);
        m_state.SetCanAttack(false);
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        m_weapon.transform.localPosition = m_attackPos;
        m_sprite.sortingOrder = 2;

        yield return null;

        m_trail.emitting = true;
        float elapsed = 0f;

        transform.position += m_state.Direction * 0.5f;

        var hits = Physics.OverlapBox(
            new Vector3(
                transform.position.x + 3 * m_state.Direction.x,
                transform.position.y,
                transform.position.z
            ),
            new Vector2(6, 6),
            Quaternion.identity
        );

        foreach (var hit in hits)
        {
            if (hit.tag == "Enemy")
            {
                //hit.GetComponent<EnemyBase>().TakeDamage(m_player.PlayerData.AttackDamage * m_player.DamageMultiply);
                //Time.timeScale = 0;
                //yield return new WaitForSecondsRealtime(0.025f);
                //Time.timeScale = 1;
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
        m_state.SetCanMove(true);
        m_state.SetCanAttack(true);
    }
}
