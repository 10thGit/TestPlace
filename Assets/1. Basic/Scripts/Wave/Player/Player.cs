using UnityEngine;


public class Player : MonoBehaviour
{
    [SerializeField] private PlayerData m_data;

    private PlayerState m_state;
    private ObjectHealth m_health;

    public PlayerData Data => m_data;
    public PlayerState State => m_state;
    public ObjectHealth Health => m_health;


    private void Awake()
    {
        m_state = GetComponent<PlayerState>();
        m_health = GetComponent<ObjectHealth>();
        m_health.SetMaxHealth(m_data.MaxHealth);
    }
}
