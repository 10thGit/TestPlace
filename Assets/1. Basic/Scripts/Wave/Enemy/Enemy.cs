using UnityEngine;


public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData m_data;
    private EnemyState m_state;
    private ObjectHealth m_health;

    public EnemyData Data => m_data;
    public EnemyState State => m_state;
    public ObjectHealth Health => m_health;


    private void Awake()
    {
        m_state = GetComponent<EnemyState>();
        m_health = GetComponent<ObjectHealth>();
    }

    public void Init()
    {
        m_state.Init();
        m_health.SetMaxHealth(m_data.MaxHealth);
    }
}
