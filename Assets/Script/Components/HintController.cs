using UnityEngine;

public class HintController : MonoBehaviour, IDamageable 
{
    [TextArea(2, 4)][SerializeField] private string message;
    public string colorCode() { return "dummy"; }
    public void GetHurt(int damage, int knockDir)
    {
        StartCoroutine(Dialog.instances.useDialogBox(message, forcePrompt: true));
    }
}
