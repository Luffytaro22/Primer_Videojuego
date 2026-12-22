using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class OptionsPanelController : MonoBehaviour
{
    private Slider musicSlider;
    private Slider sfxSlider;
    private Label musicVolumeValue;
    private Label sfxVolumeValue;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        musicSlider = root.Q<Slider>("music-volume");
        sfxSlider = root.Q<Slider>("sfx-volume");
        musicVolumeValue = root.Q<Label>("music-volume-value");
        sfxVolumeValue = root.Q<Label>("sfx-volume-value");

        if (musicSlider == null)
        {
            Debug.LogError("OptionsPanel requiere un Slider llamado 'music-volume'.", this);
        }
        else
        {
            musicSlider.SetValueWithoutNotify(AudioVolumeSettings.MusicVolume);
            UpdateValueLabel(musicVolumeValue, AudioVolumeSettings.MusicVolume);
            musicSlider.RegisterValueChangedCallback(OnMusicVolumeChanged);
        }

        if (sfxSlider == null)
        {
            Debug.LogError("OptionsPanel requiere un Slider llamado 'sfx-volume'.", this);
        }
        else
        {
            sfxSlider.SetValueWithoutNotify(AudioVolumeSettings.SoundEffectsVolume);
            UpdateValueLabel(sfxVolumeValue, AudioVolumeSettings.SoundEffectsVolume);
            sfxSlider.RegisterValueChangedCallback(OnSfxVolumeChanged);
        }
    }

    private void OnDisable()
    {
        if (musicSlider != null)
        {
            musicSlider.UnregisterValueChangedCallback(OnMusicVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.UnregisterValueChangedCallback(OnSfxVolumeChanged);
        }

        PlayerPrefs.Save();
    }

    private void OnMusicVolumeChanged(ChangeEvent<float> evt)
    {
        AudioVolumeSettings.SetMusicVolume(evt.newValue);
        UpdateValueLabel(musicVolumeValue, evt.newValue);
    }

    private void OnSfxVolumeChanged(ChangeEvent<float> evt)
    {
        AudioVolumeSettings.SetSoundEffectsVolume(evt.newValue);
        UpdateValueLabel(sfxVolumeValue, evt.newValue);
    }

    private static void UpdateValueLabel(Label label, float value)
    {
        if (label != null)
        {
            label.text = $"{Mathf.RoundToInt(value * 100f)}%";
        }
    }
}
