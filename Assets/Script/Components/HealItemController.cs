using UnityEngine;

public class HealItemController : TriggerController
{
    [SerializeField] private int value = 1;

    protected override void OnTriggeredEvent()
    {
        Audio.instances.PlaySFX("healed");
        PlayerTerminal.addHealth(value);
        Pool.instances.DestroyObject(this.gameObject);
    }
}
