using System.Collections;
using UnityEngine;

public class TierAnimations : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private float appearDuration = 0.16f;
    [SerializeField] private float overshoot = 1.12f;

    [Header("Destroy / Merge Pop Sound")]
    [SerializeField] private AudioClip popClip;
    [SerializeField][Range(0f, 1f)] private float popVolume = 1f;

    private Vector3 _baseScale;
    private bool _isDestroying;

    private void Awake()
    {
        _baseScale = transform.localScale;
    }

    private void Start()
    {
        StartCoroutine(AppearRoutine());
    }

    private IEnumerator AppearRoutine()
    {
        transform.localScale = Vector3.zero;
        Vector3 peak = _baseScale * overshoot;
        float half = appearDuration * 0.5f;

        yield return ScaleTo(Vector3.zero, peak, half);
        yield return ScaleTo(peak, _baseScale, half);
        transform.localScale = _baseScale;
    }

    private IEnumerator ScaleTo(Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / duration);
            transform.localScale = Vector3.LerpUnclamped(from, to, p);
            yield return null;
        }
        transform.localScale = to;
    }

    public void DestroyWithPop()
    {
        if (_isDestroying) return;
        _isDestroying = true;

        if (popClip != null)
            AudioSource.PlayClipAtPoint(popClip, Camera.main != null ? Camera.main.transform.position : transform.position, popVolume);

        Destroy(gameObject);
    }
}