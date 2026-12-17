using UnityEngine;


public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform m_player;

    [SerializeField] private float m_minX;
    [SerializeField] private float m_maxX;

    void LateUpdate()
    {
        transform.position = new Vector3(
            Mathf.Lerp(transform.position.x, m_player.position.x, 5f * Time.deltaTime),
            transform.position.y,
            transform.position.z
        );

        if (transform.position.x >= m_maxX)
        {
            transform.position = new Vector3(
                m_maxX,
                transform.position.y,
                transform.position.z
            );
        }
        if (transform.position.x <= m_minX)
        {
            transform.position = new Vector3(
                m_minX,
                transform.position.y,
                transform.position.z
            );
        }
    }
}
