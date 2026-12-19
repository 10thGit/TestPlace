using UnityEngine;


public class EnemyCanvas : MonoBehaviour
{
    private Enemy m_enemy;


    private void Awake()
    {
        m_enemy = GetComponentInParent<Enemy>();
    }

    void Update()
    {
        float rotate = m_enemy.State.Direction == Vector3.right ? 0 : 180;
        transform.localRotation = Quaternion.Euler(0, rotate, 0);
    }
}
