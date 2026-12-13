using UnityEngine;

[RequireComponent(typeof(Collider),typeof(Rigidbody))]
public class CoinCollectible : MonoBehaviour
{
    public int value=10;
    bool collected;
    void Awake(){var body=GetComponent<Rigidbody>();body.useGravity=true;body.collisionDetectionMode=CollisionDetectionMode.Continuous;GetComponent<Collider>().isTrigger=true;}
    void OnTriggerEnter(Collider other){if(collected)return;var collector=other.GetComponentInParent<PlayerCoinCollector>();if(collector==null)return;collected=true;collector.Collect(value);Destroy(gameObject);}
    void Update(){if(transform.position.y<-.65f)Destroy(gameObject);}
}
