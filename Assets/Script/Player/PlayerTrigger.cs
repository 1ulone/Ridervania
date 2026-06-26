using UnityEngine;

public class PlayerTrigger : MonoBehaviour
{
    [SerializeField] private PlayerStatsData baseWater;
    [SerializeField] private PlayerStatsData blueWater;

    private PlayerTerminal t;
    private PlayerStatsData unchangedData;

    private void Start()
    {
        t = GetComponentInParent<PlayerTerminal>();
    }
        
    private void OnTriggerEnter2D(Collider2D other)
    {
		if (other.gameObject.name == "water" && !t.onWater)
        {
            AddWaterModifier();
            t.onWater = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
		if (other.gameObject.name == "water" && t.onWater)
        {
            t.onWater = false;
            t.lastWaterTime = 0.5f;
            ResetWaterModifier();
        }
    }

    public void AddWaterModifier()
    {
        unchangedData = t.stats;
        t.stats = t.currentForm != "blue" ? baseWater : blueWater;
    }

    private void ResetWaterModifier()
    {
        t.stats = unchangedData; 
    }
}
