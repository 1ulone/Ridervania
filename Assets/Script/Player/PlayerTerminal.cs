using UnityEngine;
using System.Collections.Generic;

public class PlayerTerminal : MonoBehaviour
{
    public const string redHex = "#E60000";
    public const string blueHex = "#0000FE";
    public const string greenHex = "#7BFF30";
    public const string yellowHex = "#FFFF00";
    public const string purpleHex = "#FF00FE";

    public int formIndex { get; set; }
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

    public float lastWaterTime { get; set; }
    public float defaultMovementSpeed { get; set; }

    public List<string> hexColors;
    public InputManager input { get; private set; }
    public PlayerTrigger trigger { get; private set; }
    public PlayerStatsData tempData { get; set; }

    public PlayerStatsData stats;
    public PlayerStatsData waterModifier;
    
    private void Start()
    {
        input = InputManager.instance;
        trigger = GetComponentInChildren<PlayerTrigger>();

        hexColors = new List<string>();

        hexColors.Add(redHex);
        hexColors.Add(blueHex);
        hexColors.Add(greenHex);
        hexColors.Add(yellowHex);
        hexColors.Add(purpleHex);
    }

    private void Update()
    {
        if (lastWaterTime > 0) { lastWaterTime -= lastWaterTime; }
    }
}
