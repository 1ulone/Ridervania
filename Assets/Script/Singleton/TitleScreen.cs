using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] selectedOption;

    private bool onMove, onPress;
    private bool blinking;
    private int index;

    private void Start() 
    {
        if (InputManager.instance == null)
            SceneManager.LoadSceneAsync(4, LoadSceneMode.Additive);
    }

    private void Update()
    {
        if (!blinking)
            StartCoroutine(BlinkCoroutine());

        if (InputManager.instance == null)
            return;

        float dir = InputManager.instance.wasd.ReadValue<Vector2>().x;
        if (dir != 0 && !onMove)
            StartCoroutine(MoveCursor());

        if (InputManager.instance.jump.WasPressedThisFrame() && !onPress)
        {
            Audio.instances.PlaySFX("confirm");
            onPress = true;
            if (index == 0)
                StartGame();
            else 
                ExitGame();
        }
    }

    private IEnumerator BlinkCoroutine()
    {
        blinking = true;

        selectedOption[index].enabled = false;
        yield return new WaitForSecondsRealtime(0.2f);
        selectedOption[index].enabled = true;
        yield return new WaitForSecondsRealtime(0.2f);

        blinking = false;
    }

    private IEnumerator MoveCursor()
    {
        onMove = true;
        index = index == 0 ? 1 : 0;
        selectedOption[0].enabled = true;
        selectedOption[1].enabled = true;
        Audio.instances.PlaySFX("cursor");

        yield return new WaitForSecondsRealtime(0.2f);
        onMove = false;
    }

    public void StartGame()
    {
        StartCoroutine(SceneLoad());
        // Debug.Log("START");
    }

    private IEnumerator SceneLoad()
    {
        Time.timeScale = 1;
        GameObject.Find("EventSystem").gameObject.SetActive(false);
        Camera.main.GetComponent<AudioListener>().enabled = false;

        yield return SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
        yield return SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
        yield return SceneManager.UnloadSceneAsync(0);
    }

    public void ExitGame()
    {
        Application.Quit();
        // Debug.Log("QUIT");
    }
}
