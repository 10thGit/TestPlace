using UnityEngine;


public class PlayerState : MonoBehaviour
{
    private bool canMove;
    private bool canJump;
    private bool canDash;
    private bool canAttack;
    private bool canSkill;

    private bool isStunned;
    private bool isInvincible;

    public bool CanMove => canMove;
    public bool CanJump => canJump;
    public bool CanDash => canDash;
    public bool CanAttack => canAttack;
    public bool CanSkill => canSkill;

    public bool IsStunned => isStunned;
    public bool IsInvincible => isInvincible;


    private void Awake()
    {
        canMove = true;
        canJump = true;
        canDash = true;
        canAttack = true;
        canSkill = true;

        isStunned = false;
        isInvincible = false;
    }

    public void SetCanMove(bool pValue)
    {
        canMove = pValue;
    }
    public void SetCanJump(bool pValue)
    {
        canJump = pValue;
    }
    public void SetCanDash(bool pValue)
    {
        canDash = pValue;
    }
    public void SetCanAttack(bool pValue)
    {
        canAttack = pValue;
    }
    public void SetCanSkill(bool pValue)
    {
        canSkill = pValue;
    }

    public void SetStunned(bool pValue)
    {
        isStunned = pValue;
    }
    public void SetInvincible(bool pValue)
    {
        isInvincible = pValue;
    }
}
