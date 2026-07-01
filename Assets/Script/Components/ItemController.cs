using UnityEngine;

public class ItemController : TriggerController
{
    [SerializeField] private bool isHeal;
    [SerializeField] private int value = 1;

    protected override void OnTriggeredEvent()
    {
        if (isHeal)
            PlayerTerminal.addHealth(value);
        else 
            PlayerTerminal.addEnergy(value);

        Pool.instances.DestroyObject(this.gameObject);
    }
}
