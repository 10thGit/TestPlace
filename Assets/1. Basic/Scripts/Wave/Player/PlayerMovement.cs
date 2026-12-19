using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    private Vector3 m_moveDir = Vector3.zero;

    private PlayerState m_state;
    private PlayerData m_data;
    private Rigidbody2D m_rb;


    private void Awake()
    {
        m_state = GetComponent<PlayerState>();
        m_data = GetComponent<PlayerData>();
        m_rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!m_state.CanMove || m_state.IsStunned)
            return;

        transform.position += m_moveDir * m_data.MoveSpeed * Time.deltaTime;
        float rotate = m_state.Direction == Vector3.right ? 0 : 180;
        transform.rotation = Quaternion.Euler(0, rotate, 0);
    }

    public void OnMove(InputAction.CallbackContext pContext)
    {
        m_moveDir = new Vector3(pContext.ReadValue<Vector2>().x, 0, 0);

        if (m_moveDir != Vector3.zero)
            m_state.SetDirection(m_moveDir);
    }

    public void OnJump(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_state.CanJump || m_state.IsStunned)
            return;

        m_state.SetCanJump(false);
        m_rb.AddForce(Vector2.up * m_data.JumpSpeed, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D pCollision)
    {
        if(pCollision.transform.CompareTag("Ground") || pCollision.transform.CompareTag("Enemy"))
        {
            if (m_state.CanJump == false)
            {
                m_state.SetCanJump(true);
            }
        }
    }

    public void OnDash(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_state.CanDash || m_state.IsStunned)
            return;

        m_state.SetCanDash(false);
        m_state.SetInvincible(true);
        StartCoroutine(Dash());
    }

    private IEnumerator Dash()
    {
        transform.position += m_state.Direction * m_data.DashSpeed;

        yield return new WaitForSeconds(0.1f);
        m_state.SetInvincible(false);

        yield return new WaitForSeconds(0.4f);
        m_state.SetCanDash(true);
    }
}
