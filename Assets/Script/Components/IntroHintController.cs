using UnityEngine;

public class IntroHintController : TriggerController 
{
    protected override void OnTriggeredEvent()
    {
        StartCoroutine(Dialog.instances.useDialogBox("Press [j] to attack (use [spacebar] to continue)", forcePrompt: true));
        GetComponent<BoxCollider2D>().enabled = false;
    }
}
