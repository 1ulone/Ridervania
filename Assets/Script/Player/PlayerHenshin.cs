using UnityEngine;

public class PlayerHenshin : MonoBehaviour
{
    [SerializeField] private Form baseForm;
    [SerializeField] private Form redForm;

    private string currentForm;
    private Animator anim;
    private PlayerTerminal t;

    private void Start()
    {
        currentForm = baseForm.tag;

        anim = GetComponent<Animator>();
        t = GetComponent<PlayerTerminal>();
    }

    private void Update()
    {
        if (t.input.skill.WasPressedThisFrame())
        {

            Form nf = currentForm == baseForm.tag ? redForm : baseForm;
            if (nf.tag != "base")
                t.onHenshin = true;
            anim.runtimeAnimatorController = nf.animController;
            currentForm = nf.tag;
        }
    }

    public void onEndHenshin()
        => t.onHenshin = false;
}

[System.Serializable]
public class Form 
{
    public string tag;
    public RuntimeAnimatorController animController;
}
