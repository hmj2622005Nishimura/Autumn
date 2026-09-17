using UnityEngine;

public class GameCon : MonoBehaviour
{
    [SerializeField] GameObject harvest;
    float money = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 30; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HarvestUpper()
    {
        money += 0.1f;
    }
}
