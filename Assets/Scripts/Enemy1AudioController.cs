using UnityEngine;

public class Enemy1AudioController : MonoBehaviour
{
    public AudioSource hitSource;

    public void PlayHit()
    {
        hitSource.Play();
    }
}
