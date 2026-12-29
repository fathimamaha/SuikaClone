using UnityEngine;
using System.Collections;

public class MergeCollider : MonoBehaviour
{

    private TierIdentity myIdentity;

    public GameObject collisionObject;
    MergeEffect mergeEffect;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myIdentity = GetComponent<TierIdentity>();

    }

    // Update is called once per frame
    void Update()
    {


    }
    void OnCollisionEnter2D(Collision2D collision)

    {


        collisionObject = collision.gameObject;

        if (collisionObject != null)
        {
            if (transform.position.x < -2.7133 || transform.position.x > 2.7133)
            {
                SceneController.Instance.setGameOver();
            }

        }

        if (collisionObject.TryGetComponent(out TierIdentity identity))

        {
            //if merge point above box, game over



            if (identity.tierIndex != myIdentity.tierIndex)
            {
                return;
            }

            if (gameObject.GetEntityId().CompareTo(collisionObject.GetEntityId()) > 0)
                return;



            Vector3 spawnPos = collision.contactCount > 0
                ? (Vector3)collision.GetContact(0).point
                : (transform.position + collisionObject.transform.position) * 0.5f;



            if (myIdentity.nextTierPrefab != null)
            {

                if (mergeEffect == null)
                    mergeEffect = FindAnyObjectByType<MergeEffect>();

                mergeEffect?.PlayMergeEffect(spawnPos, identity.tierIndex + 1);

                GameObject newObject = Instantiate(myIdentity.nextTierPrefab, spawnPos, Quaternion.identity);


                ScoreCounter counter = ScoreCounter.Instance;
                if (counter == null) return;

                counter.AddScore(myIdentity.mergePoints);

                Destroy(collisionObject);
                Destroy(gameObject);



            }


        }
        else
        {
            return;
        }



    }

}


