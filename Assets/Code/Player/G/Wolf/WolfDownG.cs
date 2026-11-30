using UnityEngine;

public class WolfDownG : Wolf
{
    public SpriteRenderer spriteRenderer;
    public Vector2 offSet;


    protected override void OnEnable()
    {
        base.OnEnable();
        hitBox.enabled = false;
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
    public void EnableHitbox()
    {
        hitBox.enabled = true;
    }
}
