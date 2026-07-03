using UnityEngine;
using TMPro;
using System.Collections;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mainText;
    [SerializeField] private GameObject mainPauseObj;
    private bool blinking, toggleCooldown;

    public static PauseManager instances;
    private void Awake()
        => instances = this;

    private void Start()
        => mainPauseObj.SetActive(false);

    public void TogglePause()
    {
        if (toggleCooldown)
            return;

        StartCoroutine(CooldownOnToggle());
        Time.timeScale = Time.timeScale == 1 ? 0 : 1;

        bool enterPause = Time.timeScale == 1 ? false : true;
        mainPauseObj.SetActive(enterPause);
        Audio.instances.PlaySFX(enterPause ? "pause_in" : "pause_out");
    }

    private void Update() 
    {
        if (Time.timeScale == 1)
            return;

        if (!blinking)
            StartCoroutine(BlinkCoroutine());
    }

    private IEnumerator CooldownOnToggle()
    {
        toggleCooldown = true;
        yield return new WaitForSecondsRealtime(0.2f);

        toggleCooldown = false;
    }

    private IEnumerator BlinkCoroutine()
    {
        blinking = true;

        mainText.enabled = false;
        yield return new WaitForSecondsRealtime(0.5f);
        mainText.enabled = true;
        yield return new WaitForSecondsRealtime(0.5f);

        blinking = false;
    }
}
