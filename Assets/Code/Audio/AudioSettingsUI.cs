using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        MetaData meta = (SaveManager.Instance != null) ? SaveManager.Instance.CurrentMeta : null;

        float savedMaster = (meta == null || meta.masterVolume == 0f) ? 1f : meta.masterVolume;
        float savedMusic = (meta == null || meta.musicVolume == 0f) ? 1f : meta.musicVolume;
        float savedSfx = (meta == null || meta.sfxVolume == 0f) ? 1f : meta.sfxVolume;

        if (masterSlider != null)
        {
            masterSlider.value = savedMaster;
            masterSlider.onValueChanged.AddListener(SetMasterVol);
            SetMasterVol(masterSlider.value);
        }

        if (musicSlider != null)
        {
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(SetMusicVol);
            SetMusicVol(musicSlider.value);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfx;
            sfxSlider.onValueChanged.AddListener(SetSfxVol);
            SetSfxVol(sfxSlider.value);
        }
    }

    private void SetMasterVol(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVolume("Master_Vol", value);

        if (SaveManager.Instance != null && SaveManager.Instance.CurrentMeta != null)
        {
            SaveManager.Instance.CurrentMeta.masterVolume = Mathf.Max(value, 0.0001f);
            SaveManager.Instance.SaveMeta();
        }
    }

    private void SetMusicVol(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVolume("Music_Vol", value);

        if (SaveManager.Instance != null && SaveManager.Instance.CurrentMeta != null)
        {
            SaveManager.Instance.CurrentMeta.musicVolume = Mathf.Max(value, 0.0001f);
            SaveManager.Instance.SaveMeta();
        }
    }

    private void SetSfxVol(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVolume("Sfx_Vol", value);

        if (SaveManager.Instance != null && SaveManager.Instance.CurrentMeta != null)
        {
            SaveManager.Instance.CurrentMeta.sfxVolume = Mathf.Max(value, 0.0001f);
            SaveManager.Instance.SaveMeta();
        }
    }
}
