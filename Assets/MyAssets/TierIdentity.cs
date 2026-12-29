using UnityEngine;

public class TierIdentity : MonoBehaviour
{
    [SerializeField] public int tierIndex;
    [SerializeField] public int mergePoints;
    [SerializeField] public GameObject nextTierPrefab;
    private Rigidbody2D rb2d;
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.angularVelocity = Random.Range(-8f, 8f);
    }

}
