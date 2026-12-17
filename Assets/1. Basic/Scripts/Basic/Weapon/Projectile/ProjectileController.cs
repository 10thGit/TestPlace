using UnityEngine;


public class ProjectileController : MonoBehaviour
{
    protected float moveSpeed;
    private float baseDamage;
    private bool isPiercing;
    public float Damage => baseDamage;

    protected ProjectilePool ownerPool;
    protected int generation;

    bool fired = false;
    public bool flying => fired;

    protected Vector3 moveDirection = Vector3.zero;
    public Vector3 Direction => moveDirection;

    public void Build(WeaponDefinition pDef)
    {
        moveSpeed = pDef.Speed;
        baseDamage = pDef.Damage;
        isPiercing = pDef.isPiercing;

        var spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SR IS NULL");
            return;
        }

        spriteRenderer.color = pDef.color;
        if (pDef.sprite != null) spriteRenderer.sprite = pDef.sprite;
    }

    protected virtual void Update()
    {
        Move();
        if (ScreenWorldBounds.IsOutside(transform.position, 3f) == true)
        {
            ReturnToPool();
        }
    }

    protected virtual void Move()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    public virtual void Fire(Vector3 pFirePosition, Vector3 pFireDirection, int pGeneration = 0)
    {
        if (flying) return;

        if (pFireDirection == Vector3.zero) return;

        transform.position = pFirePosition;
        moveDirection = pFireDirection;
        this.generation = pGeneration;

        fired = true;
    }

    public virtual void ReturnToPool()
    {
        gameObject.SetActive(false);
        fired = false;
    }

    protected virtual void OnCollisionEnter2D(Collision2D pCollision)
    {
        if (pCollision.transform.CompareTag("Enemy"))
        {
            if (!isPiercing)
            {
                ReturnToPool();
            }
        }
    }
}