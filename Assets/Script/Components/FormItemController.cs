using UnityEngine;

public class FormItemController : TriggerController 
{
    [SerializeField] private Form form;
    [SerializeField] private bool showTutorial;

    protected override void OnTriggeredEvent()
    {
        PlayerTerminal.AddForm(form);
        if (showTutorial)
            StartCoroutine(Dialog.instances.useDialogBox("Press [k] to perform a transformation", forcePrompt: true));

        Audio.instances.PlaySFX("healed");
        GetComponent<BoxCollider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
    }

}
