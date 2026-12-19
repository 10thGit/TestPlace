using UnityEngine;
using UnityEngine.UI;


public class ObjectHealth : MonoBehaviour
{
    [SerializeField] private Slider m_healthSlider;
    private StateBase m_state;

    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;


    private void Awake()
    {
        m_state = GetComponent<StateBase>();
    }


    public void SetMaxHealth(float pMaxHP)
    {
        MaxHealth = pMaxHP;
        CurrentHealth = MaxHealth;
        m_healthSlider.value = CurrentHealth / MaxHealth;
    }

    public void TakeDamage(float pDamage)
    {
        if (IsDead || pDamage <= 0 || m_state.IsInvincible)
            return;

        CurrentHealth -= pDamage;
        m_healthSlider.value = CurrentHealth / MaxHealth;

        if(IsDead)
            gameObject.SetActive(false);
    }
}
