using UnityEngine;

public class PlayerTrigger : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerStatsData baseWater;
    [SerializeField] private PlayerStatsData blueWater;

    private PlayerTerminal t;
    private PlayerStatsData unchangedData;
    private HitflashComponent hitflash;

    private void Start()
    {
        t = GetComponentInParent<PlayerTerminal>();
        hitflash = GetComponentInParent<HitflashComponent>();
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

    public void GetHurt(int dmg, int knockDir)
    {
        if (!t.canBeHurt)
            return;

        if (t.onHurt)
            return;

        if (knockDir == 0)
            knockDir = -t.facingDirection;


        t.knockbackDir = knockDir;
        t.knockbackTime = Time.time;
        t.onHurt = true;
        PlayerTerminal.decreaseHealth(dmg);

        Invoke("ResetHurt", 0.5f);
        StartCoroutine(hitflash.Hitflash());
    }

    private void ResetHurt()
        => t.onHurt = false;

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
