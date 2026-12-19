using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    private Vector3 m_moveDir = Vector3.zero;

    private Player m_player;
    private Rigidbody2D m_rb;


    private void Awake()
    {
        m_player = GetComponent<Player>();
        m_rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!m_player.State.CanMove || m_player.State.IsStunned)
            return;

        transform.position += m_moveDir * m_player.Data.MoveSpeed * Time.deltaTime;
        float rotate = m_player.State.Direction == Vector3.right ? 0 : 180;
        transform.rotation = Quaternion.Euler(0, rotate, 0);
    }

    public void OnMove(InputAction.CallbackContext pContext)
    {
        m_moveDir = new Vector3(pContext.ReadValue<Vector2>().x, 0, 0);

        if (m_moveDir != Vector3.zero)
            m_player.State.SetDirection(m_moveDir);
    }

    public void OnJump(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_player.State.CanJump || m_player.State.IsStunned)
            return;

        m_player.State.SetCanJump(false);
        m_rb.AddForce(Vector2.up * m_player.Data.JumpSpeed, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D pCollision)
    {
        if(pCollision.transform.CompareTag("Ground") || pCollision.transform.CompareTag("Enemy"))
        {
            if (m_player.State.CanJump == false)
            {
                m_player.State.SetCanJump(true);
            }
        }
    }

    public void OnDash(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_player.State.CanDash || m_player.State.IsStunned)
            return;

        m_player.State.SetCanDash(false);
        m_player.State.SetInvincible(true);
        StartCoroutine(Dash());
    }

    private IEnumerator Dash()
    {
        transform.position += m_player.State.Direction * m_player.Data.DashSpeed;

        yield return new WaitForSeconds(0.1f);
        m_player.State.SetInvincible(false);

        yield return new WaitForSeconds(0.4f);
        m_player.State.SetCanDash(true);
    }
}
