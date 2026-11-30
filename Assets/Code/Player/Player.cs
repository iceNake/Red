using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AttackDirection
{
    Up,
    Down,
    Right,
    Left,
    Neutral
}

public enum CharacterRestrictions
{
    Move,
    Jump,
    Turn,
    Attack,
    Dodge
}

public class Player : Entity
{
    [Header("Animator Hashes")] private static readonly int HorizontalHash = Animator.StringToHash("Horizontal");
    private static readonly int VerticalHash = Animator.StringToHash("Vertical");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int RedButtonHash = Animator.StringToHash("REDButton");
    private static readonly int DodgeHash = Animator.StringToHash("Dodge");
    private static readonly int DeathHash = Animator.StringToHash("DEATH");
    private static readonly int TakeDamageHash = Animator.StringToHash("TakeDamage");
    private static readonly int ComboStepHash = Animator.StringToHash("ComboStep");
    private static readonly int Jab1Hash = Animator.StringToHash("Jab_Combo_1");
    private static readonly int Jab2Hash = Animator.StringToHash("Jab_Combo_2");
    private static readonly int Jab3Hash = Animator.StringToHash("Jab_Combo_3");

    [Header("Input Settings")] public InputActionAsset actions;

    private InputAction _move;
    private InputAction _jump;
    private InputAction _red;
    private InputAction _dash;
    private InputAction _interact;
    private InputAction _grandma;

    [Header("Movement Settings")] 
    public float walkSpeed = 8f;
    public float jumpSpeed = 12f;
    public float dashForce = 20f;
    public float dashDuration = 1f;
    public int maxJumps;

    private bool stunned;
    private int remainingJumps;
    private bool _canMove;
    private bool _canJump;
    private bool _canTurn;
    private bool _canAttack;
    private bool _canDodge;
    private bool _isKnockedBack;
    private Coroutine _knockbackRoutine;
    private int _comboStep;
    private bool _comboBuffered;
    private bool _hasEnteredJabState;

    private bool isDashing;
    private Vector2 _moveInput;

    [SerializeField] private bool isGrounded;

    [Header("Detection Settings")] [SerializeField]
    private Transform raycastOrigin;

    [SerializeField] private float raycastLength = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayer;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Attack System")] public PlayerHitBoxModifier playerHitBoxModifier;
    public Grandma grandma;


    private Animator _animator;
    private bool _canReceiveInput;
    private bool _wasGrounded;

    private void OnEnable()
    {
        _canReceiveInput = false;
        GameEvents.OnScreenFadeInComplete += EnablePlayerInput;
        GameEvents.OnTemporalUpgradeSelected += ApplyTemporalUpgrade;
        
        if (actions != null)
        {
            var map = actions.FindActionMap("Player");

            if (map != null) map.Enable();
        }
    }

    private void OnDisable()
    {
        GameEvents.OnScreenFadeInComplete -= EnablePlayerInput;
        GameEvents.OnTemporalUpgradeSelected -= ApplyTemporalUpgrade;

        if (actions != null)
        {
            var map = actions.FindActionMap("Player");

            if (map != null) map.Disable();
        }
    }

    private void ApplyTemporalUpgrade(TemporalUpgradeSO tempUpgradeSO)
    {
        if (tempUpgradeSO == null) return;

        switch (tempUpgradeSO.statToBuff)
        {
            case TemporalUpgradeSO.Stats.JumpForce:
                jumpSpeed += tempUpgradeSO.GetStatIncrease();
                break;

            case TemporalUpgradeSO.Stats.DashForce:
                dashForce += tempUpgradeSO.GetStatIncrease();
                break;

            case TemporalUpgradeSO.Stats.ExtraJump:
                int extra = tempUpgradeSO.GetStatIncreaseAsInt();
                maxJumps += extra;
                remainingJumps += extra;
                break;

            case TemporalUpgradeSO.Stats.Heal:
                Healing(tempUpgradeSO.GetStatIncrease());
                break;

            case TemporalUpgradeSO.Stats.WalkSpeed:
                walkSpeed += tempUpgradeSO.GetStatIncrease();
                break;

            case TemporalUpgradeSO.Stats.MaxHealth:
                MaxHealth += tempUpgradeSO.GetStatIncrease();
                Healing(tempUpgradeSO.GetStatIncrease());
                break;

            case TemporalUpgradeSO.Stats.DamageBoost:
                CurrentDamage += tempUpgradeSO.GetStatIncrease();
                break;
        }
    }

