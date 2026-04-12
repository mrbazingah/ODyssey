using System.Collections;
using UnityEngine;

public class TimeSlowManager : MonoBehaviour
{
    public static TimeSlowManager instance;

    [SerializeField] AnimationCurve curve;
    [SerializeField] float slowTime;
    [SerializeField] float transitionTime;
    [SerializeField, Range(0, 1)] float slowAmount;
    bool isTimeSlow;
    int extraSlow;

    private void Awake()
    {
        if(instance != null)
        {
            Debug.LogWarning("more than one TimeSlowManager");
        }
        instance = this;
    }

    public void SlowTime()
    {
        if(!isTimeSlow)
        {
            StartCoroutine(SlowTimeCoroutine());
        }
        else
        {
            extraSlow++;
        }
    }

    IEnumerator SlowTimeCoroutine()
    {
        isTimeSlow = true;
        float time = 0f;
        while (time < transitionTime)
        {
            Time.timeScale = curve.Evaluate((transitionTime - time) / transitionTime) * slowAmount + 1-slowAmount;

            if(Time.timeScale <= 0) time = transitionTime;
            else time += Time.deltaTime / Time.timeScale;

            yield return null;  
        }
        Time.timeScale = slowAmount;

        yield return new WaitForSecondsRealtime(slowTime);

        while (extraSlow > 0)
        {
            float timeToWait = slowTime * extraSlow;
            extraSlow = 0;
            yield return new WaitForSecondsRealtime(timeToWait);
        }

        time = 0f;
        while (time <= transitionTime)
        {
            Time.timeScale = slowAmount + (1 - slowAmount) * curve.Evaluate(time / transitionTime);

            if (Time.timeScale <= 0) time = 0.01f;
            else time += Time.deltaTime / Time.timeScale;
            
            yield return null;
        }

        Time.timeScale = 1;
        isTimeSlow = false;
    }
}
