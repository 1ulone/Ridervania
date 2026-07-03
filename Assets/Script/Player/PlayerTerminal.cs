using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerTerminal : MonoBehaviour
{
    public static int health { get; private set; }

    public const int maxEnergy = 999;
    public const int maxHealth = 12;

    public static Form firstFormSlot { get; set; }
    public static Form secondFormSlot { get; set; }

    // public int formIndex { get; set; }
    public int facingDirection { get; set; }
    public int knockbackDir { get; set; }
    public Form currentForm { get; set; } 
    public Form readyForm { get; set; }
    // public string currentForm { get; set; }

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
    private bool onDeath = false;

    public float knockbackTime { get; set; }
    public float lastWaterTime { get; set; }
    public float defaultMovementSpeed { get; set; }

    public Dictionary<string, Color> hexColors;
    public InputManager input { get; private set; }
    public PlayerTrigger trigger { get; private set; }
    public PlayerStatsData tempData { get; set; }

    public PlayerStatsData stats;
    public PlayerStatsData waterModifier;
    public Form baseForm;

    private void Start()
    {
        input = InputManager.instance;
        trigger = GetComponentInChildren<PlayerTrigger>();

        health = maxHealth;
        canBeHurt = true;

        hexColors = new Dictionary<string, Color>();

        hexColors.Add("red", ColorController.red);
        hexColors.Add("blue", ColorController.blue);
        hexColors.Add("green", ColorController.green);
        hexColors.Add("yellow", ColorController.yellow);
        hexColors.Add("purple", ColorController.purple);

        currentForm = baseForm;

        firstFormSlot = null;
        secondFormSlot = null;
    }

    private void Update()
    {
        if (health <= 0 && !onDeath)
        {
            onDeath = true;
            Audio.instances.PlaySFX("dead");
            StartCoroutine(DeathUI.instances.startDeathPanel());
        }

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

    public static void AddForm(Form f)
    {   
        FindFirstObjectByType<PlayerHenshin>().DeHenshinEffect(false);

        if (firstFormSlot != null && secondFormSlot != null)
        {
            PlayerUI.instances.ChooseDiscardForm(f);
            return;
        }

        if (firstFormSlot == null)
        {
            firstFormSlot = f;
            PlayerUI.instances.UpdateSlotFormUI(0, f.icon);
            FindFirstObjectByType<PlayerTerminal>().readyForm = f;
            return;
        }

        if (secondFormSlot == null)
        {
            secondFormSlot = f;
            PlayerUI.instances.UpdateSlotFormUI(1, f.icon);
        }
    }

    public static void ReplaceForm(int i, Form f)
    {
        FindFirstObjectByType<PlayerTerminal>().RespawnFormPrefab(i == 0? firstFormSlot.tag : secondFormSlot.tag);

        if (i == 0)
        {
            firstFormSlot = f; 
            PlayerUI.instances.UpdateSlotFormUI(0, firstFormSlot.icon);
            FindFirstObjectByType<PlayerTerminal>().readyForm = firstFormSlot;
        } else 
        if (i == 1)
        {
            secondFormSlot = f;
            PlayerUI.instances.UpdateSlotFormUI(1, secondFormSlot.icon);
            FindFirstObjectByType<PlayerTerminal>().readyForm = secondFormSlot;
        }
    }

    public void RespawnFormPrefab(string tag)
    {
        StartCoroutine(RespawnFormCoroutine(tag));
    }

    private IEnumerator RespawnFormCoroutine(string tag)
    {
        yield return new WaitForSeconds(15.0f);
        Pool.instances.CreateObject(tag, GameObject.Find("targetFormPrefab").transform.position, Vector3.zero);
    }
}
