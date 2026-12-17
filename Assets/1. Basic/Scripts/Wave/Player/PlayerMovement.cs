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

    private Rigidbody2D m_rb;

    private void Awake()
    {
        m_rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        transform.position += m_moveDir * m_moveSpeed * Time.deltaTime;
    }

    public void OnMove(InputAction.CallbackContext pContext)
    {
        m_moveDir = new Vector3(pContext.ReadValue<Vector2>().x, 0, 0);

        if (m_moveDir != Vector3.zero)
            m_lastMoveDir = m_moveDir;
    }

    public void OnJump(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed)
            return;

        m_rb.AddForce(Vector2.up * m_jumpSpeed, ForceMode2D.Impulse);
    }

    public void OnDash(InputAction.CallbackContext pContext)
    {
        if (!pContext.performed)
            return;
        transform.position += m_lastMoveDir * m_dashSpeed;
    }
}
