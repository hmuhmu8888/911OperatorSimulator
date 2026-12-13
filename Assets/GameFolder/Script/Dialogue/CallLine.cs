using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CallLine : MonoBehaviour
{
    public static CallLine Instance { get; private set; } 
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public GameObject[] call;
    private List<int> remainingIndices = new List<int>();
    private bool allowedCall = true;

    // private void Start()    
    // {
    //     StartCoroutine(SpawnRoutine());
    // }

    private IEnumerator SpawnRoutine()
    {
        while (allowedCall==true)
        {
            Debug.Log(allowedCall + "TH1");
            float timeCallOn = Random.Range(4f, 8f);
            Debug.Log("thời gian xuất hiện call là: " + timeCallOn);
            yield return new WaitForSeconds(timeCallOn);
            int selectedIndex = Random.Range(0, call.Length);
            Instantiate(call[selectedIndex], new Vector3(0, 0, -5), Quaternion.identity);
            // SpawnCall();
            allowedCall = false;
            Debug.Log(allowedCall + "TH2");
            yield return null;
        }
    }
    void SpawnCall()
    {
        if (call.Length == 0) return;
        if (remainingIndices.Count == 0)
        {
            for (int i = 0; i < call.Length; i++)
            {
                remainingIndices.Add(i);
            }
        }
        int randomListPos = Random.Range(0, remainingIndices.Count);
        int selectedIndex = remainingIndices[randomListPos];
        remainingIndices.RemoveAt(randomListPos);
        Debug.Log("call số: " + selectedIndex);
        Instantiate(call[selectedIndex], new Vector3(0, 0, -5), Quaternion.identity);
        //Audio
    }

    void OnEnable()
    {
        DialogueController.OnIgnoredCall += Next;
        DialogueController.OnEndDuty += Next;
        CallDialogue.OnHangUp += Next;
        Call.OnMissedCall += Next;
        Accident.OnMissionDone += Next;
    }
    void OnDisable()
    {
        DialogueController.OnIgnoredCall -= Next;
        DialogueController.OnEndDuty -= Next;
        CallDialogue.OnHangUp -= Next;
        Call.OnMissedCall -= Next;
        Accident.OnMissionDone -= Next;
    }
    public void Next()
    {
        allowedCall=true;
        Debug.Log("đổi thành " + allowedCall);
        StartCoroutine(SpawnRoutine());
    }
}
