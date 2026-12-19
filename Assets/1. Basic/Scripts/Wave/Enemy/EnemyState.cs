using UnityEngine;


public class EnemyState : StateBase
{
    private bool m_canMove;
    private bool m_canAttack;

    private Vector3 m_dir;

    public bool CanMove => m_canMove;
    public bool CanAttack => m_canAttack;

    public Vector3 Direction => m_dir;

    public void Init()
    {
        SetCanMove(true);
        SetCanAttack(true);
        SetDirection(Vector3.right);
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
