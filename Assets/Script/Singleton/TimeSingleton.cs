using System.Collections;
using UnityEngine;

public class TimeSingleton : MonoBehaviour
{
    public static TimeSingleton instances;
    public static float timeValue;
    private Coroutine coroutine;

    private void Awake() { instances = this; }

    public void Initiate(float t)
    {
        if (DeathUI.instances.onDeath)
            return;

        if (coroutine == null)
            coroutine = StartCoroutine(HitStopCoroutine(t));
    }

    private IEnumerator HitStopCoroutine(float t)
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(t);
        Time.timeScale = 1;
        coroutine = null;
    }

    private void Update()
    {
        if (DeathUI.instances.onDeath)
        {
            if (coroutine != null)
            {
                StopAllCoroutines();
                coroutine = null;
            }
            Time.timeScale = 0;
        }

        if (Time.timeScale == 0)
            return;

        timeValue += Time.deltaTime;
        PlayerUI.instances.UpdateTimeUI(Mathf.RoundToInt(timeValue));
    }


}
