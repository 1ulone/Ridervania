using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class Dialog : MonoBehaviour
{
    public static Dialog instances;

    [SerializeField] private TextMeshProUGUI dialog;
    [SerializeField] private GameObject dialogbox;

    private Coroutine currentCoroutine;
    private float defaultFontSize;

    private void Awake()
    {
        instances = this;
        dialog.text = "";

        defaultFontSize = dialog.fontSize;
        dialogbox.gameObject.SetActive(false);
    }

    public IEnumerator useDialogBox(string t, int spd = 15, float size = 0, Action onEndEvent = null, bool forcePrompt = false)
    {
        /*---- t:text to type ----*/
        if (forcePrompt)
            Time.timeScale = 0.0f;

        if (size == 0)
            size = defaultFontSize;
        dialog.fontSize = size;
        dialogbox.gameObject.SetActive(true);
        
        yield return new WaitForSecondsRealtime(0.25f);

        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(TypeDialog(t.ToUpper(), spd));

        if (forcePrompt)
        {
            yield return new WaitUntil(()=> InputManager.instance.jump.WasPressedThisFrame());
            Time.timeScale = 1.0f;
            ExitDialog();
        }
    }

    /*---- TYPEWRITER EFFECT ----*/
    private IEnumerator TypeDialog(string t, int spd)
    {
        dialog.color = new Color(dialog.color.r, dialog.color.g, dialog.color.b, 1);
        dialog.text = "";
        foreach(var l in t.ToCharArray())
        {
            dialog.text += l;
            float cpm = l=='.'||l==','?5f/spd:1f/spd;
            yield return new WaitForSecondsRealtime(cpm);
        }

//		AudioManager.instances.ExitLoopedClip();
        currentCoroutine = null;
    }

    /*---- EXIT DIALOG ----*/
    public void ExitDialog()
    {	
        dialog.text = "";
        dialogbox.gameObject.SetActive(false);
    }
}
