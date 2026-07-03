using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditsController : TriggerController 
{
    [SerializeField] private CanvasGroup whitePanel;
    private bool onCredit;

    private void Awake()
    {
        whitePanel.alpha = 0;
    }

    protected override void OnTriggeredEvent()
    {
        if (onCredit)
            return;

        onCredit = true;
        StartCoroutine(EndGame());
    }

    private IEnumerator EndGame()
    {
        SaveManager.loading = true;
        Time.timeScale = 0;

        whitePanel.alpha = 0;
        for (float i = 0; i < 10; i++)
        {
            whitePanel.alpha = i/10;
            Debug.Log(whitePanel.alpha);
            yield return new WaitForSecondsRealtime(0.5f);
        }

        whitePanel.alpha = 1;
        yield return new WaitForSecondsRealtime(0.5f);

        SceneManager.LoadScene(3);
    }
}
