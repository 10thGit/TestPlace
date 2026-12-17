using UnityEngine;

public class ProjectileControllerHoming : ProjectileController
{
    [Header("Target")]
    [SerializeField] private float m_searchRange = 20f;
    [SerializeField] private LayerMask m_enemyLayer;

    [Header("Homing")]
    [SerializeField] private float m_maxTurnSpeed = 420f;
    [SerializeField] private float m_initialAngleRange = 90f;

    [Header("Curve")]
    [SerializeField] private float m_curveDuration = 1.2f;
    [SerializeField] private AnimationCurve m_speedCurve = AnimationCurve.EaseInOut(0f, 0.3f, 1f, 1f);
    [SerializeField] private AnimationCurve m_turnCurve = AnimationCurve.EaseInOut(0f, 0.1f, 1f, 1f);

    private Transform m_target;
    private float m_homingTime = 0f;

    private TrailRenderer m_trailRenderer;


    void Awake()
    {
        if (m_trailRenderer == null)
        {
            m_trailRenderer = GetComponent<TrailRenderer>();
        }
    }

    public override void Fire(Vector3 pFirePosition, Vector3 pFireDirection, int pGeneration = 0)
    {
        base.Fire(pFirePosition, pFireDirection);

        if (!flying) return;

        m_homingTime = 0f;
        m_target = FindNearestTarget();

        float randomAngle = Random.Range(-m_initialAngleRange, m_initialAngleRange);
        moveDirection = Quaternion.Euler(0f, 0f, randomAngle) * moveDirection;
        moveDirection.Normalize();

        if (m_trailRenderer != null)
        {
            m_trailRenderer.Clear();
            m_trailRenderer.enabled = true;
        }
    }

    protected override void Move()
    {
        m_homingTime += Time.deltaTime;

        float normalizedTime = Mathf.Clamp01(m_homingTime / m_curveDuration);
        float speedMultiplier = m_speedCurve.Evaluate(normalizedTime);
        float currentSpeed = moveSpeed * speedMultiplier;

        if (m_target == null || !m_target.gameObject.activeInHierarchy)
        {
            m_target = FindNearestTarget();
        }

        if (m_target != null)
        {
            Vector3 targetDirection = m_target.position - transform.position;
            targetDirection.Normalize();


            float turnMultiplier = m_turnCurve.Evaluate(normalizedTime);
            float currentTurnSpeed = m_maxTurnSpeed * turnMultiplier;
            float maxRadiansDelta = currentTurnSpeed * Mathf.Deg2Rad * Time.deltaTime;


            moveDirection = Vector3.RotateTowards(moveDirection, targetDirection, maxRadiansDelta, 0f);
            moveDirection.Normalize();
        }

        transform.position += moveDirection * currentSpeed * Time.deltaTime;
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Transform FindNearestTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, m_searchRange, m_enemyLayer);
        Transform nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }

    public override void ReturnToPool()
    {
        m_target = null;
        m_homingTime = 0f;

        if (m_trailRenderer != null)
        {
            m_trailRenderer.Clear();
            m_trailRenderer.enabled = false;
        }

        base.ReturnToPool();
    }
}