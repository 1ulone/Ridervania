using UnityEngine;
using System.Collections.Generic;

public class PlayerTerminal : MonoBehaviour
{
    public static int health { get; private set; }
    public static int energy { get; private set; }

    public const int maxEnergy = 999;
    public const int maxHealth = 12;

    public int formIndex { get; set; }
    public int facingDirection { get; set; }
    public int knockbackDir { get; set; }
    public string currentForm { get; set; }

    public bool onJump { get; set; }
    public bool onWallJump { get; set; } 
    public bool onSlide { get; set; }
    public bool onJumpCut { get; set; } 
    public bool onRoll { get; set; } 
    public bool onHenshin { get; set; } 
    public bool onHurt { get; set; }
    public bool onAttack { get; set; }
    public bool onSkill { get; set; }
    public bool onWater { get; set; }
    public bool onGreenJump { get; set; }
    public bool canBeHurt { get; set; }

    public float knockbackTime { get; set; }
    public float lastWaterTime { get; set; }
    public float defaultMovementSpeed { get; set; }

    public List<Color> hexColors;
    public InputManager input { get; private set; }
    public PlayerTrigger trigger { get; private set; }
    public PlayerStatsData tempData { get; set; }

    public PlayerStatsData stats;
    public PlayerStatsData waterModifier;
    
    private void Start()
    {
        input = InputManager.instance;
        trigger = GetComponentInChildren<PlayerTrigger>();

        health = maxHealth;
        canBeHurt = true;

        hexColors = new List<Color>();

        hexColors.Add(ColorController.red);
        hexColors.Add(ColorController.blue);
        hexColors.Add(ColorController.green);
        hexColors.Add(ColorController.yellow);
        hexColors.Add(ColorController.purple);
    }

    private void Update()
    {
        if (lastWaterTime > 0) { lastWaterTime -= lastWaterTime; }
    }

    public static void addHealth(int h)
    {
        health += h;
        if (health >= maxHealth)
            health = maxHealth;

        PlayerUI.instances.UpdateHealthUI(health, false);
    }

    public static void decreaseHealth(int d)
    {
        health -= d;
        if (health <= 0)
            health = 0;

        PlayerUI.instances.UpdateHealthUI(health);
    }

    public static void addEnergy(int e)
    {
        energy += e;
        if (energy >= maxEnergy)
            energy = maxEnergy;

        PlayerUI.instances.UpdateEnergyUI(energy);
    }
}
