using UnityEngine;

public class PlayerAudioController : MonoBehaviour
{
    public AudioSource hitSource;

    public void PlayHit()
    {
        if (hitSource == null || hitSource.clip == null)
        {
            Debug.LogError("PlayerAudioController requiere un AudioSource con un clip asignado.", this);
            return;
        }

        hitSource.Play();
    }
}
