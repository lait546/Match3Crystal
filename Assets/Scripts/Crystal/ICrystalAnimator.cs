using UnityEngine;

public interface ICrystalAnimator
{
    void MoveToPosition(Vector3 targetPosition, float duration);
    void FallFromHeight(Vector3 targetPosition, float fallHeight, float duration);
}
