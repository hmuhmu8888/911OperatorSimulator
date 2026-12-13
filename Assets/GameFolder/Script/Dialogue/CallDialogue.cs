using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;

public class CallDialogue : MonoBehaviour
{
    public DialogueData dialogueData;
    // public CameraManager cameraManager;
    // private DialogueController dialogueController;
    // public GameObject dialoguePanel;//
    public TMP_Text dialogueText;//
    public GameObject choiceContainer;
    public GameObject choiceButtonPrefab;
    public GameObject address;
    private int dialogueIndex;
    private bool isTyping;
    // private bool isDialogueActive;

    void Start()
    {
        // dialogueController = DialogueController.Instance;
        StartDialogue();
    }
    void StartDialogue()
    {
        // isDialogueActive = true;
        dialogueIndex = 0;

        // dialoguePanel.SetActive(true);
        // dialogueController.ShowDialogueUI(true);

        // StartCoroutine(TypeLine());
        DisplayCurrentLine();
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.SetText(dialogueData.dialogueLines[dialogueIndex]);
            // dialogueController.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }
        // dialogueController.ClearChoices();
        ClearChoices();

        if(dialogueData.isAddress.Length > dialogueIndex && dialogueData.isAddress[dialogueIndex])
        {
            PointToAddress();
            GameManager.Instance.PlusReputation(3);
            // DisplayCurrentLine();
        }
        if(dialogueData.plusReputation.Length > dialogueIndex && dialogueData.plusReputation[dialogueIndex])
        {
            GameManager.Instance.PlusReputation(1);
            // DisplayCurrentLine();
        }
        if(dialogueData.minusReputation.Length > dialogueIndex && dialogueData.minusReputation[dialogueIndex])
        {
            GameManager.Instance.MinusReputation(1);
            // DisplayCurrentLine();
        }
        if(dialogueData.isBad.Length > dialogueIndex && dialogueData.isBad[dialogueIndex])
        {
            GameManager.Instance.MinusReputation(30);
            // DisplayCurrentLine();
        }
        if(dialogueData.noAddress.Length > dialogueIndex && dialogueData.noAddress[dialogueIndex])
        {
            GameManager.Instance.MinusReputation(3);
            // DisplayCurrentLine();
        }
        if(dialogueData.hangUp.Length > dialogueIndex && dialogueData.hangUp[dialogueIndex])
        {
            HangUp();
            // DisplayCurrentLine();
        }
        
        foreach(DialogueChoice dialogueChoice in dialogueData.choises)
        {
            if(dialogueChoice.dialogueIndex == dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }
        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrentLine();
            // StartCoroutine(TypeLine());
        }
    }
    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.SetText("");
        // dialogueController.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter;
            // dialogueController.SetDialogueText(dialogueController.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
            // AudioManager.Instance.PlaySFX(AudioManager.Instance.runText);
        }

        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void ClearChoices()
    {
        foreach (Transform child in choiceContainer.transform) Destroy(child.gameObject);
    }
    void CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick)
    {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choiceContainer.transform);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
        choiceButton.GetComponent<Button>().onClick.AddListener(onClick);
    }
    void DisplayChoices(DialogueChoice choice)
    {
        for(int i = 0; i < choice.choises.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            // dialogueController.CreateChoiceButton(choice.choises[i], () => ChooseOption(nextIndex));
            CreateChoiceButton(choice.choises[i], () => ChooseOption(nextIndex));
        }
    }
    void ChooseOption(int nextIndex)
    {
        dialogueIndex = nextIndex;
        // dialogueController.ClearChoices();
        ClearChoices();
        DisplayCurrentLine();
    }
    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    void PointToAddress()
    {
        // address.SetActive(true);
        Instantiate(address, address.transform.position, Quaternion.identity);
        // cameraManager.MoveToTarget(address.transform.position);
    }

    void OnEnable()
    {
        DialogueController.OnIgnoredCall += EndDialogue;
        DialogueController.OnEndDuty += EndDuty;
    }
    void OnDisable()
    {
        DialogueController.OnIgnoredCall -= EndDialogue;
        DialogueController.OnEndDuty -= EndDuty;
    }
    public void EndDialogue()
    {
        StopAllCoroutines();
        // isDialogueActive = false;
        dialogueText.SetText("");
        // dialogueController.SetDialogueText("");
        // Destroy(gameObject);
        GameManager.Instance.MinusReputation(10);
        GameManager.Instance.PlusUnresolve();
    }
    public void EndDuty()
    {
        StopAllCoroutines();
        dialogueText.SetText("");
    }
    public static event Action OnHangUp;
    public void HangUp()
    {
        StopAllCoroutines();
        dialogueText.SetText("");
        OnHangUp?.Invoke();
    }
}