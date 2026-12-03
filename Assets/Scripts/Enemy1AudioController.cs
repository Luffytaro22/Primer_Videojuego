using UnityEngine;

public class Enemy1AudioController : MonoBehaviour
{
    public AudioSource hitSource;
    public AudioSource defeatSource;

    public void PlayHit()
    {
        if (hitSource == null || hitSource.clip == null)
        {
            Debug.LogError("Enemy1AudioController requiere un AudioSource con un clip asignado.", this);
            return;
        }

        AudioSource.PlayClipAtPoint(hitSource.clip, hitSource.transform.position, hitSource.volume);
    }

    public void PlayDefeat()
    {
        if (defeatSource == null || defeatSource.clip == null)
        {
            Debug.LogError("Enemy1AudioController requiere un AudioSource con un clip de derrota asignado.", this);
            return;
        }

        AudioSource.PlayClipAtPoint(defeatSource.clip, defeatSource.transform.position, defeatSource.volume);
    }
}
