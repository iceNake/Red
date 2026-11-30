using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class Wolf : MonoBehaviour
{
    public AttackSO attackData;
    public Player owner;
    public Animator animator;
    public CircleCollider2D hitBox;
    public bool isFlipped;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Entity hitEntity = collision.gameObject.GetComponent<Entity>();

        if (hitEntity != null && hitEntity != owner && attackData != null)
        {
            EnemyDetected();
            HitOtherEntity(hitEntity);
        }
    }
    protected virtual void OnEnable()
    {
        transform.parent = null;  
    }
    public virtual void EnemyDetected()
    {

    }

    public void HitOtherEntity(Entity entity)
    {
        entity.TakeDamage(attackData.damage);
        entity.ApplyHitstun(attackData.hitStunDuration);

        Vector2 knockbackDirection = owner.isPlayerFlipped
            ? attackData.direction * new Vector2(-1, 1)
            : attackData.direction;

        entity.TakeKnockback(knockbackDirection, attackData.forceKnockback);

        if (owner is Player) GameEvents.OnPlayerLandedHit?.Invoke();
    }

    public void Despawn()
    {
        this.gameObject.SetActive(false);
    }
}
