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
    public void SetStunned(int pTime)
    {
        StartCoroutine(StunTime(pTime));
    }
    private IEnumerator StunTime(int pTime)
    {
        m_isStunned = true;
        yield return new WaitForSeconds(pTime);
        m_isStunned = false;
    }
    public void SetInvincible(bool pValue)
    {
        m_isInvincible = pValue;
    }
}
