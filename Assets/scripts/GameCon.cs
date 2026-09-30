using TMPro;
using UnityEngine;

public class GameCon : MonoBehaviour
{
    [SerializeField] GameObject harvest;
    [SerializeField] GameObject Text1;
    [SerializeField] GameObject Text2;
    [SerializeField] GameObject Text3;
    [SerializeField] GameObject Text4;
    [SerializeField] GameObject Text5;
    [SerializeField] GameObject TextMoney;

    int timer = 0; 
    float money = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 30; 
    }

    // Update is called once per frame
    void Update()
    {
        timer++;
        HarvestUpper();

        TextMoney.GetComponent<TextMeshProUGUI>().text = "All Moneys" + money.ToString("F1");
        if (timer > 60)
        {
            timer = 0;
        }
    }

    public void HarvestUpper()
    {
        money += 0.1f;
    }
}