    protected override void Awake()
    {
        base.Awake();

        var map = actions.FindActionMap("Player");

        _move = map.FindAction(PlayerStrings.PlayerInputStrings.move);
        _jump = map.FindAction(PlayerStrings.PlayerInputStrings.jump);
        _red = map.FindAction(PlayerStrings.PlayerInputStrings.red);
        _dash = map.FindAction(PlayerStrings.PlayerInputStrings.dash);
        _grandma = map.FindAction(PlayerStrings.PlayerInputStrings.grandma);
        _interact = map.FindAction(PlayerStrings.PlayerInputStrings.interact);
    }

    private void Start()
    {
        _animator = GetComponentInChildren<Animator>();

        _canAttack = true;
        _canMove = true;
        _canJump = true;
        _canDodge = true;
        _canTurn = true;
        
        GameEvents.OnPlayerHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Update()
    {
        if (!IsAlive || !_canReceiveInput || IsInHitstun) return;

        InputRead();
        UpdateAnimatorParameters();
        UpdateComboState();
        Flip();

        bool pausePressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
        if (pausePressed)
            if (GameManager.Instance != null) GameManager.Instance.StartGame();
    }

    private void FixedUpdate()
    {
        if (!IsAlive) return;
        
        CheckGrounded();
        
        if (!_canReceiveInput) return;
        
        ApplyMovement();
    }

    public virtual void ApplyMomentum(Vector2 knockbackDirection, float knockbackForce)
    {
        Vector2 directionForKnockback = knockbackDirection.normalized;

        _rb.linearVelocity = Vector2.zero;
        _rb.AddForce(directionForKnockback * knockbackForce, ForceMode2D.Impulse);

        Debug.Log("<color=blue> Hey! You knocked the air out of me (Got knockback) </color>");
    }

    private void CheckGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            raycastOrigin.position,
            Vector2.down,
            raycastLength,
            groundLayer
        );

        isGrounded = hit.collider != null;
        
        if (isGrounded)
        {
            remainingJumps = maxJumps;

            if (!_wasGrounded && !isDashing) ResetActionRestrictions();
        }

