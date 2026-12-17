using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField][Range(0, 10)] private float m_moveSpeed = 5;
    private Vector3 m_moveDir = Vector3.zero;


    void Update()
    {
        transform.position += m_moveDir * m_moveSpeed * Time.deltaTime;
    }

    public void OnMove(InputAction.CallbackContext pContext)
    {
        if (pContext.started) return;

        m_moveDir = pContext.ReadValue<Vector2>();
    }
}
