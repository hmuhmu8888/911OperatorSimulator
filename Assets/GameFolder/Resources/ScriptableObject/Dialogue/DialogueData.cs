using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Scriptable Objects/DialogueData")]
public class DialogueData : ScriptableObject
{
    [Header ("Dialogue")]
    public string[] dialogueLines;
    public DialogueChoice[] choises;

    [Header ("Setting")]
    public float typingSpeed = 0.05f;
    public float voicePitch;
    public AudioClip voiceSound;

    [Header ("Event")]
    public bool[] autoProgressLines;
    public float autoProgressDelay = 1.5f;
    public bool[] isAddress;
    public bool[] plusReputation;
    public bool[] minusReputation;
    public bool[] isBad;
    public bool[] noAddress;
    public bool[] hangUp;
}

[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; //vị trí line mà mục lựa chọn cần hiện
    public string[] choises;
    public int[] nextDialogueIndexes; //vị trí mà mục lựa chọn chỉ đến
}