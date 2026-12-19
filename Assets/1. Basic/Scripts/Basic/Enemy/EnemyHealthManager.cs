using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;


public class EnemyHealthManager : MonoBehaviour
{
    [SerializeField] private GameObject m_healthPrefab;
    private Slider m_healthSlider;
    private HealthData m_health;
    private SpriteRenderer m_spriteRenderer;

    public Color originalColor;
    public Vector3 originalScale;

    public event Action<Color, Vector3, Vector3> OnDied;
    public event Action<Color, Vector3, Vector3> OnHit;

    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_healthSlider = Instantiate(m_healthPrefab, transform).GetComponentInChildren<Slider>();
        m_health = new HealthData(100);
    }

    private void OnCollisionEnter2D(Collision2D pCollision)
    {
        if (pCollision.transform.CompareTag("Bullet"))
        {
            var bullet = pCollision.transform.GetComponent<ProjectileController>();
            Hit(bullet.Damage, bullet.Direction);
        }
    }

    void Die(Vector3 hitDirection)
    {
        Debug.Log("Enemy Died");
        gameObject.SetActive(false);
        OnDied?.Invoke(originalColor, transform.position, hitDirection);
    }

    void Hit(float damage, Vector3 hitDirection)
    {
        StartCoroutine(HitFlash());

        OnHit?.Invoke(originalColor, transform.position, hitDirection);

        m_health.TakeDamage(damage);
        m_healthSlider.value = m_health.CurrentHP / m_health.MaxHP;

        if (m_health.IsDead)
            Die(hitDirection);
    }

    IEnumerator HitFlash()
    {
        originalColor = m_spriteRenderer.color;
        originalScale = transform.localScale;
        m_spriteRenderer.color = Color.red;
        transform.localScale *= 1.2f;
        yield return new WaitForSeconds(0.05f);
        m_spriteRenderer.color = originalColor;
        transform.localScale = originalScale;
    }
}