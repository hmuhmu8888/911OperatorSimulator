using UnityEngine;
using TMPro;
using System.Collections;

public class UIController : MonoBehaviour
{
    public static UIController Instance {get; private set;}

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    [Header ("Before Duty")]
    public GameObject startDutyUI;
    public GameObject startDutyBtn;
    public GameObject shopUI;
    public GameObject shopBtn;
    public GameObject startTimer;
    public GameObject backButton;

    [Header ("In Duty")]
    public GameObject dutyTracking;
    public GameObject timer;
    public GameObject callLine;
    public GameObject stopUI;
    public GameObject stopBtn;
    public GameObject setting;

    [Header ("End Duty")]
    public GameObject endDuty;
    public GameObject fired;
    public GameObject promoted;


    void Start()
    {
        BeforeDuty();
        BeforeEnd();
        LevelSetUp();
    }
    //___________Chuẩn bị công việc____________//
    public void BeforeDuty()
    {
        startDutyUI.SetActive(true);
        startDutyBtn.SetActive(true);
        shopUI.SetActive(true);
        shopBtn.SetActive(true);
        startTimer.SetActive(true);
        backButton.SetActive(true);

        dutyTracking.SetActive(false);
        timer.SetActive(false);
        callLine.SetActive(false);
        stopUI.SetActive(false);
        stopBtn.SetActive(false);
        setting.SetActive(false);

        endDuty.SetActive(false);
        fired.SetActive(false);
        promoted.SetActive(false);
    }
    //_______________Mua phương tiện___________//
    private bool isShopOpen = true;
    public void OpenShop()
    {
        if (isShopOpen == false)
        {
            shopUI.SetActive(true);
            isShopOpen = true;
        }
        else
        {
            shopUI.SetActive(false);
            isShopOpen = false;
        }
    }
    //_______________Bắt đầu công việc_________//
    public void StartDuty()
    {
        startDutyUI.SetActive(false);
        startDutyBtn.SetActive(false);
        shopUI.SetActive(false);
        shopBtn.SetActive(false);
        startTimer.SetActive(false);
        backButton.SetActive(false);

        dutyTracking.SetActive(true);
        timer.SetActive(true);
        callLine.SetActive(true);
            CallLine.Instance.Next();
        stopUI.SetActive(false);
        stopBtn.SetActive(true);
        setting.SetActive(false);

        endDuty.SetActive(false);
        fired.SetActive(false);
        promoted.SetActive(false);
    }
    //_______________Màn hình dừng_____________//
    public void StopGame()
    {
        Time.timeScale = 0;
        stopBtn.SetActive(false);
        stopUI.SetActive(true);
    }
    public void Continue()
    {
        Time.timeScale = 1;
        stopBtn.SetActive(true);
        stopUI.SetActive(false);
    }
    public void OpenSetting()
    {
        setting.SetActive(true);
    }
    public void CloseSetting()
    {
        setting.SetActive(false);
    }
    //____________Kết thúc công việc___________//
    void OnEnable()
    {
        Timer.OnEndDay += OutOfTime;
    }
    void OnDisable()
    {
        Timer.OnEndDay -= OutOfTime;
    }
    public void OutOfTime()
    {
        StartCoroutine(GameStop());
    }
    IEnumerator GameStop()
    {
        Debug.Log("hết giờ");
        Timer.Instance.remainingTime = 0f;
        Time.timeScale = 0;
        dutyTracking.SetActive(false);
        timer.SetActive(false);
        callLine.SetActive(false);
        stopBtn.SetActive(false);
        stopUI.SetActive(false);
        // GameManager.Instance.Summary();
        DialogueController.Instance.EndDuty();
        yield return new WaitForSecondsRealtime(3f);
        Debug.Log("chờ xong");
        EndDuty();
        yield return new WaitForSecondsRealtime(4f);
        FiredOrPromoted();
        // Timer.Instance.remainingTime = 480f;
        Timer.Instance.remainingTime = 10f;
        Timer.Instance.timer.color = Color.white;
        yield return null;
    }
    public void EndDuty()
    {
        backButton.SetActive(true);
        startDutyUI.SetActive(true);
        startDutyBtn.SetActive(true);
        shopBtn.SetActive(true);
        shopUI.SetActive(false);
        startTimer.SetActive(true);

        // dutyTracking.SetActive(false);
        // timer.SetActive(false);
        // callLine.SetActive(false);
        // stopBtn.SetActive(false);
        // stopUI.SetActive(false);

        endDuty.SetActive(true);
            StartCoroutine(Summary());
        fired.SetActive(false);
        promoted.SetActive(false);
    }
    
    public void FiredOrPromoted()
    {
        if(GameManager.Instance.reputation <= 0)
        {
            fired.SetActive(true);
            //điểm về mo
            GameManager.Instance.ClearData();
        }
        LevelUp();
    }
    public void UnderStood()
    {
        promoted.SetActive(false);
    }
    public void NextDuty()
    {
        BeforeDuty();
        GameManager.Instance.ClearTemp();
        Time.timeScale = 1;
    }

