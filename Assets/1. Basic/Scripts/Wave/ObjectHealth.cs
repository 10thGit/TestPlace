using UnityEngine;
using UnityEngine.UI;

public class ObjectHealth : MonoBehaviour
{
    [SerializeField] private Slider m_healthSlider;

    public float MaxHP { get; private set; }
    public float CurrentHP { get; private set; }
    public bool IsDead => CurrentHP <= 0;


    private void Awake()
    {
        
    }


    public void SetMaxHP(float pMaxHP)
    {
        MaxHP = pMaxHP;
        CurrentHP = MaxHP;
    }

    public void TakeDamage(float pDamage)
    {
        if (IsDead || pDamage <= 0)
            return;

        CurrentHP -= pDamage;
        m_healthSlider.value = CurrentHP / MaxHP;
    }
}
