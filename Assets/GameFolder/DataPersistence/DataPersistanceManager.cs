using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

public class DataPersistanceManager : MonoBehaviour
{
    [Header ("File Storage Config")]
    [SerializeField] private string fileName;

    private GameData gameData;
    private List<IDataPersistance> dataPersistenceObjects;
    private FileDataHandler dataHandler;
    public static DataPersistanceManager instance {get; private set;}

    private void Awake()
    {
        if(instance != null)
        {
            Debug.LogError("Found more than 1 DataPersistenceManager in the scene");
        }
        instance = this;
    }

    public void Start()
    {
        this.dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        this.dataPersistenceObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }

    public void NewGame()
    {
        // this.gameData.cash = 500;
        // this.gameData.reputation = 0;
        // this.gameData.resolved = 0;
        // this.gameData.unresolve = 0;
        // this.gameData.day = 0;
        this.gameData = new GameData();
        // SceneManager.LoadScene("playMap");
        // Time.timeScale = 1;
        // Debug.Log("game mới");
    }
    public void LoadGame()
    {
        // load dữ liệu đã lưu bằng data handle
        this.gameData = dataHandler.Load();
        // nếu không có dữ liệu để tải thì khởi tạo new game
        if (this.gameData == null)
        {
            Debug.Log("No data was found");
            NewGame();
        }
        // đẩy dữ liệu đến những nơi cần nó
        foreach(IDataPersistance dataPersistanceObj in dataPersistenceObjects)
        {
            dataPersistanceObj.LoadData(gameData);
        }
        Debug.Log("game cũ");
    }
    public void SaveGame()
    {
        // chuyển dữ liệu sang các scrpit khác để cập nhật 
        foreach(IDataPersistance dataPersistanceObj in dataPersistenceObjects)
        {
            dataPersistanceObj.SaveData(ref gameData);
        }
        // lưu dữ liệu vào file
        dataHandler.Save(gameData);
        Debug.Log("đã lưu game nhưng chưa thực sự lưu =))))");
    }

    public void OnApplicationQuit()
    {
        SaveGame();
    }

    private List<IDataPersistance> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistance> dataPersistenceObjects = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistance>();
        return new List<IDataPersistance>(dataPersistenceObjects);
    }
}
