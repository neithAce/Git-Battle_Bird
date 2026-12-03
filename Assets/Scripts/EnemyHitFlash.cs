using UnityEngine;
using System.Collections;

public class EnemyHitFlash : MonoBehaviour
{
    [Header("Hit Flash Settings")]
    public Color flashColor = Color.white;
    public float flashDuration = 0.06f;

    [Range(0f, 1f)]
    public float flashIntensity = 1f;

    [SerializeField]private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void PlayHitFlash()
    {
        Debug.Log("Hit Flash called");
        if(spriteRenderer == null)
        {
            Debug.LogWarning("SpriteRenderer not found on the enemy. Cannot play hit flash.");
            return;
        }

        if(flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        Debug.Log("Original Color: " + originalColor);
        spriteRenderer.color = Color.Lerp(originalColor, flashColor, flashIntensity);
        Debug.Log("Current Color: " + spriteRenderer.color);
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    private void OnDisable()
    {
        if(spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        if(flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
    }
}
