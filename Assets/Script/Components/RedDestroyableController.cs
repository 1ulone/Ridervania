using UnityEngine;

public class RedDestroyableController : TriggerController 
{
    protected override void OnTriggeredEvent()
    {
        Audio.instances.PlaySFX("edead");
        Pool.instances.CreateObject("redrockEffect", transform.position, Vector3.zero);
        Destroy(this.gameObject);
    }
}
