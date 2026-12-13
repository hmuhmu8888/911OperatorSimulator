using UnityEngine;
using System;
using System.Collections;

public class Accident : MonoBehaviour
{
    private int timeResolve;
    // Coroutine accidentCoroutine;
    public Incident incident;
    // UnitType unitType;
    public GameObject icon;
    public int timeWait;
    // public GameObject call;

    void Start()
    {
        Debug.Log("đã xuất hiện tai nạn!");
        icon.GetComponent<SpriteRenderer>().sprite = GameAssetControl.GetAccidentIconSprite(incident.unitType);
        StartCoroutine(MissionFail());
        Debug.Log($"tai nạn này cần unit {incident.unitType}");
    }
    void Update()
    {   
        if (Input.GetMouseButtonDown(1)) // Click chuột phải
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == this.gameObject)
                {
                    Debug.Log("A is target");
                    GameObject[] units = GameObject.FindGameObjectsWithTag("Unit");
                    Debug.Log($"có {units.Length} unit");

                    foreach (GameObject obj in units)
                    {
                        Unit unit = obj.GetComponent<Unit>();
                        unit.OnRoute(transform.position); 
                    }
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Unit"))
        {   
            Unit unit = other.GetComponent<Unit>();
            Debug.Log($"đã tới nơi, xe tới là unit {unit.unitType}");
            if (unit != null && unit.unitType == incident.unitType)
            {
                unit.OnScene();
                timeResolve = GameAssetControl.GetTimeResolve(unit.vehicleType);
                Debug.Log($"time solve = {timeResolve}");
                // StopCoroutine(MissionFail);
                StopAllCoroutines();
                // accidentCoroutine = StartCoroutine(MissionSuccess());
                StartCoroutine(MissionSuccess());
            }
            else
            {
                Debug.Log("gửi nhầm xe");
            }
        }
    }
    
    public static event Action OnMissionDone;
    IEnumerator MissionSuccess()
    {
        Debug.Log("đã bắt đầu được giải quyết");
        yield return new WaitForSeconds(timeResolve);
        GameManager.Instance.PlusReputation(1);
        GameManager.Instance.PlusResolved();
        Debug.Log("giải quyết thành công");
        OnMissionDone?.Invoke();
        Destroy(gameObject);
        yield return null;
    }
    IEnumerator MissionFail()
    {
        Debug.Log("hãy mau xử lý!");
        // yield return new WaitForSeconds(timeWait);
        yield return new WaitForSeconds(10);
        Debug.Log("đã không xử lý được tai nạn");
        // accidentManager.noti.SetActive(false);
        GameManager.Instance.MinusReputation(3);
        GameManager.Instance.PlusUnresolve();
        OnMissionDone?.Invoke();
        // noti.SetActive(false);
        Destroy(gameObject);
        yield return null;
    }

    void OnEnable()
    {
        DialogueController.OnIgnoredCall += Ignore;
        DialogueController.OnEndDuty += Ignore;
    }
    void OnDisable()
    {
        DialogueController.OnIgnoredCall -= Ignore;
        DialogueController.OnEndDuty -= Ignore;
    }
    void Ignore()
    {
        Destroy(gameObject);
    }
}
