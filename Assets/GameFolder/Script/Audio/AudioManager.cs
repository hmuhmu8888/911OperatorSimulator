using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;
    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = (Instantiate(Resources.Load("AudioManager")) as GameObject).GetComponent<AudioManager>();
            }
            return _instance;
        }
    }
    private void Awake()
    {
        if (_instance == null)
        {
            _instance=this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header ("Audio Source")]
    // Tạo biến lưu trữ các AudioSource
    public AudioSource BGM_Source;
    public AudioSource SFX_Source;

    [Header ("Audio Clip")]
    // Tạo biến lưu trữ các AudioClip
    public AudioClip menuBGM;
    public AudioClip playBGM;
    public AudioClip clickButton;
    public AudioClip hoverButton;
    public AudioClip clickText;
    public AudioClip runText;

    [Header ("Audio Mixer")]
    [SerializeField] private AudioMixer myAudio;

    void Start()
    {
        BGM_Source.clip=menuBGM;
        BGM_Source.Play();
        // myAudio.SetFloat("BGM",Mathf.Log10(PlayerPrefs.GetFloat("BGMVol"))*20);

        // Thêm tham số 1f làm mặc định nếu chưa có dữ liệu lưu
        float savedBgm = Mathf.Clamp(PlayerPrefs.GetFloat("BGMVol", 1f), 0.0001f, 1f);
        float savedSfx = Mathf.Clamp(PlayerPrefs.GetFloat("SFXVol", 1f), 0.0001f, 1f);

        myAudio.SetFloat("BGM", Mathf.Log10(savedBgm) * 20);
        myAudio.SetFloat("SFX", Mathf.Log10(savedSfx) * 20);
    }
    public void PlayBGM(AudioClip audio)
    {
        BGM_Source.clip = audio;
        BGM_Source.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFX_Source.PlayOneShot(clip);
    }

    // private void OnEnable()
    // {
    //     SceneManager.sceneLoaded += InPlay;
    // }

    // private void OnDisable()
    // {
    //     SceneManager.sceneLoaded -= InPlay;
    // }

    // private void InPlay(Scene scene, LoadSceneMode mode)
    // {
    //     string sceneName = SceneManager.GetActiveScene().name;
    //     if (sceneName == "Game")
    //     {
    //         BGM_Source.clip=mapBGM;
    //         BGM_Source.Play();
    //     }
    //     if (sceneName == "Menu" && BGM_Source.clip==mapBGM)
    //     {
    //         BGM_Source.clip=menuBGM;
    //         BGM_Source.Play();
    //     }
    // }
}