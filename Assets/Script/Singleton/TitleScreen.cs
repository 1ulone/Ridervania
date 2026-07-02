using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] selectedOption;
    [SerializeField] private PlayerInput input;

    private bool onMove, onPress;
    private bool blinking;
    private int index;
 
    public InputAction wasd { get; private set; }
    public InputAction attack { get; private set; }

    private void EnablePlayerInput()
    {
        wasd = input.actions["Move"];
        attack = input.actions["Jump"];

        wasd.Enable();
        attack.Enable();
    }
    
    private void DisablePlayerInput()
    {
        wasd.Disable();
        attack.Disable();
    }

    private void OnEnable()
    {
        EnablePlayerInput();
    }

    private void OnDisable()
    {
        DisablePlayerInput();
    }

    private void Update()
    {
        if (!blinking)
            StartCoroutine(BlinkCoroutine());

        float dir = wasd.ReadValue<Vector2>().x;
        if (dir != 0 && !onMove)
            StartCoroutine(MoveCursor());

        if (attack.WasPressedThisFrame() && !onPress)
        {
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

        yield return new WaitForSecondsRealtime(0.2f);
        onMove = false;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
        Debug.Log("START");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("QUIT");
    }
}
