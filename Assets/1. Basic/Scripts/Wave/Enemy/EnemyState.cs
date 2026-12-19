using UnityEngine;


public class EnemyState : StateBase
{
    [SerializeField] private EnemyData m_enemyData;

    private bool m_canMove;
    private bool m_canAttack;

    private Vector3 m_dir;

    public EnemyData Data => m_enemyData;

    public bool CanMove => m_canMove;
    public bool CanAttack => m_canAttack;

    public Vector3 Direction => m_dir;


    private void Awake()
    {
        m_canMove = true;
        m_canAttack = true;

        m_dir = Vector3.right;
    }

    public void SetCanMove(bool pValue)
    {
        m_canMove = pValue;
    }

    public void SetCanAttack(bool pValue)
    {
        m_canAttack = pValue;
    }

    public void SetDirection(Vector3 pValue)
    {
        m_dir = pValue;
    }
}
