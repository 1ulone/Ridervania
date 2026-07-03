using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;

public class DeathUI : MonoBehaviour
{
    public static DeathUI instances;

    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup text;
    [SerializeField] private TextMeshProUGUI[] options;
    [SerializeField] private float fadeSpeed = 0.5f;

    public bool onDeath { get; set; }

    private int currentIndex;
    private bool enableOption, onMove, onBlinking;
    private PlayerTerminal player;

    private void Awake()
    {
        instances = this;
        panel.SetActive(false);
        text.alpha = 0;
        currentIndex = 0;
        enableOption = false;
        onDeath = false;
    }

    private void Update()
    {
        if (!panel.activeSelf) 
            return;

        if (!onBlinking)
            StartCoroutine(blinkOption());


        if (!enableOption)
            return;

        float dir = InputManager.instance.wasd.ReadValue<Vector2>().x;
        
        if (onMove)
            return;

        if (InputManager.instance.jump.WasPressedThisFrame())
        {
            Audio.instances.PlaySFX("confirm");
            enableOption = false;
            if (currentIndex == 0)
                SaveManager.instances.RestartLevel();
            if (currentIndex == 1)
                Exit();
        }

        if (dir != 0)
            StartCoroutine(moveCursor());
    }

    private IEnumerator moveCursor()
    {
        onMove = true;
        currentIndex = currentIndex == 0 ? 1 : 0;
        options[0].enabled = true;
        options[1].enabled = true;
        Audio.instances.PlaySFX("cursor");

        yield return new WaitForSecondsRealtime(0.2f);

        onMove =false;
    }

    private IEnumerator blinkOption()
    {
        onBlinking = true;

        options[currentIndex].enabled = false;
        yield return new WaitForSecondsRealtime(0.2f);
        options[currentIndex].enabled = true;
        yield return new WaitForSecondsRealtime(0.2f);

        onBlinking = false;
    }

    public IEnumerator startDeathPanel()
    {
        Time.timeScale = 0;

        onDeath = true;
        panel.SetActive(true);

        yield return new WaitForSecondsRealtime(fadeSpeed);
        text.alpha = 0.25f;
        yield return new WaitForSecondsRealtime(fadeSpeed);
        text.alpha = 0.50f;
        yield return new WaitForSecondsRealtime(fadeSpeed);
        text.alpha = 0.75f;
        yield return new WaitForSecondsRealtime(fadeSpeed);
        text.alpha = 1.00f;

        enableOption = true;
    }

    public void Exit()
    {
        GameObject.Find("EventSystem").gameObject.SetActive(false);
        Camera.main.GetComponent<AudioListener>().enabled = false;
        Time.timeScale = 1;

        SceneManager.LoadSceneAsync(0, LoadSceneMode.Additive);
        SceneManager.UnloadSceneAsync(2);
        SceneManager.UnloadSceneAsync(1);
    }
}
