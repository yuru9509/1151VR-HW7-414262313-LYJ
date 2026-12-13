using UnityEngine;

public class PlayerCoinCollector : MonoBehaviour
{
    public float moveSpeed=8f;
    public float horizontalLimit=8f;
    public GameObject characterVisualPrefab;
    Director director;
    void Start(){if(characterVisualPrefab!=null){var visual=Instantiate(characterVisualPrefab,transform);visual.transform.localPosition=Vector3.zero;visual.transform.localRotation=Quaternion.identity;}else{Debug.LogWarning("Assign the Lowpoly Universal Character prefab to PlayerCoinCollector.characterVisualPrefab.");}}
    void Awake(){director=FindObjectOfType<Director>();}
    void Update(){
        if(director!=null&&director.Finished)return;
        float x=Input.GetAxisRaw("Horizontal");
        if(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))x=-1;
        if(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))x=1;
        var p=transform.position;p.x=Mathf.Clamp(p.x+x*moveSpeed*Time.deltaTime,-horizontalLimit,horizontalLimit);transform.position=p;
    }
    public void Collect(int value){if(director!=null)director.AddMoney(value);}
}
