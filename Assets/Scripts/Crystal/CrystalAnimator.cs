using System.Collections;
using UnityEngine;

public class CrystalAnimator : MonoBehaviour, ICrystalAnimator
{
    public void MoveToPosition(Vector3 targetPosition, float duration)
    {
        StartCoroutine(MoveCoroutine(targetPosition, duration));
    }

    public void FallFromHeight(Vector3 targetPosition, float fallHeight, float duration)
    {
        StartCoroutine(FallCoroutine(targetPosition, fallHeight, duration));
    }

    private IEnumerator MoveCoroutine(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        transform.position = targetPosition;
    }

    private IEnumerator FallCoroutine(Vector3 targetPosition, float fallHeight, float duration)
    {
        Vector3 startPosition = new Vector3(targetPosition.x, targetPosition.y + fallHeight, targetPosition.z);
        transform.position = startPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float y = Mathf.Lerp(startPosition.y, targetPosition.y, t);
            float bounce = Mathf.Sin(t * Mathf.PI) * 0.1f * (1 - t); 

            transform.position = new Vector3(
                Mathf.Lerp(startPosition.x, targetPosition.x, t),
                y + bounce,
                targetPosition.z
            );

            yield return null;
        }

        transform.position = targetPosition;
    }
}