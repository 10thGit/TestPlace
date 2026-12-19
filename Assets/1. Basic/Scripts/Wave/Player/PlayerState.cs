using UnityEngine;


public class PlayerState : StateBase
{
    [SerializeField] private PlayerData m_playerData;

    private bool m_canMove;
    private bool m_canJump;
    private bool m_canDash;
    private bool m_canAttack;
    private bool m_canSkill;

    private Vector3 m_dir;

    public PlayerData Data => m_playerData;

    public bool CanMove => m_canMove;
    public bool CanJump => m_canJump;
    public bool CanDash => m_canDash;
    public bool CanAttack => m_canAttack;
    public bool CanSkill => m_canSkill;

    public Vector3 Direction => m_dir;


    private void Awake()
    {
        m_canMove = true;
        m_canJump = true;
        m_canDash = true;
        m_canAttack = true;
        m_canSkill = true;

        m_dir = Vector3.right;
    }

    public void SetCanMove(bool pValue)
    {
        m_canMove = pValue;
    }
    public void SetCanJump(bool pValue)
    {
        m_canJump = pValue;
    }
    public void SetCanDash(bool pValue)
    {
        m_canDash = pValue;
    }
    public void SetCanAttack(bool pValue)
    {
        m_canAttack = pValue;
    }
    public void SetCanSkill(bool pValue)
    {
        m_canSkill = pValue;
    }

    public void SetDirection(Vector3 pValue)
    {
        m_dir = pValue;
    }
}
