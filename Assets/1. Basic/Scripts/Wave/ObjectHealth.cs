using UnityEngine;
using UnityEngine.UI;


public class ObjectHealth : MonoBehaviour
{
    [SerializeField] private Slider m_healthSlider;
    private StateBase m_state;

    public float MaxHP { get; private set; }
    public float CurrentHP { get; private set; }
    public bool IsDead => CurrentHP <= 0;


    private void Awake()
    {
        m_state = GetComponent<StateBase>();
    }


    public void SetMaxHP(float pMaxHP)
    {
        MaxHP = pMaxHP;
        CurrentHP = MaxHP;
    }

    public void TakeDamage(float pDamage)
    {
        if (IsDead || pDamage <= 0 || m_state.IsInvincible)
            return;

        CurrentHP -= pDamage;
        m_healthSlider.value = CurrentHP / MaxHP;
    }
}
