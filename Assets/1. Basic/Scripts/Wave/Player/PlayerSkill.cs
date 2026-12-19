using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PlayerSkill : MonoBehaviour
{
    [SerializeField] private GameObject m_skillEffect;
    [SerializeField] private GameObject m_skillCard;

    private PlayerState m_state;


    private void Awake()
    {
        m_state = GetComponent<PlayerState>();
    }

    public void OnSkill(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_state.CanSkill || m_state.IsStunned)
            return;

        m_state.SetCanMove(false);
        m_state.SetCanDash(false);
        m_state.SetCanAttack(false);
        m_state.SetCanSkill(false);
        m_state.SetInvincible(true);
        StartCoroutine(Skill());
    }

    private IEnumerator Skill()
    {
        // Stun Enemy
        var hits = Physics.OverlapBox(
            transform.position,
            new Vector2(30, 20),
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
        // Attack Enemy
        var hits = Physics.OverlapBox(
            transform.position,
            new Vector2(30, 20),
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

        m_skillCard.SetActive(true);
        Fader.ObjectFadeOut(m_skillCard.GetComponent<SpriteRenderer>());

        yield return new WaitForSeconds(1f);

        m_skillCard.SetActive(false);
        m_state.SetCanMove(true);
        m_state.SetCanDash(true);
        m_state.SetCanAttack(true);
        m_state.SetCanSkill(true);
        m_state.SetInvincible(false);
    }
}