    [Header ("Data")]
    public TextMeshProUGUI shopCash;
    public TextMeshProUGUI inforResolved;
    public TextMeshProUGUI inforUnresolve;
    public TextMeshProUGUI day;
    public TextMeshProUGUI endResolved;
    public TextMeshProUGUI endUnresolve;
    public TextMeshProUGUI reputation;
    public TextMeshProUGUI reputationPlus;
    public TextMeshProUGUI rewards;
    public TextMeshProUGUI services;
    public TextMeshProUGUI totalProfit;
    GameManager gameManager;

    void Update()
    {
        shopCash.text = "" + GameManager.Instance.cash;
        
        inforResolved.text = "" + GameManager.Instance.tempResolved;
        inforUnresolve.text = "" + GameManager.Instance.tempUnresolve;
    }

    public void BeforeEnd()
    {
        endResolved.gameObject.SetActive(false);
        endUnresolve.gameObject.SetActive(false);
        // reputation.gameObject.SetActive(false);
        reputationPlus.gameObject.SetActive(false);
        rewards.gameObject.SetActive(false);
        services.gameObject.SetActive(false);
        // totalProfit.gameObject.SetActive(false);
    }
    public IEnumerator Summary()
    {
        day.text = "DUTY SUMMARY - DAY " + GameManager.Instance.day;
        reputation.text = "" + GameManager.Instance.reputation;
        totalProfit.text = "" + GameManager.Instance.cash;
        GameManager.Instance.Summary();

        // endResolved.text = "" + GameManager.Instance.tempResolved;
        endResolved.gameObject.SetActive(true);
        StartCoroutine(TextAnimation(endResolved, GameManager.Instance.tempResolved));
            yield return new WaitForSecondsRealtime(1f);
        // endUnresolve.text = "" + GameManager.Instance.tempUnresolve;
        endUnresolve.gameObject.SetActive(true);
        StartCoroutine(TextAnimation(endUnresolve, GameManager.Instance.tempUnresolve));
            yield return new WaitForSecondsRealtime(1f);
        // reputationPlus.text = "( " + (GameManager.Instance.tempReputation > 0 ? "+" : "") + GameManager.Instance.tempReputation + " )";
        reputationPlus.gameObject.SetActive(true);
        StartCoroutine(TextAnimationPlus(reputationPlus, GameManager.Instance.tempReputation));
            yield return new WaitForSecondsRealtime(1f);
        // reputation.text = "" + GameManager.Instance.reputation;
        StartCoroutine(TextAnimation(reputation, GameManager.Instance.reputation));
            yield return new WaitForSecondsRealtime(1f);

        // StartCoroutine(TextAnimation(rewards, GameManager.Instance.rewards));
        rewards.gameObject.SetActive(true);
        rewards.text = "" + GameManager.Instance.rewards;
            yield return new WaitForSecondsRealtime(1f);
        // StartCoroutine(TextAnimation(services, GameManager.Instance.services));
        services.gameObject.SetActive(true);
        services.text = "" + GameManager.Instance.services;
            yield return new WaitForSecondsRealtime(1f);
        // StartCoroutine(TextAnimation(totalProfit, GameManager.Instance.cash));
        totalProfit.text = "" + GameManager.Instance.cash;
            yield return new WaitForSecondsRealtime(1f);
        yield return null;
    }
    public IEnumerator TextAnimation(TextMeshProUGUI x, int y)
    {
        for(int i = 0; i<=y; i++)
        {
            x.SetText("" + i);
            Debug.Log(i);
            yield return new WaitForSecondsRealtime(0.05f);
        }
    }
    public IEnumerator TextAnimationPlus(TextMeshProUGUI x, int y)
    {
        for(int i = 0; i<=y; i++)
        {
            x.SetText("( " + (i>0? "+" : "") + i + " )");
            Debug.Log(i);
            yield return new WaitForSecondsRealtime(0.05f);~
        }
    }

    [Header ("Data")]
    public GameObject mapEasy;
    public GameObject mapNormal;
    public GameObject mapHard;
    private bool isLevelUpToNormal = true;
    private bool isLevelUpToHard = true;

    public void LevelSetUp()
    {
        mapEasy.SetActive(true);
        mapNormal.SetActive(false);
        mapHard.SetActive(false);
    }
    public void LevelUp()
    {
        if(isLevelUpToNormal && GameManager.Instance.reputation >= 10 && GameManager.Instance.reputation < 30)
        {
            promoted.SetActive(true);
            mapEasy.SetActive(false);
            mapNormal.SetActive(true);
            isLevelUpToNormal = false;
        }
        if(isLevelUpToHard && GameManager.Instance.reputation >= 30)
        {
            promoted.SetActive(true);
            mapNormal.SetActive(false);
            mapHard.SetActive(true);
            isLevelUpToHard = false;
        }
    }
}
