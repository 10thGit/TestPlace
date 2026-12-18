using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField][Range(0, 10)] private float m_moveSpeed = 5;
    [SerializeField][Range(0, 3)] private float m_dashSpeed = 3;
    [SerializeField][Range(0, 10)] private float m_jumpSpeed = 10;
    private Vector3 m_moveDir = Vector3.zero;
    private Vector3 m_lastMoveDir = Vector3.zero;

    private PlayerState m_state;
    private Rigidbody2D m_rb;


    private void Awake()
    {
        m_state = GetComponent<PlayerState>();
        m_rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!m_state.CanMove)
            return;

        transform.position += m_moveDir * m_moveSpeed * Time.deltaTime;
        float rotate = m_lastMoveDir == Vector3.right ? 0 : 180;
        transform.rotation = Quaternion.Euler(0, rotate, 0);
    }

    public void OnMove(InputAction.CallbackContext pContext)
    {
        m_moveDir = new Vector3(pContext.ReadValue<Vector2>().x, 0, 0);

        if (m_moveDir != Vector3.zero)
            m_lastMoveDir = m_moveDir;
    }

    public void OnJump(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_state.CanJump)
            return;

        m_state.SetCanJump(false);
        m_rb.AddForce(Vector2.up * m_jumpSpeed, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D pCollision)
    {
        if(pCollision.transform.CompareTag("Ground") && m_state.CanJump == false)
        {
            m_state.SetCanJump(true);
        }
    }

    public void OnDash(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed || !m_state.CanDash)
            return;

        m_state.SetCanDash(false);
        m_state.SetInvincible(true);
        StartCoroutine(Dash());
    }

    private IEnumerator Dash()
    {
        transform.position += m_lastMoveDir * m_dashSpeed;

        yield return new WaitForSeconds(0.1f);
        m_state.SetInvincible(false);

        yield return new WaitForSeconds(0.4f);
        m_state.SetCanDash(true);
    }
}
