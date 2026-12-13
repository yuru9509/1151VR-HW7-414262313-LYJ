using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject goldPrefab,silverPrefab,copperPrefab;
    [Header("Factory controls")]
    [Min(.1f)] public float interval=1f;
    [Min(.1f)] public float speed=1f;
    [Range(0f,1f)] public float rareCoinRate=.2f;
    public float horizontalRange=7.5f;
    public float spawnHeight=8f;
    public float playerLaneZ=-4f;
    Director director;
    float elapsed;
    void Awake(){director=FindObjectOfType<Director>();}
    void Update(){if(director!=null&&director.Finished)return;elapsed+=Time.deltaTime;if(elapsed>=interval){elapsed=0;Spawn();}}
    void Spawn(){
        float r=Random.value;GameObject prefab=r<rareCoinRate*.2f?goldPrefab:r<rareCoinRate?silverPrefab:copperPrefab;
        if(prefab==null)return;
        var p=new Vector3(Random.Range(-horizontalRange,horizontalRange),spawnHeight,playerLaneZ);
        var coin=Instantiate(prefab,p,Quaternion.Euler(90,0,Random.Range(0,360)));
        var body=coin.GetComponent<Rigidbody>();if(body!=null)body.linearVelocity=Vector3.down*(2.2f*speed);
    }
}

