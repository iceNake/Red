using UnityEngine;

public class WolfSideG : Wolf
{
    public SpriteRenderer spriteRenderer;
    public Vector2 offSet;
    public float speed;

    protected override void OnEnable()
    {
        base.OnEnable();
        if (isFlipped)
        {
            spriteRenderer.flipX = true;
            hitBox.offset = offSet * new Vector2(-1, 1);
        }
        else
        {
            spriteRenderer.flipX = false;
            hitBox.offset = offSet;
        }
    } 
    
    private void Update()
    {
        if(isFlipped)
        {
            transform.position += new Vector3(speed, 1, 1);
        }
        else
        {
            transform.position += new Vector3(-speed, 1, 1);
        }
    }
    public override void EnemyDetected()
    {
        base.EnemyDetected();
        animator.SetTrigger("EnemyDetected");
    }
}
