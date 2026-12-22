using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioSourceVolumeChannel : MonoBehaviour
{
    [SerializeField] private AudioVolumeChannel channel = AudioVolumeChannel.Music;

    private AudioSource audioSource;

    private void OnEnable()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSourceVolumeChannel requiere un AudioSource.", this);
            enabled = false;
            return;
        }

        AudioVolumeSettings.RegisterSource(audioSource, channel);
    }

    private void OnDisable()
    {
        AudioVolumeSettings.UnregisterSource(audioSource);
    }
}
