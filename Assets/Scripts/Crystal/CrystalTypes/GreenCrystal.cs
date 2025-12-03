using UnityEngine;

public class GreenCrystal : CrystalBase
{
    public override CrystalType Type => CrystalType.Green;

    protected override void Awake()
    {
        base.Awake();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }
}