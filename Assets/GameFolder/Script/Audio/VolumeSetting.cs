using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
   [SerializeField] private AudioMixer myAudio;
   [SerializeField] private Slider bgm_Slider;
   [SerializeField] private Slider sfx_Slider;

   private void Start()
   {
        // Giới hạn minValue tự động
        bgm_Slider.minValue = 0.0001f;
        sfx_Slider.minValue = 0.0001f;

        bgm_Slider.value = PlayerPrefs.GetFloat("BGMVol", 1f);
        sfx_Slider.value = PlayerPrefs.GetFloat("SFXVol", 1f);

        SetBgmVol();
        SetSfxVol();

        // Tự động lắng nghe khi người chơi kéo thanh trượt
        bgm_Slider.onValueChanged.AddListener(delegate { SetBgmVol(); });
        sfx_Slider.onValueChanged.AddListener(delegate { SetSfxVol(); });
   }
   public void SetBgmVol()
    {
        float bgmVol = Mathf.Clamp(bgm_Slider.value, 0.0001f, 1f);
        myAudio.SetFloat("BGM",Mathf.Log10(bgmVol)*20); //Mathf.Log10(vol)*20
        PlayerPrefs.SetFloat("BGMVol",bgmVol);
    }
    public void SetSfxVol()
    {
        float sfxVol = Mathf.Clamp(sfx_Slider.value, 0.0001f, 1f);
        myAudio.SetFloat("SFX",Mathf.Log10(sfxVol)*20); //Mathf.Log10(vol)*20
        PlayerPrefs.SetFloat("SFXVol",sfxVol);
    }
    public void LoadMenuBgmVol()
    {
        bgm_Slider.value=PlayerPrefs.GetFloat("BGMVol");
        sfx_Slider.value=PlayerPrefs.GetFloat("SFXVol");
        SetBgmVol();
        SetSfxVol();
    }
}
