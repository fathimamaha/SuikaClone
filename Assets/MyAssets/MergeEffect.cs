using UnityEngine;

public class MergeEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem mergeBurstPrefab;
    [SerializeField] private bool tintByTier = true;
    [SerializeField] private Gradient tierColors;

    [Header("Destroy / Merge Pop Sound")]
    [SerializeField] private AudioClip popClip;
    [SerializeField][Range(0f, 1f)] private float popVolume = 1f;

    public void PlayMergeEffect(Vector3 worldPos, int newTierIndex, float scaleMultiplier = 1f)
    {
        if (mergeBurstPrefab == null) return;
        AudioSource.PlayClipAtPoint(popClip, Camera.main != null ? Camera.main.transform.position : transform.position, popVolume);


        ParticleSystem burst = Instantiate(mergeBurstPrefab, worldPos, Quaternion.identity);
        burst.transform.localScale *= Mathf.Max(0.25f, scaleMultiplier);

        if (tintByTier && tierColors != null)
        {
            var main = burst.main;
            float t = Mathf.Clamp01(newTierIndex / 6f);
            main.startColor = tierColors.Evaluate(t);
        }

        burst.Play();
        float totalLife = burst.main.duration + burst.main.startLifetime.constantMax;
        Destroy(burst.gameObject, totalLife + 0.25f);
    }
}