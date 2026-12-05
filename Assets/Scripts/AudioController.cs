using UnityEngine;

public class AudioController : MonoBehaviour
{
    public AudioSource hitSource;
    public AudioSource defeatSource;
    public AudioSource jumpSource;

    public void PlayHit()
    {
        if (hitSource == null || hitSource.clip == null)
        {
            Debug.LogError("AudioController requiere un AudioSource con un clip asignado.", this);
            return;
        }

        hitSource.Play();
    }

    public void PlayDefeat()
    {
        if (defeatSource == null || defeatSource.clip == null)
        {
            Debug.LogError("AudioController requiere un AudioSource con un clip de derrota asignado.", this);
            return;
        }

        AudioSource.PlayClipAtPoint(defeatSource.clip, defeatSource.transform.position, defeatSource.volume);
    }

    public void PlayJump()
    {
        if (jumpSource == null || jumpSource.clip == null)
        {
            Debug.LogError("AudioController requiere un AudioSource con un clip asignado.", this);
            return;
        }

        AudioSource.PlayClipAtPoint(jumpSource.clip, jumpSource.transform.position, jumpSource.volume);
    }
}
