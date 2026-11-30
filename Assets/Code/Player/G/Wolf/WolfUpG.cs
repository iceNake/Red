using UnityEngine;

public class WolfUpG : Wolf
{

    public SpriteRenderer spriteRenderer;

    protected override void OnEnable()
    {
        base.OnEnable();
        hitBox.enabled = false;

        if (isFlipped)
        {
            spriteRenderer.flipX = true;
            
        }
        else
        {
            spriteRenderer.flipX = false;  
        }
    }
    public void  EnableHitbox()
    {
        hitBox.enabled = true;
    }
}
