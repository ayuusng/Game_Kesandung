using System.Collections;
using UnityEngine;

public class SlowMotionManager : MonoBehaviour
{
    public static SlowMotionManager Instance;

    private Coroutine slowMotionCoroutine;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void ActivateSlowMotion(float slowScale, float duration)
    {
        if (slowMotionCoroutine != null)
            StopCoroutine(slowMotionCoroutine);

        slowMotionCoroutine = StartCoroutine(SlowMotionRoutine(slowScale, duration));
    }

    IEnumerator SlowMotionRoutine(float slowScale, float duration)
    {
        Time.timeScale = slowScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        slowMotionCoroutine = null;
    }
}