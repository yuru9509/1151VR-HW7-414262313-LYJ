using UnityEngine;

[CreateAssetMenu(menuName="LYJ HW7/Coin Type",fileName="CoinType")]
public class CoinData : ScriptableObject
{
    public string displayName="Gold";
    public int value=1000;
    public Color color=new Color(1f,.72f,.12f);
    [Range(.25f,1.5f)] public float size=1f;
    public GameObject prefab;
}
