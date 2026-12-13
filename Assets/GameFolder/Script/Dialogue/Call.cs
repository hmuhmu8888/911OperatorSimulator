using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;

public class Call : MonoBehaviour
{
    public GameObject dialoguePanel;
    Coroutine callCoroutine;
    private bool callOn = false;
    private float timeAccept = 15f;
    private bool isAccept = false;

    void Start()
    {
        callCoroutine = StartCoroutine(CallWait());
    }
    
    public void OnMouseDown()
    {
        Debug.Log("đã nhận call từ hàm button");
        switch (callOn)
        {
            case false:
                dialoguePanel.SetActive(true);
                // dialogueController.ShowDialogueUI(true);   
                callOn = true;
                AcceptCall();
                break;
            case true:
                dialoguePanel.SetActive(false);
                // dialogueController.ShowDialogueUI(false);   
                callOn = false;
                break;
        }
    }

    public static event Action OnMissedCall;
    private void AcceptCall()
    {
        isAccept = true;
        StopCoroutine(callCoroutine);
    }
    IEnumerator CallWait()
    {   
        Debug.Log("bắt đầu chờ");
        yield return new WaitForSeconds(timeAccept);
        Debug.Log("hết giờ");
        OnMissedCall?.Invoke();
        GameManager.Instance.MinusReputation(10);
        GameManager.Instance.PlusUnresolve();
        Destroy(gameObject);
        yield return null;
    }

    void OnEnable()
    {
        DialogueController.OnIgnoredCall += Ignore;
        DialogueController.OnEndDuty += Ignore;
        CallDialogue.OnHangUp += Ignore;
        DialogueController.OnWaitCall += Wait;
    }
    void OnDisable()
    {
        DialogueController.OnIgnoredCall -= Ignore;
        DialogueController.OnEndDuty -= Ignore;
        CallDialogue.OnHangUp -= Ignore;
        DialogueController.OnWaitCall -= Wait;
    }
    void Ignore()
    {
        Destroy(gameObject);
    }
    void Wait()
    {
        dialoguePanel.SetActive(false);
        callOn = false;
    }
}
