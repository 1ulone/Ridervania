using UnityEngine;

public class PlayerTerminal : MonoBehaviour
{
    public bool onJump { get; set; }
    public bool onWallJump { get; set; } 
    public bool onSlide { get; set; }
    public bool onJumpCut { get; set; } 
    public bool onRoll { get; set; } 
    public bool onHenshin { get; set; } 
    public bool onHurt { get; set; }
    public bool onAttack { get; set; }
    public bool onSkill { get; set; }

    public InputManager input { get; private set; }

    private void Start()
    {
        input = InputManager.instance;
    }
}
