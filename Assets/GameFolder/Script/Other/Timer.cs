using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;

public class Timer : MonoBehaviour
{
    public static Timer Instance { get; private set; } 
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public TextMeshProUGUI timer;
    public float remainingTime = 10f;

    void Start()
    {
        if (timer == null)
        {
            timer = GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            if (remainingTime < 5)
            {
                timer.color = Color.red;
            }
        }
        else
        {
            Debug.Log("else");
            OnEndDay?.Invoke();
            // gameObject.SetActive(false);
        }
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    public static event Action OnEndDay;
    // IEnumerator GameStop()
    // {
    //     Debug.Log("hết giờ");
    //     Timer.Instance.remainingTime = 0;
    //     Time.timeScale = 0;
    //     GameManager.Instance.Summary();
    //     yield return new WaitForSeconds(3f);
    //     Debug.Log("chờ xong");
    //     Timer.Instance.remainingTime = 480f;
    //     timer.color = Color.white;
    //     yield return null;
    // }
}
