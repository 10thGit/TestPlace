using System.Collections;
using UnityEngine;


public class StateBase : MonoBehaviour
{
    private bool m_isStunned;
    private bool m_isInvincible;

    public bool IsStunned => m_isStunned;
    public bool IsInvincible => m_isInvincible;


    private void Awake()
    {
        m_isStunned = false;
        m_isInvincible = false;
    }

    public void SetStunned(bool pValue)
    {
        m_isStunned = pValue;
    }
    public void SetStunned(float pTime)
    {
        if (m_isStunned)
            return;

        StartCoroutine(StunTime(pTime));
    }
    private IEnumerator StunTime(float pTime)
    {
        m_isStunned = true;
        yield return new WaitForSeconds(pTime);
        m_isStunned = false;
    }
    public void SetInvincible(bool pValue)
    {
        m_isInvincible = pValue;
    }
    public void SetInvincible(float pTime)
    {
        if (m_isInvincible)
            return;

        StartCoroutine(InvincibleTime(pTime));
    }
    private IEnumerator InvincibleTime(float pTime)
    {
        m_isInvincible = true;
        yield return new WaitForSeconds(pTime);
        m_isInvincible = false;
    }
}
