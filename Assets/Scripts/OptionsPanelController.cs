using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class OptionsPanelController : MonoBehaviour
{
    private Slider musicSlider;
    private Slider sfxSlider;
    private Label musicVolumeValue;
    private Label sfxVolumeValue;
    private VisualElement optionsOverlay;
    private VisualElement optionsPanelContainer;
    private VisualElement settingsContainer;
    private bool isOpen;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        optionsOverlay = root.Q<VisualElement>("options-overlay");
        optionsPanelContainer = root.Q<VisualElement>("OptionsPanelContainer");
        settingsContainer = root.Q<VisualElement>("SettingsContainer");
        musicSlider = root.Q<Slider>("music-volume");
        sfxSlider = root.Q<Slider>("sfx-volume");
        musicVolumeValue = root.Q<Label>("music-volume-value");
        sfxVolumeValue = root.Q<Label>("sfx-volume-value");

        if (optionsOverlay == null)
        {
            Debug.LogError("OptionsPanel requiere un elemento llamado 'options-overlay'.", this);
        }
        else
        {
            if (settingsContainer != null)
            {
                Close();
                settingsContainer.RegisterCallback<ClickEvent>(OnSettingsClicked);
            }
            else
            {
                Open();
            }
        }

        if (musicSlider == null)
        {
            Debug.LogError("OptionsPanel requiere un Slider llamado 'music-volume'.", this);
        }
        else
        {
            musicSlider.focusable = false;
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
            sfxSlider.focusable = false;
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

        if (settingsContainer != null)
        {
            settingsContainer.UnregisterCallback<ClickEvent>(OnSettingsClicked);
        }

        PlayerPrefs.Save();
    }

    public void Open()
    {
        if (optionsPanelContainer != null)
        {
            optionsPanelContainer.style.display = DisplayStyle.Flex;
        }

        if (optionsOverlay != null)
        {
            optionsOverlay.style.display = DisplayStyle.Flex;
            isOpen = true;
        }
    }

    public void Close()
    {
        if (optionsOverlay != null)
        {
            optionsOverlay.style.display = DisplayStyle.None;
            isOpen = false;
        }

        if (optionsPanelContainer != null)
        {
            optionsPanelContainer.style.display = DisplayStyle.None;
        }
    }

    private void OnSettingsClicked(ClickEvent evt)
    {
        if (isOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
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
