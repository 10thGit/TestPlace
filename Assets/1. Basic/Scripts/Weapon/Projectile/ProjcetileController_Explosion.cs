using System.Collections;
using UnityEngine;


public class ProjectileControllerExplosion : ProjectileController
{
    private Vector3 m_originalScale;

    private void Awake()
    {
        m_originalScale = transform.localScale;
    }

    protected override void OnCollisionEnter2D(Collision2D pCollision)
    {
        if (pCollision.transform.CompareTag("Enemy"))
        {
            StartCoroutine(Explosion());
        }
    }

    IEnumerator Explosion()
    {
        transform.localScale = m_originalScale * 5;
        yield return new WaitForSeconds(0.05f);
        transform.localScale = m_originalScale;
        ReturnToPool();
    }
}