using UnityEngine;

public class SwitchController : TriggerController 
{
    [SerializeField] private DoorController doorReferences;

    private bool isOpen;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = ColorController.yellow;
        isOpen = false;
    }

    protected override void OnTriggeredEvent()
    {
        if (isOpen)
            return;

        doorReferences.OpenDoor();
        spriteRenderer.color = Color.white;
        isOpen = true;
    }
}
