using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    private PlayerInput input;

    public InputAction wasd { get; private set; }
    public InputAction jump { get; private set; }
    public InputAction attack { get; private set; }
    public InputAction dodge { get; private set; }
    public InputAction interact { get; private set; }
    public InputAction skill { get; private set; }
    public InputAction toggleRight { get; private set; }
    public InputAction toggleLeft { get; private set; }
    public InputAction inventory { get; private set; }
    public InputAction pause { get; private set; }

    private void Awake() 
    {
        instance = this;
        input = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        if (pause.WasPressedThisFrame())
            PauseManager.instances.TogglePause();
    }

    private void EnablePlayerInput()
    {
        wasd = input.actions["Move"];
        jump = input.actions["Jump"];
        attack = input.actions["Attack"];
        dodge = input.actions["Dodge"];
        interact = input.actions["Interact"];
        skill = input.actions["Skill"];
        toggleRight = input.actions["ToggleRight"];
        toggleLeft = input.actions["ToggleLeft"];
        inventory = input.actions["Inventory"];
        pause = input.actions["Pause"];

        wasd.Enable();
        jump.Enable();
        attack.Enable();
        dodge.Enable();
        skill.Enable();
        toggleRight.Enable();
        toggleLeft.Enable();
        interact.Enable();
        inventory.Enable();
        pause.Enable();
    }
    
    private void DisablePlayerInput()
    {
        wasd.Disable();
        jump.Disable();
        attack.Disable();
        dodge.Disable();
        skill.Disable();
    }

    private void OnEnable()
    {
        EnablePlayerInput();
    }

    private void OnDisable()
    {
        DisablePlayerInput();
        toggleRight.Disable();
        toggleLeft.Disable();
        interact.Disable();
        inventory.Disable();
        pause.Disable();
    }
}
