using UnityEngine;
using UnityEngine.UI;

public class Director : MonoBehaviour
{
    public int money;
    public float duration=60f;
    public Text moneyText,timerText,resultText;
    float remaining;
    public bool Finished {get;private set;}
    void Start(){remaining=duration;Refresh();}
    void Update(){if(Finished)return;remaining=Mathf.Max(0,remaining-Time.deltaTime);if(remaining<=0){Finished=true;if(resultText!=null)resultText.text="時間到！\n總金額："+money;Time.timeScale=0;}Refresh();}
    public void AddMoney(int amount){if(Finished)return;money+=amount;Refresh();}
    void Refresh(){if(moneyText!=null)moneyText.text="Money  $"+money.ToString("N0");if(timerText!=null)timerText.text="Time  "+Mathf.CeilToInt(remaining)+" s";}
}
