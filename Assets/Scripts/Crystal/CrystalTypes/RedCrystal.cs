using UnityEngine;

public class RedCrystal : CrystalBase
{
    public override CrystalType Type => CrystalType.Red;

    protected override void Awake()
    {
        base.Awake();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }
}