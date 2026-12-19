using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerSkill : MonoBehaviour
{
    [SerializeField] private GameObject m_skillEffect;
    [SerializeField] private GameObject m_skillCard;

    private Player m_player;


    private void Awake()
    {
        m_player = GetComponent<Player>();
    }

    public void OnSkill(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_player.State.CanSkill || m_player.State.IsStunned)
            return;

        m_player.State.SetCanMove(false);
        m_player.State.SetCanDash(false);
        m_player.State.SetCanAttack(false);
        m_player.State.SetCanSkill(false);
        m_player.State.SetInvincible(true);
        StartCoroutine(Skill());
    }

    private IEnumerator Skill()
    {
        var hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(30, 20), 0);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                hit.GetComponent<Enemy>().State.SetStunned(m_player.Data.SkillStunTime);
            }
        }

        Fader.ScreenFadeIn();

        yield return new WaitForSeconds(0.75f);

        m_skillEffect.SetActive(true);
        m_skillEffect.GetComponent<ParticleSystem>().Play();

        yield return new WaitForSeconds(0.5f);

        StartCoroutine(AfterSkill());
        Fader.ScreenFadeOut();

        yield return new WaitForSeconds(0.1f);

        m_skillEffect.SetActive(false);
    }

    private IEnumerator AfterSkill()
    {
        var hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(30, 20), 0);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                hit.GetComponent<Enemy>().Health.TakeDamage(m_player.Data.SkillDamage);
            }
        }

        m_skillCard.SetActive(true);
        Fader.ObjectFadeOut(m_skillCard.GetComponent<SpriteRenderer>());

        yield return new WaitForSeconds(1f);

        m_skillCard.SetActive(false);
        m_player.State.SetCanMove(true);
        m_player.State.SetCanDash(true);
        m_player.State.SetCanAttack(true);
        m_player.State.SetInvincible(false);

        yield return new WaitForSeconds(m_player.Data.SkillCoolTime);

        m_player.State.SetCanSkill(true);
    }
}
