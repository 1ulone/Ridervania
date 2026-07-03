using UnityEngine;

public class FlagController : TriggerController 
{
    [SerializeField] private int id;
    private Animator anim;
    private bool isFlagged;

    private void Start()
    {
        anim = GetComponent<Animator>();
        isFlagged = SaveManager.CheckisFlagged(id);
        if (isFlagged)
            anim.SetTrigger("flagged");
    }

    protected override void OnTriggeredEvent()
    {
        if (isFlagged)
            return;

        isFlagged = true;
        StartCoroutine(Dialog.instances.useDialogBox("progress saved"));
        Audio.instances.PlaySFX("flagged");
        Invoke("resetDialog", 5.0f);
        anim.SetTrigger("flagged");

        SaveManager.lastCheckpoint = transform.position + Vector3.right;
        SaveManager.checkpointFirstForm = PlayerTerminal.firstFormSlot;
        SaveManager.checkpointSecondForm = PlayerTerminal.secondFormSlot;
        SaveManager.time = TimeSingleton.timeValue;
        SaveManager.flagsChecked.Add(id);
    }

    protected void resetDialog()
        => Dialog.instances.ExitDialog();
}
