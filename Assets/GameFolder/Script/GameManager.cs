using UnityEngine;
using UnityEngine.SceneManagement;
        // DataPersistanceManager.instance.LoadGame();

public class GameManager : MonoBehaviour
{
    // private static GameManager _instance;
    // public static GameManager Instance
    // {
    //     get
    //     {
    //         if (_instance == null)
    //         {
    //             _instance = (Instantiate(Resources.Load("GameManager")) as GameObject).GetComponent<GameManager>();
    //         }
    //         return _instance;
    //     }
    // }
    public static GameManager Instance { get; private set; } 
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
    

                                                            //--Scene Manager--//
    public void MenuButton()
    {
        SceneManager.LoadScene("Menu");
        AudioManager.Instance.PlayBGM(AudioManager.Instance.menuBGM);
    }
    public void PlayButton()
    {
        SceneManager.LoadScene("Play");
        AudioManager.Instance.PlayBGM(AudioManager.Instance.playBGM);
    }
    public void BackMenuButton()
    {
        SceneManager.LoadScene("Menu");
    }
    public void SettingMenuButton()
    {
        SceneManager.LoadScene("Setting");
    }
    public void ExitButton()
    {
        Application.Quit();
    }

                                                            //--Point Manager--//
    
    [System.NonSerialized]public int tempReputation = 9;
    [System.NonSerialized]public int tempResolved = 10;
    [System.NonSerialized]public int tempUnresolve = 4;
    [System.NonSerialized]public int day = 1;
    [System.NonSerialized]public int reputation = 0;
    [System.NonSerialized]public int cash = 1500;
    [System.NonSerialized]public int rewards = 0;
    [System.NonSerialized]public int services = 0;
    [System.NonSerialized]public int quantity = 0;

    //___Điểm uy tín___//
    // - cộng trừ điểm khi ấn hội thoại
    // - cộng điểm và resolved sau khi sự cố được giải quyết
    // - trừ điểm và cộng unresolve sau khi bỏ lỡ cuộc gọi, hiện vị trí nhưng không giải quyết, nghe nhưng lại ignore
    public int PlusReputation(int t)
    {
        tempReputation += t;
        Debug.Log(tempReputation+" là kq sau khi cộng "+t);
        return tempReputation;
    }
    public int MinusReputation(int t)
    {
        tempReputation -= t;
        Debug.Log(tempReputation+" là kq sau khi trừ "+t);
        return tempReputation;
    }
    public int PlusResolved()
    {
        tempResolved++;
        Debug.Log("số công việc đã giải quyết" + tempResolved);
        return tempResolved;
    }
    public int PlusUnresolve()
    {
        tempUnresolve++;
        Debug.Log("số công việc chưa giải quyết" + tempResolved);
        return tempUnresolve;
    }

    //___Tiền thưởng__//
    // - tiền thưởng được cộng thêm bằng 100x(resolved - unresolve)
    // - tiền phí bảo dưỡng tính bằng quantity x 30
    // - tổng tiền bằng tiền thưởng - tiền phí
    // - tiêu tiền ở shop
    public void Summary()
    {
        rewards = 100*(tempResolved - tempUnresolve);
        services = quantity*30;
        cash = cash + (rewards - services);
        reputation += tempReputation;
        Debug.Log("đã cộng xong");
    }
    public int UseCash(VehicleType vehicleType)
    {
        if (cash > 0 && cash >= GameAssetControl.GetVehicleTypeCost(vehicleType))
        {
            cash -= GameAssetControl.GetVehicleTypeCost(vehicleType);
            return cash;
        }
        else
        {
            Debug.Log("thiếu tiền");
            return cash;
        }
    }

    //__Sang ngày mới__//
    public void ClearTemp()
    {
        day++;
        tempReputation = 0;
        tempResolved = 0;
        tempUnresolve = 0;
    }

    //___Sa thải___//
    public void ClearData()
    {
        tempReputation = 9;
        tempResolved = 10;
        tempUnresolve = 4;
        day = 1;
        reputation = 0;
        cash = 1500;
        rewards = 0;
        services = 0;
        quantity = 0;
    }
}