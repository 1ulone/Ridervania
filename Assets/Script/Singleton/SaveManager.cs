using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instances;
    public static Vector3 lastCheckpoint;
    public static Form checkpointFirstForm; 
    public static Form checkpointSecondForm; 
    public static float time;
    public static bool loading;
    public static List<int> flagsChecked = new List<int>();

    private void Awake()
    {
        instances = this;
        lastCheckpoint = new Vector3(6, -10.5f, 0);
        checkpointFirstForm = null;
        checkpointSecondForm = null;
        time = 0.0f;
    }

    public static bool CheckisFlagged(int ni)
    {
        foreach (int i in flagsChecked)
            if (i == ni)
                return true;

        return false;
    }

    public static Vector3 LoadCheckpoint()
    {
        PlayerTerminal.firstFormSlot = checkpointFirstForm;
        PlayerTerminal.secondFormSlot = checkpointSecondForm;
        TimeSingleton.timeValue = time;

        return lastCheckpoint;
    }
    
    public void RestartLevel()
        => StartCoroutine(RestartCoroutine());

    public static IEnumerator RestartCoroutine()
    {
        Time.timeScale = 1;
        loading = true;

        yield return SceneManager.UnloadSceneAsync(1);
        yield return SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);

        FindFirstObjectByType<HidePanel>().hide();
        yield return new WaitForSecondsRealtime(0.05f);
        FindFirstObjectByType<PlayerTerminal>().transform.position = LoadCheckpoint();
        yield return new WaitForSecondsRealtime(0.5f);

        FindFirstObjectByType<HidePanel>().unhide();
        loading = false;
    }
}
