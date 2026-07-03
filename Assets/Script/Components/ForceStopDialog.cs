public class ForceStopDialog : TriggerController 
{
    protected override void OnTriggeredEvent()
    {
        Dialog.instances.ExitDialog();
        this.gameObject.SetActive(false);
    }
}
