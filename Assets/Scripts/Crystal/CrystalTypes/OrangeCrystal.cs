using UnityEngine;

public class OrangeCrystal : CrystalBase
{
    public override CrystalType Type => CrystalType.Orange;

    protected override void Awake()
    {
        base.Awake();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }
}
