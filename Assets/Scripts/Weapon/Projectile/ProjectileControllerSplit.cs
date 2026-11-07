using UnityEngine;


public class ProjectileControllerSplit : ProjectileController
{
    [Header("Split")]
    [SerializeField] private int m_splitCount = 2;
    [SerializeField] private float m_splitAngle = 50f;
    [SerializeField] private int m_maxGeneration = 1;


    protected override void OnCollisionEnter2D(Collision2D pCollision)
    {
        if (!pCollision.gameObject.CompareTag("Enemy")) return;
        if (generation < m_maxGeneration)
        {
            Split();
        }

        ReturnToPool();
    }

    private void Split()
    {
        if (ownerPool == null) return;
        if (m_splitCount <= 0) return;
        if (m_splitCount == 1)
        {
            ownerPool.Fire(transform.position, moveDirection, generation + 1);
            return;
        }

        float startAngle = -m_splitAngle * 0.5f;
        float angleStep = m_splitAngle / (m_splitCount - 1);

        for (int i = 0; i < m_splitCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Vector3 splitDirection = Quaternion.Euler(0f, 0f, angle) * moveDirection;

            ownerPool.Fire(transform.position, splitDirection, generation + 1);
        }
    }
}