using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.XR;


public class EnemyController : MonoBehaviour
{
    private float m_moveSpeed = 1;
    private Vector3 m_moveDir;
    private Rigidbody2D m_rigidbody2D;
    private Transform m_playerTransform;
    private SpriteRenderer m_spriteRenderer;


    void Awake()
    {
        m_rigidbody2D = GetComponent<Rigidbody2D>();
        m_spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetTarget(Transform pTransform)
    {
        m_playerTransform = pTransform;
    }

    public void SetColor(Color pColor)
    {
        m_spriteRenderer.color = pColor;
    }

    void FixedUpdate()
    {
        if (m_playerTransform == null)
            return;

        m_moveDir = m_playerTransform.position - transform.position;
        m_moveDir.Normalize();

        m_rigidbody2D.MovePosition(transform.position + m_moveDir * m_moveSpeed * Time.deltaTime);
    }
}