        _wasGrounded = isGrounded;
    }

    public void InputRead()
    {
        _moveInput = _move.ReadValue<Vector2>();

        if (_jump.WasPressedThisFrame() && _canJump)
        {
            Jump();
        }

        if (_red.WasPressedThisFrame())
        {
            AttackDirection dir = GetAttackDir(_moveInput);
            bool isNeutralGroundJab = isGrounded && dir == AttackDirection.Neutral;

            if (_canAttack)
                ExecuteAttack(isNeutralGroundJab);
            else if (isNeutralGroundJab && (_comboStep == 1 || _comboStep == 2))
                _comboBuffered = true;
        }

        if (_dash.WasPressedThisFrame() && _canDodge && !isDashing)
        {
            if (isGrounded || Mathf.Abs(_moveInput.x) > 0.1f) Dash();
        }

        if (_interact.WasPressedThisFrame())
        {
            PerformInteraction();
        }

        if (_grandma.WasPressedThisFrame())
        {

        }
    }

    private void ApplyMovement()
    {
        if (IsInHitstun || _isKnockedBack || isDashing) return;

        if (!_canMove)
        {
            if (!isGrounded)
            {
                float dampedX = Mathf.MoveTowards(_rb.linearVelocity.x, 0f, 35f * Time.fixedDeltaTime);
                _rb.linearVelocity = new Vector2(dampedX, _rb.linearVelocity.y);
            }

            return;
        }
        
        float horizontalSpeed = _moveInput.x * walkSpeed;
        float currentVerticalVelocity = _rb.linearVelocity.y;

        _rb.linearVelocity = new Vector2(
            horizontalSpeed,
            currentVerticalVelocity
        );
    }

    public void Jump()
    {
        if (remainingJumps > 0)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);

            _rb.AddForce(
                Vector2.up * jumpSpeed,
                ForceMode2D.Impulse
            );

            _animator.SetTrigger(JumpHash);
            remainingJumps--;
        }
    }

    public void Dash()
    {
        _canDodge  = false;
        CancelInvoke(nameof(EndDash));
        
        if (Mathf.Abs(_moveInput.x) > 0.1f)
        {
            isDashing = true;
            float dashDirection = Mathf.Sign(_moveInput.x);

            _rb.linearVelocity = new Vector2(
                dashDirection * dashForce,
                0
            );

            Invoke(nameof(EndDash), 0.2f);
        }
        else
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            Invoke(nameof(EndDash), 0.2f);
        }

        //Coroutine in Entity
        StartCoroutine(IFrames(dashDuration));

        _animator.ResetTrigger(DodgeHash);
        _animator.SetTrigger(DodgeHash);
    }



    private void EndDash()
    {
        isDashing = false;
        _canDodge = true;
    }

    private void UpdateAnimatorParameters()
    {
        float animHorizontal = Mathf.Abs(_moveInput.x);
        float animVertical = 0f;

        if (_moveInput.y > 0.5f)
        {
            animVertical = 1f;
            
            if (_moveInput.y > animHorizontal) animHorizontal = 0f;
        }
        else if (_moveInput.y < -0.5f)
        {
            animVertical = -1f;
            
            if (Mathf.Abs(_moveInput.y) >= animHorizontal) animHorizontal = 0f;
        }

        _animator.SetFloat(
            HorizontalHash,
            animHorizontal
        );

        _animator.SetFloat(
            VerticalHash,
            animVertical
        );

        _animator.SetBool(
            IsGroundedHash,
            isGrounded
        );
    }

    private void Flip()
    {
        if (_canTurn)
        {
            if (_moveInput.x > 0.15f)
            {
                Debug.Log("derecha");

                spriteRenderer.flipX = false;
                isPlayerFlipped = false;
            }
            else if (_moveInput.x < -0.15f)
            {
                Debug.Log("izquierda");

                spriteRenderer.flipX = true;
                isPlayerFlipped = true;
            }
        }
    }

    private AttackDirection GetAttackDir(Vector2 input)
    {
        if (input.y > 0.5f)
            return AttackDirection.Up;

        if (input.y < -0.5f)
            return AttackDirection.Down;

        if (input.x > 0.5f)
            return AttackDirection.Right;

        if (input.x < -0.5f)
            return AttackDirection.Left;

        return AttackDirection.Neutral;
    }

    private void PerformInteraction()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            transform.position,
            interactionRadius,
            interactableLayer
        );

        if (hit != null)
        {
            Debug.Log("Interactuando con: " + hit.name);

            hit.GetComponent<IInteractable>().Interact();
        }
    }

    private void OnDrawGizmosSelected()
    {
       
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRadius
        );

        
        if (raycastOrigin != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawLine(
                raycastOrigin.position,
                raycastOrigin.position +
                Vector3.down * raycastLength
            );
        }
    }

    public override void TakeDamage(float damage)
    {
        if (!IsAlive || invulnerable) return;
        
        base.TakeDamage(damage);
        _animator.ResetTrigger(TakeDamageHash);
        _animator.SetTrigger(TakeDamageHash);
            
        GameEvents.OnPlayerHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        GameEvents.OnPlayerHit?.Invoke();
    }

    public override void Healing(float heal)
    {
        base.Healing(heal);
        GameEvents.OnPlayerHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public override void Die()
    {
        if (!IsAlive) return;

        IsAlive = false;
        _rb.linearVelocity = Vector2.zero;
        _animator.SetBool(DeathHash, true);

        GameEvents.OnPlayerDied?.Invoke();
    }

    public void OnStun(float duration)
    {
        StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        stunned = true;

        Debug.Log("Stun en proceso");

        yield return new WaitForSeconds(duration);

        stunned = false;

        Debug.Log("Ya no estoy estuneado");
    }

    public override void TakeKnockback(Vector2 knockbackDirection, float knockbackForce)
    {
        if (_knockbackRoutine != null)
            StopCoroutine( _knockbackRoutine );
        _knockbackRoutine = StartCoroutine(KnockbackCoroutine(knockbackDirection, knockbackForce));
    }

    private IEnumerator KnockbackCoroutine(Vector2 direction,  float force)
    {
        _isKnockedBack = true;
        _rb.linearVelocity = Vector2.zero;
        _rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.25f);
        _isKnockedBack = false;
        _knockbackRoutine = null;
    }

    public void ChangeStateOnAnimationEvent(
        bool desiredState,
        CharacterRestrictions restrictionToChange)
    {
        switch (restrictionToChange)
        {
            case CharacterRestrictions.Attack:
                _canAttack = desiredState;
                
                if (desiredState && _comboBuffered)
                {
                    AttackDirection dir = GetAttackDir(_moveInput);
                    bool isNeutralGroundJab = isGrounded && dir == AttackDirection.Neutral;
                    ExecuteAttack(isNeutralGroundJab);
                }
                break;

            case CharacterRestrictions.Dodge:
                _canDodge = desiredState;
                break;

            case CharacterRestrictions.Jump:
                _canJump = desiredState;
                break;

            case CharacterRestrictions.Turn:
                _canTurn = desiredState;
                break;

            case CharacterRestrictions.Move:
                _canMove = desiredState;
                break;

            default:
                break;
        }
    }
    
    private void EnablePlayerInput()
    {
        _canReceiveInput = true;
    }
    
    private void ResetActionRestrictions()
    {
        ResetCombo();
        _canDodge = true;
        _canJump = true;
        _canTurn = true;
        _canMove = true;
        
        if (playerHitBoxModifier != null) playerHitBoxModifier.DeActivateHitbox();
    }
    
    private void ExecuteAttack(bool isNeutralGroundJab)
    {
        _canAttack = false;
        _comboBuffered = false;
        _hasEnteredJabState = false;

        if (isNeutralGroundJab)
            _comboStep = Mathf.Clamp(_comboStep + 1, 1, 3);
        else
            _comboStep = 0;

        _animator.SetInteger(ComboStepHash, _comboStep);
        _animator.ResetTrigger(RedButtonHash);
        _animator.SetTrigger(RedButtonHash);
    }

    private void UpdateComboState()
    {
        if (_comboStep == 0) return;

        AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
        bool inJabState = state.shortNameHash == Jab1Hash ||
                          state.shortNameHash == Jab2Hash ||
                          state.shortNameHash == Jab3Hash;

        if (inJabState)
        {
            _hasEnteredJabState = true;
            return;
        }

        if (_hasEnteredJabState && !_animator.IsInTransition(0)) ResetCombo();
    }

    private void ResetCombo()
    {
        _comboStep = 0;
        _comboBuffered = false;
        _hasEnteredJabState = false;
        _canAttack = true;
        _animator.SetInteger(ComboStepHash, 0);
    }
    
    public void SetInputEnabled(bool enabled)
    {
        _canReceiveInput = enabled;
    }
}

public static class PlayerStrings
{
    public static class PlayerInputStrings
    {
        public const string move = "Move";
        public const string red = "RED";
        public const string jump = "Jump";
        public const string dash = "Dash";
        public const string interact = "Interact";
        public const string grandma = "Grandma";
    }
}