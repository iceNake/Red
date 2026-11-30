using System.Collections.Generic;
using UnityEngine;

public class HitBox : MonoBehaviour
{
    [SerializeField] private Entity owner;
    public AttackSO attackData;
    
    private readonly HashSet<Entity> _hitThisSwing = new HashSet<Entity>();
    private Collider2D _collider;
    private bool _wasColliderEnabled;
    
    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        if (owner == null) owner = GetComponentInParent<Entity>();
        
    }
    
    private void OnEnable()
    {
        ClearHitTargets();
        _wasColliderEnabled = _collider != null && _collider.enabled;
    }

    private void OnDisable()
    {
        ClearHitTargets();
        _wasColliderEnabled = false;
    }
    
    private void FixedUpdate()
    {
        if (_collider == null) return;

        if (_collider.enabled && !_wasColliderEnabled)
        {
            ClearHitTargets();
        }

        _wasColliderEnabled = _collider.enabled;
    }

    public void ClearHitTargets()
    {
        _hitThisSwing.Clear();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Entity hitEntity = collision.gameObject.GetComponent<Entity>();

        if (hitEntity != null && hitEntity != owner && attackData != null)
        {
            if (!_hitThisSwing.Add(hitEntity)) return;

            HitOtherEntity(hitEntity);
        }
    }

    public void HitOtherEntity(Entity entity)
    {
        float rewardDamage = owner != null ? owner.CurrentDamage : 0f;
        entity.TakeDamage(attackData.damage + rewardDamage);
        entity.ApplyHitstun(attackData.hitStunDuration);

        Vector2 knockbackDirection = owner.isPlayerFlipped
            ? attackData.direction * new Vector2(-1, 1)
            : attackData.direction;

        entity.TakeKnockback(knockbackDirection, attackData.forceKnockback);

        if (owner is Player) GameEvents.OnPlayerLandedHit?.Invoke();
    }
}
