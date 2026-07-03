using UnityEngine;

public class HintController : MonoBehaviour, IDamageable 
{
    [TextArea(2, 4)][SerializeField] private string message;
    public string colorCode() { return "dummy"; }
    public void GetHurt(int damage, int knockDir)
    {
        Audio.instances.PlaySFX("hit2");
        StartCoroutine(Dialog.instances.useDialogBox(message, forcePrompt: true));
    }
}
