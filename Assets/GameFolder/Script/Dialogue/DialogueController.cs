using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;

public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance {get; private set;}

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // DontDestroyOnLoad(gameObject);
    }

    public static event Action OnIgnoredCall;
    public static event Action OnWaitCall;
    public static event Action OnEndDuty;

    public void Ignore()
    {
        OnIgnoredCall?.Invoke();
    }
    public void Wait()
    {
        OnWaitCall?.Invoke();
    }
    public void EndDuty()
    {
        OnEndDuty?.Invoke();
        Missed();
    }

    void OnEnable()
    {
        Call.OnMissedCall += Missed;
        Accident.OnMissionDone += Missed;
    }
    void OnDisable()
    {
        Call.OnMissedCall -= Missed;
        Accident.OnMissionDone -= Missed;

    }
    void Missed()
    {
        Destroy(gameObject);
    }
}
