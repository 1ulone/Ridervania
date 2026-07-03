using UnityEngine;
using TMPro;

public class PlayerTrigger : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerStatsData baseWater;
    [SerializeField] private PlayerStatsData blueWater;
    [SerializeField] private TextMeshProUGUI waterTimeText; 
    [SerializeField] private float maxWaterTime = 5.0f;

    private float waterTime;

    private PlayerTerminal t;
    private PlayerStatsData unchangedData;
    private HitflashComponent hitflash;

    private void Start()
    {
        t = GetComponentInParent<PlayerTerminal>();
        hitflash = GetComponentInParent<HitflashComponent>();
    }

    private void Update()
    {
        if (Time.timeScale == 0)
            return;

        if (!t.onWater)
        {
            waterTime = 0.0f;
            return;
        }

        if (t.currentForm.tag == "blue")
        {
            waterTime = 0.0f;
            return;
        }

        waterTime += Time.deltaTime;

        if (waterTime >= maxWaterTime)
        {
            waterTime = 0.0f;
            PlayerUI.instances.DeactivateAirBubbleUI();
            PlayerUI.instances.ActivateAirBubbleUI();
            PlayerTerminal.decreaseHealth(PlayerTerminal.maxHealth/4);
        }
    }
        
    private void OnTriggerEnter2D(Collider2D other)
    {
		if (other.gameObject.name == "water" && !t.onWater)
        {
            Audio.instances.PlaySFX("dash");
            AddWaterModifier();
            t.onWater = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
		if (other.gameObject.name == "water" && t.onWater)
        {
            Audio.instances.PlaySFX("dash");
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


        TimeSingleton.instances.Initiate(0.2f);
        t.knockbackDir = knockDir;
        t.knockbackTime = Time.time;
        t.onHurt = true;
        PlayerTerminal.decreaseHealth(dmg);

        Audio.instances.PlaySFX("hit0");
        Invoke("ResetHurt", 0.5f);
        StartCoroutine(hitflash.Hitflash());
    }

    private void ResetHurt()
        => t.onHurt = false;

    public void AddWaterModifier()
    {
        unchangedData = t.stats;
        t.stats = t.currentForm.tag != "blue" ? baseWater : blueWater;
        if (t.currentForm.tag != "blue")
            PlayerUI.instances.ActivateAirBubbleUI();
    }

    private void ResetWaterModifier()
    {
        t.stats = unchangedData; 
        if (t.currentForm.tag != "blue")
            PlayerUI.instances.DeactivateAirBubbleUI();
    }
}
