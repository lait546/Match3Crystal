using UnityEngine;

public class BlueCrystal : CrystalBase
{
    public override CrystalType Type => CrystalType.Blue;

    protected override void Awake()
    {
        base.Awake();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }
}